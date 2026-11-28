<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 397 — Solar PV and BESS operations and maintenance. Tenant isolation is enforced by the BelongsToTenant global scope
 * (nullable tenant_id like the rest of the schema). Dialect-agnostic: no PostGIS type is needed, positions are decimal
 * latitude / longitude pairs and the plant outline is a GeoJSON text, so the schema runs identically on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    private const array Tables = [
        'solar_om_invoices', 'solar_regulatory_spi_adm_schedules', 'solar_panel_washing_and_mowing_campaigns', 'solar_work_orders',
        'solar_drone_thermography_defects', 'solar_drone_thermography_inspections', 'solar_daily_iec61724_metrics',
        'solar_module_serial_flashtests', 'solar_inverters_and_strings', 'solar_plant_subfields_and_substations', 'solar_plant_twins',
    ];

    public function up(): void
    {
        $this->plants();
        $this->topology();
        $this->modules();
        $this->metrics();
        $this->thermography();
        $this->workOrders();
        $this->campaigns();
        $this->compliance();
        $this->invoices();
    }

    public function down(): void
    {
        foreach (self::Tables as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function plants(): void
    {
        Schema::create('solar_plant_twins', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('name', 200);
            $table->string('country', 2); // IT, CH
            $table->string('plant_type', 20)->default('utility_scale'); // utility_scale, ci_rooftop, bess
            $table->string('municipality', 120)->nullable();
            $table->string('province_canton', 4)->nullable();
            $table->decimal('nominal_power_kwp', 12, 3)->default(0);
            $table->decimal('nominal_power_kw', 12, 3)->default(0);
            $table->decimal('bess_capacity_kwh', 12, 3)->default(0);
            $table->decimal('bess_power_kw', 12, 3)->default(0);
            $table->decimal('latitude', 10, 7)->nullable();
            $table->decimal('longitude', 10, 7)->nullable();
            $table->text('polygon_geojson')->nullable();
            $table->decimal('tilt_deg', 5, 2)->nullable();
            $table->decimal('azimuth_deg', 6, 2)->nullable();
            $table->string('tracker_type', 30)->default('fixed'); // fixed, single_axis_tracker
            $table->date('commissioning_date')->nullable();
            $table->decimal('design_pr_percent', 5, 2)->default(82);
            $table->decimal('guaranteed_availability_percent', 5, 2)->default(98.50);
            $table->unsignedInteger('irradiance_threshold_wm2')->default(50);
            $table->decimal('energy_tariff', 10, 5)->default(0.1); // feed-in or PPA rate per kWh
            $table->string('currency', 3)->default('EUR'); // EUR, CHF
            $table->decimal('sla_penalty_multiplier', 6, 3)->default(1);
            $table->decimal('sla_bonus_multiplier', 6, 3)->default(0.5);
            $table->decimal('sla_bonus_threshold_percent', 5, 2)->nullable();
            $table->text('liquidated_damages_formula')->nullable();
            $table->decimal('washing_cost_per_kwp', 10, 4)->default(0.8);
            $table->decimal('om_monthly_fee', 12, 2)->default(0);
            $table->boolean('adm_officina_elettrica')->default(false);
            $table->uuid('customer_contact_id')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);
            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'country', 'plant_type']);
        });
    }

    private function topology(): void
    {
        Schema::create('solar_plant_subfields_and_substations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->uuid('parent_id')->nullable(); // a cabin sits under its subfield
            $table->string('node_type', 20); // subfield, cabin
            $table->string('code', 40);
            $table->string('name', 200);
            $table->unsignedInteger('sort_order')->default(0);
            $table->decimal('voltage_kv', 8, 3)->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);
            $table->unique(['plant_id', 'code']);
            $table->index(['tenant_id', 'plant_id', 'node_type']);
        });

        Schema::create('solar_inverters_and_strings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->uuid('node_id')->nullable(); // the subfield or cabin the element belongs to
            $table->uuid('parent_id')->nullable(); // string -> mppt -> inverter
            $table->string('element_kind', 10); // inverter, mppt, string
            $table->string('code', 40);
            $table->string('name', 200)->nullable();
            $table->string('manufacturer', 120)->nullable();
            $table->string('model', 120)->nullable();
            $table->decimal('rated_power_kw', 10, 3)->nullable();
            $table->string('tracker_group', 40)->nullable();
            $table->unsignedInteger('modules_count')->default(0);
            $table->decimal('string_kwp', 10, 3)->nullable();
            $table->decimal('expected_isc_a', 8, 3)->nullable();
            $table->decimal('expected_impp_a', 8, 3)->nullable();
            $table->decimal('last_current_a', 8, 3)->nullable();
            $table->timestamp('last_reading_at')->nullable();
            $table->string('status', 20)->default('operational'); // operational, fault, curtailed_dso, maintenance
            $this->audit($table);
            $table->unique(['plant_id', 'code']);
            $table->index(['tenant_id', 'plant_id', 'element_kind']);
            $table->index(['parent_id']);
        });
    }

    private function modules(): void
    {
        Schema::create('solar_module_serial_flashtests', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->uuid('string_id');
            $table->string('table_code', 30);
            $table->unsignedInteger('row_index')->default(0);
            $table->unsignedInteger('col_index')->default(0);
            $table->unsignedInteger('module_position_number');
            $table->string('serial_number', 80);
            $table->string('manufacturer', 120)->nullable();
            $table->string('model', 120)->nullable();
            $table->decimal('flash_test_pmax_wp', 8, 2)->nullable();
            $table->decimal('flash_test_voc', 8, 3)->nullable();
            $table->decimal('flash_test_isc', 8, 3)->nullable();
            $table->decimal('flash_test_vmpp', 8, 3)->nullable();
            $table->decimal('flash_test_impp', 8, 3)->nullable();
            $table->decimal('temperature_coeff_pmax', 6, 3)->default(-0.35);
            $table->date('installation_date')->nullable();
            $table->unsignedSmallInteger('warranty_years')->default(25);
            $table->string('rma_status', 20)->default('none'); // none, draft, submitted, accepted, rejected
            $this->audit($table);
            $table->unique(['tenant_id', 'serial_number']);
            $table->index(['tenant_id', 'plant_id', 'string_id', 'table_code']);
        });
    }

    private function metrics(): void
    {
        Schema::create('solar_daily_iec61724_metrics', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->uuid('inverter_id')->nullable(); // null = plant level
            $table->date('metric_date');
            $table->decimal('h_poa_kwh_m2', 8, 3)->default(0);
            $table->decimal('g_poa_wm2', 8, 2)->nullable();
            $table->decimal('module_temp_c', 5, 2)->nullable();
            $table->decimal('ambient_temp_c', 5, 2)->nullable();
            $table->decimal('expected_energy_kwh', 14, 3)->nullable();
            $table->decimal('temperature_corrected_expected_energy_kwh', 14, 3)->nullable();
            $table->decimal('actual_ac_energy_kwh', 14, 3)->default(0);
            $table->decimal('self_consumed_kwh', 14, 3)->nullable();
            $table->decimal('grid_injected_kwh', 14, 3)->nullable();
            $table->decimal('bess_charged_kwh', 14, 3)->default(0);
            $table->decimal('bess_discharged_kwh', 14, 3)->default(0);
            $table->decimal('bess_soh_percent', 5, 2)->nullable();
            $table->decimal('performance_ratio_pr', 7, 3)->nullable();
            $table->decimal('temperature_corrected_pr', 7, 3)->nullable();
            $table->decimal('soiling_loss_index_percent', 7, 3)->nullable();
            $table->decimal('total_sunlight_hours', 5, 2)->default(0);
            $table->decimal('available_hours', 5, 2)->nullable();
            $table->decimal('forced_outage_hours', 5, 2)->default(0);
            $table->decimal('dso_curtailment_hours', 5, 2)->default(0);
            $table->decimal('force_majeure_hours', 5, 2)->default(0);
            $table->decimal('contractual_availability_percent', 6, 3)->nullable();
            $table->decimal('lost_production_kwh', 14, 3)->nullable();
            $table->decimal('lost_production_opportunity_cost', 14, 2)->nullable();
            $table->string('source', 20)->default('scada');
            $this->audit($table);
            $table->index(['tenant_id', 'plant_id', 'metric_date']);
            $table->index(['inverter_id', 'metric_date']);
        });
    }

    private function thermography(): void
    {
        Schema::create('solar_drone_thermography_inspections', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->string('code', 60);
            $table->date('inspected_on');
            $table->string('standard', 40)->default('CEI EN 62446-3');
            $table->string('operator', 160)->nullable();
            $table->string('drone_model', 120)->nullable();
            $table->string('report_reference', 160)->nullable();
            $table->unsignedInteger('defects_count')->default(0);
            $table->unsignedInteger('mapped_count')->default(0);
            $table->unsignedInteger('work_orders_count')->default(0);
            $table->text('summary')->nullable(); // JSON counters by type and class
            $this->audit($table);
            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'plant_id', 'inspected_on']);
        });

        Schema::create('solar_drone_thermography_defects', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('inspection_id')->constrained('solar_drone_thermography_inspections')->cascadeOnDelete();
            $table->uuid('plant_id');
            $table->uuid('subfield_id')->nullable();
            $table->uuid('inverter_id')->nullable();
            $table->uuid('string_id')->nullable();
            $table->uuid('module_id')->nullable();
            $table->string('table_code', 30)->nullable();
            $table->unsignedInteger('module_position_number')->nullable();
            $table->string('serial_number', 80)->nullable();
            $table->string('defect_type', 60);
            $table->decimal('max_temp_c', 6, 2)->nullable();
            $table->decimal('delta_t_c', 6, 2)->nullable();
            $table->string('severity', 20); // iec_class_1, iec_class_2, iec_class_3
            $table->decimal('latitude', 10, 7)->nullable();
            $table->decimal('longitude', 10, 7)->nullable();
            $table->string('thermal_image_url', 500)->nullable();
            $table->string('rgb_image_url', 500)->nullable();
            $table->boolean('is_mapped')->default(false);
            $table->uuid('work_order_id')->nullable();
            $table->string('rma_status', 20)->default('none');
            $table->text('rma_dossier')->nullable(); // JSON warranty claim dossier
            $table->timestamp('rma_generated_at')->nullable();
            $this->audit($table);
            $table->index(['tenant_id', 'plant_id', 'severity']);
            $table->index(['inspection_id']);
            $table->index(['module_id']);
        });
    }

    private function workOrders(): void
    {
        Schema::create('solar_work_orders', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('work_order_type', 40); // module_replacement, bypass_diode_replacement, junction_box_repair, string_inspection, other
            $table->string('priority', 10)->default('normal'); // low, normal, high, critical
            $table->string('status', 20)->default('open'); // open, in_progress, done, cancelled
            $table->string('title', 200);
            $table->text('description')->nullable();
            $table->uuid('defect_id')->nullable();
            $table->uuid('module_id')->nullable();
            $table->uuid('string_id')->nullable();
            $table->date('due_date')->nullable();
            $table->string('assigned_to', 160)->nullable();
            $table->timestamp('completed_at')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'plant_id', 'status']);
        });
    }

    private function campaigns(): void
    {
        Schema::create('solar_panel_washing_and_mowing_campaigns', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('campaign_type', 20); // panel_washing, vegetation_mowing
            $table->string('cleaning_method', 40)->nullable(); // ro_water_rotating_brushes, autonomous_robot, manual_osmosis
            $table->string('status', 20)->default('proposed'); // proposed, scheduled, executed, certified, cancelled
            $table->string('proposal_reason', 30)->default('manual'); // manual, soiling_break_even
            $table->date('scheduled_date')->nullable();
            $table->date('executed_on')->nullable();
            $table->decimal('water_conductivity_us_cm', 8, 2)->nullable();
            $table->boolean('water_quality_ok')->nullable();
            $table->decimal('cost', 12, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->decimal('pr_7d_pre_cleaning', 7, 3)->nullable();
            $table->decimal('pr_7d_post_cleaning', 7, 3)->nullable();
            $table->decimal('pr_gain_percent', 7, 3)->nullable();
            $table->decimal('recovered_kwh', 14, 3)->nullable();
            $table->decimal('roi_payback_days', 10, 1)->nullable();
            $table->text('certification')->nullable(); // JSON client-ready report
            $table->timestamp('certified_at')->nullable();
            $table->uuid('work_order_id')->nullable();
            $table->uuid('invoice_id')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'plant_id', 'status']);
        });
    }

    private function compliance(): void
    {
        Schema::create('solar_regulatory_spi_adm_schedules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->string('compliance_type', 60);
            $table->date('due_date');
            $table->date('last_completed_date')->nullable();
            $table->date('completed_on')->nullable(); // set once this obligation has been fulfilled
            $table->string('certificate_number', 120)->nullable();
            $table->string('assigned_technician', 160)->nullable();
            $table->uuid('work_order_id')->nullable();
            $table->string('status', 20)->default('compliant'); // compliant, expiring_soon, overdue, submitted
            $table->timestamp('submitted_at')->nullable();
            $table->string('portal_reference', 160)->nullable(); // DSO / GAUDI / ADM / Pronovo upload reference
            $table->uuid('invoice_id')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);
            $table->unique(['plant_id', 'compliance_type', 'due_date']);
            $table->index(['tenant_id', 'status', 'due_date']);
        });
    }

    private function invoices(): void
    {
        Schema::create('solar_om_invoices', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plant_id')->constrained('solar_plant_twins')->cascadeOnDelete();
            $table->string('source_type', 30); // om_fee, sla_settlement, washing_campaign, compliance_service
            $table->uuid('source_id')->nullable();
            $table->date('period_from')->nullable();
            $table->date('period_to')->nullable();
            $table->string('kind', 12)->default('invoice'); // invoice, credit_note
            $table->decimal('amount', 14, 2);
            $table->string('currency', 3);
            $table->string('jurisdiction', 2);
            $table->uuid('invoice_id');
            $this->audit($table);
            $table->index(['tenant_id', 'plant_id', 'source_type']);
        });
    }
};
