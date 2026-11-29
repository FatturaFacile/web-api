<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #608 (Mod 362) — swimming pools, wellness centers and water treatment: the technical registry of the installations and of the assets of
 * their technical rooms, the seasonal contracts, the global and company dosing rules, the service visits with their consumables (van stock
 * deduction and billable lines), the water chemistry logs with the Langelier index and the normative evaluation, and the entries of the
 * sanitary self-control register (UNI 10637 / SIA 385/9). Tenant isolation is the application level TenantScope (nullable tenant_id on every row;
 * null rows are global read-only reference data, which the dosing rules use) and, in production, the row level policy on tenant_id.
 * Dialect-agnostic (SQLite and PostgreSQL): no engine specific column types, JSON is stored as text json columns.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->installations();
        $this->assets();
        $this->contracts();
        $this->dosingRules();
        $this->visits();
        $this->chemistryLogs();
        $this->consumables();
        $this->registerEntries();
    }

    public function down(): void
    {
        foreach ([
            'pool_register_entries', 'pool_service_visit_consumables', 'pool_water_chemistry_logs', 'pool_service_visits', 'pool_chemical_dosing_rules',
            'pool_seasonal_contracts', 'pool_technical_room_assets', 'pool_installations',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function tenant(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function installations(): void
    {
        if (Schema::hasTable('pool_installations')) {
            return;
        }

        Schema::create('pool_installations', function (Blueprint $table): void {
            $this->tenant($table);
            $table->string('code', 40);
            $table->string('name', 160);
            $table->string('installation_type', 30);
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('address_line', 200)->nullable();
            $table->string('postal_code', 12)->nullable();
            $table->string('municipality', 120)->nullable();
            $table->string('province_or_canton', 60)->nullable();
            $table->string('country', 2)->default('IT');
            $table->string('zone', 80)->nullable();
            $table->decimal('latitude', 10, 7)->nullable();
            $table->decimal('longitude', 10, 7)->nullable();
            $table->uuid('default_technician_id')->nullable();
            $table->string('crew_label', 60)->nullable();
            $table->decimal('volume_cubic_meters', 10, 2);
            $table->decimal('surface_square_meters', 10, 2)->nullable();
            $table->decimal('min_depth_m', 5, 2)->nullable();
            $table->decimal('max_depth_m', 5, 2)->nullable();
            $table->decimal('target_water_temperature_celsius', 4, 1)->nullable();
            $table->string('lining_type', 30)->nullable();
            $table->string('circulation_type', 40)->nullable();
            $table->json('spa_features')->nullable();
            $table->unsignedInteger('filter_diameter_mm')->nullable();
            $table->string('filter_media', 30)->nullable();
            $table->date('filter_media_replacement_due')->nullable();
            $table->decimal('pump_flow_rate_m3h', 8, 2)->nullable();
            $table->string('disinfection_system', 30)->nullable();
            $table->boolean('has_heat_pump')->default(false);
            $table->boolean('has_winter_cover')->default(false);
            $table->boolean('has_dosing_control_unit')->default(false);
            $table->json('dosing_controller_metadata')->nullable();
            $table->string('standard_profile', 30)->default('NONE_PRIVATE');
            $table->boolean('is_active')->default(true);
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'poolinst_code_uq');
            $table->index(['tenant_id', 'zone'], 'poolinst_zone_idx');
            $table->index(['tenant_id', 'postal_code'], 'poolinst_postal_idx');
            $table->index(['tenant_id', 'standard_profile'], 'poolinst_std_idx');
            $table->index(['tenant_id', 'installation_type', 'is_active'], 'poolinst_type_idx');
        });
    }

    private function assets(): void
    {
        if (Schema::hasTable('pool_technical_room_assets')) {
            return;
        }

        Schema::create('pool_technical_room_assets', function (Blueprint $table): void {
            $this->tenant($table);
            $table->foreignUuid('installation_id')->constrained('pool_installations')->cascadeOnDelete();
            $table->string('asset_type', 30);
            $table->string('name', 160);
            $table->string('manufacturer', 120)->nullable();
            $table->string('model', 120)->nullable();
            $table->string('serial_number', 80)->nullable();
            $table->date('installed_on')->nullable();
            $table->date('warranty_expires_on')->nullable();
            $table->unsignedSmallInteger('maintenance_interval_months')->nullable();
            $table->date('next_maintenance_due')->nullable();
            $table->unsignedSmallInteger('replacement_interval_months')->nullable();
            $table->date('replacement_due_on')->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'installation_id'], 'poolasset_inst_idx');
            $table->index(['tenant_id', 'next_maintenance_due'], 'poolasset_maint_idx');
            $table->index(['tenant_id', 'serial_number'], 'poolasset_serial_idx');
        });
    }

    private function contracts(): void
    {
        if (Schema::hasTable('pool_seasonal_contracts')) {
            return;
        }

        Schema::create('pool_seasonal_contracts', function (Blueprint $table): void {
            $this->tenant($table);
            $table->string('number', 30);
            $table->foreignUuid('installation_id')->constrained('pool_installations')->cascadeOnDelete();
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('contract_type', 30);
            $table->string('contract_tier', 20)->default('STANDARD');
            $table->string('status', 20)->default('DRAFT');
            $table->unsignedSmallInteger('season_year');
            $table->date('starts_on');
            $table->date('ends_on');
            $table->decimal('price_net', 12, 2)->default(0);
            $table->decimal('vat_rate', 5, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->boolean('includes_opening')->default(true);
            $table->boolean('includes_winterizing')->default(true);
            $table->unsignedSmallInteger('weekly_visits_count')->default(0);
            $table->string('visit_frequency', 10)->default('WEEKLY');
            $table->unsignedSmallInteger('shock_treatments_included')->default(0);
            $table->boolean('chemicals_included')->default(false);
            $table->boolean('bills_extra_consumables')->default(true);
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'number'], 'poolcon_number_uq');
            $table->index(['tenant_id', 'installation_id', 'status'], 'poolcon_inst_idx');
            $table->index(['tenant_id', 'status', 'season_year'], 'poolcon_status_idx');
            $table->index(['tenant_id', 'contract_tier'], 'poolcon_tier_idx');
        });
    }

    private function dosingRules(): void
    {
        if (Schema::hasTable('pool_chemical_dosing_rules')) {
            return;
        }

        Schema::create('pool_chemical_dosing_rules', function (Blueprint $table): void {
            $this->tenant($table);
            $table->string('code', 60);
            $table->string('chemical_code', 40);
            $table->foreignUuid('product_id')->nullable()->constrained('products')->nullOnDelete();
            $table->string('product_name', 160)->nullable();
            $table->decimal('concentration_percent', 6, 2)->default(100);
            $table->string('target', 30);
            $table->string('calculation_mode', 20)->default('PER_DELTA');
            $table->decimal('amount_per_m3', 10, 4)->default(0);
            $table->decimal('per_delta', 10, 4)->default(1);
            $table->string('unit', 2)->default('G');
            $table->unsignedSmallInteger('priority')->default(100);
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'pooldose_code_uq');
            $table->index(['tenant_id', 'target', 'is_active', 'priority'], 'pooldose_target_idx');
        });
    }

    private function visits(): void
    {
        if (Schema::hasTable('pool_service_visits')) {
            return;
        }

        Schema::create('pool_service_visits', function (Blueprint $table): void {
            $this->tenant($table);
            $table->string('number', 30);
            $table->foreignUuid('installation_id')->constrained('pool_installations')->cascadeOnDelete();
            $table->foreignUuid('contract_id')->nullable()->constrained('pool_seasonal_contracts')->nullOnDelete();
            $table->string('visit_type', 20);
            $table->string('status', 20)->default('PLANNED');
            $table->date('scheduled_date');
            $table->timestamp('completed_at')->nullable();
            $table->uuid('technician_id')->nullable();
            $table->string('crew_label', 60)->nullable();
            $table->json('checklist')->nullable();
            $table->text('technician_notes')->nullable();
            $table->boolean('backwash_performed')->default(false);
            $table->decimal('water_makeup_m3', 10, 2)->nullable();
            $table->json('photos')->nullable();
            $table->foreignUuid('van_warehouse_id')->nullable()->constrained('warehouses')->nullOnDelete();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'number'], 'poolvis_number_uq');
            $table->index(['tenant_id', 'scheduled_date', 'status'], 'poolvis_date_idx');
            $table->index(['tenant_id', 'installation_id', 'scheduled_date'], 'poolvis_inst_idx');
            $table->index(['tenant_id', 'technician_id', 'scheduled_date'], 'poolvis_tech_idx');
            $table->index(['tenant_id', 'contract_id', 'visit_type'], 'poolvis_con_idx');
        });
    }

    private function chemistryLogs(): void
    {
        if (Schema::hasTable('pool_water_chemistry_logs')) {
            return;
        }

        Schema::create('pool_water_chemistry_logs', function (Blueprint $table): void {
            $this->tenant($table);
            $table->foreignUuid('installation_id')->constrained('pool_installations')->cascadeOnDelete();
            $table->foreignUuid('visit_id')->nullable()->constrained('pool_service_visits')->nullOnDelete();
            $table->timestamp('logged_at');
            $table->string('source', 20)->default('MANUAL');
            $table->string('device_id', 80)->nullable();
            $table->decimal('ph', 4, 2)->nullable();
            $table->decimal('free_chlorine_mg_l', 6, 2)->nullable();
            $table->decimal('total_chlorine_mg_l', 6, 2)->nullable();
            $table->decimal('combined_chlorine_mg_l', 6, 2)->nullable();
            $table->decimal('cyanuric_acid_mg_l', 7, 2)->nullable();
            $table->decimal('total_alkalinity_tac_mg_l', 7, 2)->nullable();
            $table->decimal('calcium_hardness_th_mg_l', 7, 2)->nullable();
            $table->decimal('redox_potential_mv', 7, 1)->nullable();
            $table->decimal('salinity_g_l', 5, 2)->nullable();
            $table->decimal('tds_mg_l', 8, 1)->nullable();
            $table->boolean('tds_estimated')->default(false);
            $table->decimal('water_temperature_celsius', 4, 1)->nullable();
            $table->decimal('ambient_temperature_celsius', 4, 1)->nullable();
            $table->decimal('lsi_value', 5, 2)->nullable();
            $table->decimal('ph_saturation', 5, 2)->nullable();
            $table->string('lsi_state', 20)->nullable();
            $table->string('compliance_status', 30)->nullable();
            $table->string('standard_profile', 30)->nullable();
            $table->json('evaluation')->nullable();
            $table->uuid('operator_id')->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'installation_id', 'logged_at'], 'poollog_inst_idx');
            $table->index(['tenant_id', 'compliance_status', 'logged_at'], 'poollog_status_idx');
            $table->index(['tenant_id', 'visit_id'], 'poollog_visit_idx');
        });
    }

    private function consumables(): void
    {
        if (Schema::hasTable('pool_service_visit_consumables')) {
            return;
        }

        Schema::create('pool_service_visit_consumables', function (Blueprint $table): void {
            $this->tenant($table);
            $table->foreignUuid('visit_id')->constrained('pool_service_visits')->cascadeOnDelete();
            $table->foreignUuid('product_id')->nullable()->constrained('products')->nullOnDelete();
            $table->string('chemical_code', 40)->nullable();
            $table->string('description', 200);
            $table->decimal('quantity', 12, 3);
            $table->string('unit', 3);
            $table->decimal('unit_price', 12, 4)->default(0);
            $table->decimal('total_net', 12, 2)->default(0);
            $table->boolean('from_van_stock')->default(false);
            $table->string('billing_status', 20)->default('INCLUDED');
            $table->string('invoice_channel', 12)->nullable();
            $table->decimal('vat_rate', 5, 2)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'visit_id'], 'poolcons_visit_idx');
            $table->index(['tenant_id', 'billing_status'], 'poolcons_bill_idx');
        });
    }

    private function registerEntries(): void
    {
        if (Schema::hasTable('pool_register_entries')) {
            return;
        }

        Schema::create('pool_register_entries', function (Blueprint $table): void {
            $this->tenant($table);
            $table->foreignUuid('installation_id')->constrained('pool_installations')->cascadeOnDelete();
            $table->foreignUuid('visit_id')->nullable()->constrained('pool_service_visits')->nullOnDelete();
            $table->string('entry_type', 30);
            $table->timestamp('recorded_at');
            $table->decimal('quantity_m3', 10, 2)->nullable();
            $table->string('corrective_action_code', 40)->nullable();
            $table->text('notes')->nullable();
            $table->uuid('operator_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'installation_id', 'recorded_at'], 'poolreg_inst_idx');
            $table->index(['tenant_id', 'entry_type', 'recorded_at'], 'poolreg_type_idx');
        });
    }
};
