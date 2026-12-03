<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #395 (Mod 149) — industrial EAM / CMMS: the functional asset hierarchy (plant > department > line > machine > sub-assembly) with running hours
 * and stroke counters and the reliability KPIs, the preventive plans (calendar, running hours, strokes, IoT threshold), the work orders with the LOTO
 * permit, the MRO spare parts of the work orders and the critical spare configuration, the capacity blocks of the work centers, the counter readings,
 * the statutory inspection schedules, the immutable and hash chained safety compliance register (SUVA / EKAS and D.Lgs. 81/08) and the global catalogs
 * (ISO 14224 failure codes, LOTO and inspection checklist templates). Tenant isolation is the application level TenantScope (nullable tenant_id; null rows
 * are global read-only reference data). References to other modules (work centers, fixed assets, products, warehouses, suppliers, users) are plain UUID
 * columns, so the module installs and runs without them. No engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->failureCodes();
        $this->checklistTemplates();
        $this->assets();
        $this->counterReadings();
        $this->plans();
        $this->workOrders();
        $this->workOrderParts();
        $this->criticalSpares();
        $this->capacityBlocks();
        $this->inspectionSchedules();
        $this->registerEntries();
    }

    public function down(): void
    {
        foreach ([
            'ieam_register_entries', 'ieam_inspection_schedules', 'ieam_capacity_blocks', 'ieam_critical_spares', 'ieam_work_order_spare_parts',
            'ieam_work_orders', 'ieam_preventive_plans', 'ieam_counter_readings', 'ieam_plant_assets', 'ieam_checklist_templates', 'ieam_failure_codes',
        ] as $table) {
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
        $table->timestamps();
        $table->softDeletes();
    }

    private function failureCodes(): void
    {
        Schema::create('ieam_failure_codes', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('level', 30);
            $table->string('parent_code', 40)->nullable();
            $table->unsignedSmallInteger('sort_order')->default(0);
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'code'], 'ieam_fc_code_uq');
            $table->index(['level', 'parent_code'], 'ieam_fc_level_idx');
        });
    }

    private function checklistTemplates(): void
    {
        Schema::create('ieam_checklist_templates', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 60);
            $table->string('jurisdiction', 20);
            $table->string('kind', 20);
            $table->unsignedSmallInteger('steps_count')->default(0);
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'code'], 'ieam_tpl_code_uq');
            $table->index(['jurisdiction', 'kind'], 'ieam_tpl_juris_idx');
        });
    }

    private function assets(): void
    {
        Schema::create('ieam_plant_assets', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('parent_asset_id')->nullable();
            $table->string('hierarchy_level', 20)->default('machine');
            $table->uuid('work_center_id')->nullable();
            $table->uuid('fixed_asset_id')->nullable();
            $table->string('asset_code', 60);
            $table->string('asset_tag_qr', 120);
            $table->string('name', 200);
            $table->string('manufacturer', 160)->nullable();
            $table->string('model', 160)->nullable();
            $table->string('serial_number', 120)->nullable();
            $table->date('commissioning_date')->nullable();
            $table->string('status', 30)->default('operational');
            $table->string('criticality_class', 30)->default('C_Standard');
            $table->string('jurisdiction', 20)->default('IT_DLGS81');
            $table->string('equipment_class', 40)->nullable();
            $table->decimal('running_hours_counter', 14, 2)->default(0);
            $table->unsignedBigInteger('cycles_stroke_counter')->default(0);
            $table->json('iot_metrics_json')->nullable();
            $table->timestamp('last_counter_at')->nullable();
            $table->decimal('mtbf_hours', 14, 2)->nullable();
            $table->decimal('mttr_minutes', 12, 2)->nullable();
            $table->decimal('availability_percentage', 6, 3)->nullable();
            $table->decimal('replacement_value', 16, 2)->default(0);
            $table->decimal('annual_cost_ratio_percentage', 8, 3)->nullable();
            $table->string('tax_credit_program', 30)->default('none');
            $table->string('sworn_appraisal_reference', 120)->nullable();
            $table->date('sworn_appraisal_date')->nullable();
            $table->uuid('responsible_user_id')->nullable();
            $this->audit($table);

            $table->foreign('parent_asset_id', 'ieam_asset_parent_fk')->references('id')->on('ieam_plant_assets')->nullOnDelete();
            $table->unique(['tenant_id', 'asset_code'], 'ieam_asset_code_uq');
            $table->unique(['tenant_id', 'asset_tag_qr'], 'ieam_asset_qr_uq');
            $table->index(['tenant_id', 'status'], 'ieam_asset_status_idx');
            $table->index(['tenant_id', 'parent_asset_id'], 'ieam_asset_parent_idx');
            $table->index('work_center_id', 'ieam_asset_wc_idx');
        });
    }

    private function counterReadings(): void
    {
        Schema::create('ieam_counter_readings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('asset_id')->constrained('ieam_plant_assets')->cascadeOnDelete();
            $table->string('source', 10)->default('manual');
            $table->decimal('running_hours', 14, 2)->nullable();
            $table->unsignedBigInteger('cycles_stroke')->nullable();
            $table->json('iot_metrics_json')->nullable();
            $table->timestamp('recorded_at');
            $this->audit($table);

            $table->index(['asset_id', 'recorded_at'], 'ieam_reading_asset_idx');
        });
    }

    private function plans(): void
    {
        Schema::create('ieam_preventive_plans', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('asset_id')->constrained('ieam_plant_assets')->cascadeOnDelete();
            $table->string('plan_code', 60);
            $table->string('title', 200);
            $table->text('description')->nullable();
            $table->string('trigger_type', 40);
            $table->unsignedInteger('calendar_interval_days')->nullable();
            $table->decimal('hours_interval', 14, 2)->nullable();
            $table->unsignedBigInteger('strokes_interval')->nullable();
            $table->string('iot_metric_key', 80)->nullable();
            $table->decimal('iot_threshold_value', 16, 4)->nullable();
            $table->timestamp('last_triggered_at')->nullable();
            $table->decimal('last_triggered_hours', 14, 2)->nullable();
            $table->unsignedBigInteger('last_triggered_strokes')->nullable();
            $table->date('next_due_date')->nullable();
            $table->decimal('next_due_hours', 14, 2)->nullable();
            $table->unsignedBigInteger('next_due_strokes')->nullable();
            $table->json('checklist_tasks_json')->nullable();
            $table->json('required_spare_parts_kit_json')->nullable();
            $table->unsignedInteger('estimated_downtime_minutes')->default(0);
            $table->boolean('requires_loto')->default(false);
            $table->json('safety_lockout_procedure_loto')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'plan_code'], 'ieam_plan_code_uq');
            $table->index(['tenant_id', 'is_active', 'trigger_type'], 'ieam_plan_active_idx');
        });
    }

    private function workOrders(): void
    {
        Schema::create('ieam_work_orders', function (Blueprint $table): void {
            $this->base($table);
            $table->string('work_order_number', 40);
            $table->foreignUuid('asset_id')->constrained('ieam_plant_assets')->cascadeOnDelete();
            $table->foreignUuid('plan_id')->nullable()->constrained('ieam_preventive_plans')->nullOnDelete();
            $table->string('maintenance_type', 30);
            $table->string('priority', 30)->default('Medium');
            $table->string('status', 30)->default('Open');
            $table->string('failure_code_iso14224', 40)->nullable();
            $table->text('failure_description')->nullable();
            $table->text('root_cause_analysis')->nullable();
            $table->text('resolution_notes')->nullable();
            $table->uuid('reported_by_operator_id')->nullable();
            $table->uuid('assigned_technician_id')->nullable();
            $table->uuid('external_vendor_id')->nullable();
            $table->decimal('external_vendor_cost', 14, 2)->default(0);
            $table->decimal('internal_labor_hours', 10, 2)->default(0);
            $table->decimal('internal_labor_cost', 14, 2)->default(0);
            $table->decimal('spare_parts_total_cost', 14, 2)->default(0);
            $table->timestamp('machine_stopped_at')->nullable();
            $table->timestamp('machine_restarted_at')->nullable();
            $table->unsignedInteger('actual_downtime_minutes')->default(0);
            $table->boolean('requires_loto')->default(false);
            $table->json('loto_instructions_json')->nullable();
            $table->boolean('safety_permit_signed')->default(false);
            $table->json('loto_checklist_completed_json')->nullable();
            $table->string('operator_signature_hash', 64)->nullable();
            $table->string('technician_signature_hash', 64)->nullable();
            $table->string('reported_via', 20)->nullable();
            $table->timestamp('scheduled_for')->nullable();
            $table->timestamp('started_at')->nullable();
            $table->timestamp('completed_at')->nullable();
            $table->timestamp('verified_at')->nullable();
            $table->timestamp('cancelled_at')->nullable();
            $table->string('cancel_reason', 500)->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'work_order_number'], 'ieam_wo_number_uq');
            $table->index(['tenant_id', 'status'], 'ieam_wo_status_idx');
            $table->index(['asset_id', 'maintenance_type', 'status'], 'ieam_wo_asset_idx');
            $table->index('plan_id', 'ieam_wo_plan_idx');
        });
    }

    private function workOrderParts(): void
    {
        Schema::create('ieam_work_order_spare_parts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('work_order_id')->constrained('ieam_work_orders')->cascadeOnDelete();
            $table->uuid('warehouse_item_id');
            $table->uuid('warehouse_id')->nullable();
            $table->decimal('reserved_qty', 14, 3)->default(0);
            $table->decimal('consumed_qty', 14, 3)->default(0);
            $table->decimal('unit_cost', 14, 4)->default(0);
            $table->uuid('stock_movement_id')->nullable();
            $this->audit($table);

            $table->index(['work_order_id', 'warehouse_item_id'], 'ieam_wop_wo_idx');
            $table->index('warehouse_item_id', 'ieam_wop_item_idx');
        });
    }

    private function criticalSpares(): void
    {
        Schema::create('ieam_critical_spares', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('asset_id')->constrained('ieam_plant_assets')->cascadeOnDelete();
            $table->uuid('warehouse_item_id');
            $table->decimal('min_stock_threshold', 14, 3)->default(0);
            $table->decimal('reorder_qty', 14, 3)->default(0);
            $table->unsignedSmallInteger('lead_time_days')->default(0);
            $table->boolean('is_critical_spare')->default(true);
            $table->timestamp('last_alert_at')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'asset_id', 'warehouse_item_id'], 'ieam_spare_uq');
            $table->index('warehouse_item_id', 'ieam_spare_item_idx');
        });
    }

    private function capacityBlocks(): void
    {
        Schema::create('ieam_capacity_blocks', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('work_center_id')->nullable();
            $table->foreignUuid('asset_id')->constrained('ieam_plant_assets')->cascadeOnDelete();
            $table->foreignUuid('work_order_id')->nullable()->constrained('ieam_work_orders')->nullOnDelete();
            $table->string('kind', 30);
            $table->timestamp('starts_at');
            $table->timestamp('ends_at')->nullable();
            $table->timestamp('released_at')->nullable();
            $this->audit($table);

            $table->index(['work_center_id', 'starts_at'], 'ieam_block_wc_idx');
            $table->index('work_order_id', 'ieam_block_wo_idx');
        });
    }

    private function inspectionSchedules(): void
    {
        Schema::create('ieam_inspection_schedules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('asset_id')->constrained('ieam_plant_assets')->cascadeOnDelete();
            $table->string('jurisdiction', 20);
            $table->string('inspection_type', 60);
            $table->string('regulation_reference', 200)->nullable();
            $table->string('inspecting_body', 120)->nullable();
            $table->unsignedSmallInteger('interval_months');
            $table->date('last_inspected_on')->nullable();
            $table->date('next_due_on')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'asset_id', 'inspection_type'], 'ieam_sched_uq');
            $table->index(['tenant_id', 'next_due_on'], 'ieam_sched_due_idx');
        });
    }

    private function registerEntries(): void
    {
        Schema::create('ieam_register_entries', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('asset_id')->constrained('ieam_plant_assets')->cascadeOnDelete();
            $table->foreignUuid('work_order_id')->nullable()->constrained('ieam_work_orders')->nullOnDelete();
            $table->uuid('schedule_id')->nullable();
            $table->string('jurisdiction', 20);
            $table->string('regulation_reference', 200);
            $table->string('inspection_type', 60);
            $table->json('checklist_snapshot_json');
            $table->string('outcome', 30);
            $table->date('next_mandatory_inspection_date')->nullable();
            $table->string('inspector_name', 160);
            $table->string('inspector_license_or_body', 160)->nullable();
            $table->text('notes')->nullable();
            $table->string('previous_hash', 64)->nullable();
            $table->string('entry_hash', 64);
            $table->text('digital_signature_payload');
            $table->timestamp('signed_at');
            $table->uuid('signed_by')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'jurisdiction', 'signed_at'], 'ieam_reg_juris_idx');
            $table->index(['asset_id', 'signed_at'], 'ieam_reg_asset_idx');
        });
    }
};
