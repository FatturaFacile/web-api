<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #202 — CMMS (computerised maintenance management): the five level asset hierarchy with meters and meter readings, preventive / usage based / hybrid
 * maintenance plans with checklists and parts, preventive and corrective work orders with downtime stamps (MTBF / MTTR), the critical spare parts per asset
 * and the reorder requests that feed the procurement requisitions. Tenant isolation is the application level TenantScope. JSON columns instead of JSONB
 * and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->assets();
        $this->meterReadings();
        $this->plans();
        $this->workOrders();
        $this->spareParts();
        $this->reorderRequests();
    }

    public function down(): void
    {
        foreach ([
            'cmms_reorder_requests', 'cmms_spare_parts', 'cmms_work_order_parts', 'cmms_work_order_time_logs', 'cmms_work_order_tasks', 'cmms_work_orders',
            'cmms_plan_parts', 'cmms_plan_tasks', 'cmms_maintenance_plans', 'cmms_meter_readings', 'cmms_assets',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function assets(): void
    {
        if (Schema::hasTable('cmms_assets')) {
            return;
        }

        Schema::create('cmms_assets', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('parent_id')->nullable();
            $table->string('path', 1000)->default('/');
            $table->unsignedSmallInteger('depth')->default(1);
            $table->string('asset_level', 30);
            $table->string('code', 60);
            $table->string('name', 200);
            $table->text('description')->nullable();
            $table->string('serial_number', 120)->nullable();
            $table->string('manufacturer', 160)->nullable();
            $table->string('model', 160)->nullable();
            $table->unsignedSmallInteger('manufacture_year')->nullable();
            $table->date('installation_date')->nullable();
            $table->date('warranty_expires_at')->nullable();
            $table->string('criticality', 20)->default('medium');
            $table->string('operational_status', 30)->default('active');
            $table->string('location', 200)->nullable();
            $table->string('department', 160)->nullable();
            $table->json('specs')->nullable();
            $table->string('barcode', 120)->nullable();
            $table->string('meter_type', 30)->nullable();
            $table->string('meter_unit', 30)->nullable();
            $table->decimal('current_reading', 16, 3)->default(0);
            $table->timestamp('last_reading_at')->nullable();
            $table->decimal('operating_hours_per_day', 5, 2)->default(24);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'cmms_asset_code_uq');
            $table->unique(['tenant_id', 'barcode'], 'cmms_asset_barcode_uq');
            $table->index(['tenant_id', 'parent_id'], 'cmms_asset_parent_idx');
            $table->index(['tenant_id', 'asset_level', 'operational_status'], 'cmms_asset_level_idx');
            $table->index(['tenant_id', 'path'], 'cmms_asset_path_idx');
        });
    }

    private function meterReadings(): void
    {
        if (Schema::hasTable('cmms_meter_readings')) {
            return;
        }

        Schema::create('cmms_meter_readings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('asset_id')->constrained('cmms_assets')->cascadeOnDelete();
            $table->decimal('reading_value', 16, 3);
            $table->decimal('delta', 16, 3)->default(0);
            $table->string('source', 20)->default('manual');
            $table->timestamp('recorded_at');
            $table->uuid('recorded_by')->nullable();
            $table->string('external_ref', 120)->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'asset_id', 'external_ref'], 'cmms_reading_external_uq');
            $table->index(['tenant_id', 'asset_id', 'recorded_at'], 'cmms_reading_asset_idx');
        });
    }

    private function plans(): void
    {
        if (! Schema::hasTable('cmms_maintenance_plans')) {
            Schema::create('cmms_maintenance_plans', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 60);
                $table->string('name', 200);
                $table->text('description')->nullable();
                $table->foreignUuid('asset_id')->constrained('cmms_assets')->cascadeOnDelete();
                $table->string('trigger_type', 20)->default('time');
                $table->unsignedInteger('time_interval')->nullable();
                $table->string('time_unit', 20)->nullable();
                $table->decimal('usage_interval', 16, 3)->nullable();
                $table->unsignedSmallInteger('advance_notice_days')->default(0);
                $table->unsignedSmallInteger('tolerance_days')->default(0);
                $table->unsignedInteger('estimated_duration_minutes')->default(60);
                $table->json('required_skills')->nullable();
                $table->text('safety_instructions')->nullable();
                $table->text('loto_procedure')->nullable();
                $table->string('priority', 20)->default('normal');
                $table->boolean('is_active')->default(true);
                $table->date('next_due_date')->nullable();
                $table->decimal('next_due_reading', 16, 3)->nullable();
                $table->date('anchor_date')->nullable();
                $table->decimal('anchor_reading', 16, 3)->nullable();
                $table->timestamp('last_generated_at')->nullable();
                $table->timestamp('last_completed_at')->nullable();
                $table->decimal('last_completed_reading', 16, 3)->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'cmms_plan_code_uq');
                $table->index(['tenant_id', 'asset_id', 'is_active'], 'cmms_plan_asset_idx');
                $table->index(['tenant_id', 'is_active', 'next_due_date'], 'cmms_plan_due_idx');
            });
        }

        if (! Schema::hasTable('cmms_plan_tasks')) {
            Schema::create('cmms_plan_tasks', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('plan_id')->constrained('cmms_maintenance_plans')->cascadeOnDelete();
                $table->unsignedSmallInteger('sequence')->default(1);
                $table->string('title', 255);
                $table->text('description')->nullable();
                $table->string('task_type', 20)->default('boolean');
                $table->string('unit', 30)->nullable();
                $table->decimal('min_value', 16, 4)->nullable();
                $table->decimal('max_value', 16, 4)->nullable();
                $table->boolean('is_required')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'plan_id', 'sequence'], 'cmms_plan_task_idx');
            });
        }

        if (! Schema::hasTable('cmms_plan_parts')) {
            Schema::create('cmms_plan_parts', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('plan_id')->constrained('cmms_maintenance_plans')->cascadeOnDelete();
                $table->uuid('product_id');
                $table->decimal('quantity', 14, 4)->default(1);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'plan_id'], 'cmms_plan_part_idx');
            });
        }
    }

    private function workOrders(): void
    {
        if (! Schema::hasTable('cmms_work_orders')) {
            Schema::create('cmms_work_orders', function (Blueprint $table): void {
                $this->base($table);
                $table->string('number', 40);
                $table->string('type', 20)->default('corrective');
                $table->string('status', 20)->default('open');
                $table->string('priority', 20)->default('normal');
                $table->foreignUuid('asset_id')->constrained('cmms_assets')->cascadeOnDelete();
                $table->uuid('plan_id')->nullable();
                $table->string('cycle_key', 160)->nullable();
                $table->string('title', 255);
                $table->text('description')->nullable();
                $table->string('failure_mode', 255)->nullable();
                $table->text('symptom')->nullable();
                $table->text('root_cause')->nullable();
                $table->text('resolution_notes')->nullable();
                $table->text('waiting_reason')->nullable();
                $table->timestamp('failed_at')->nullable();
                $table->timestamp('scheduled_for')->nullable();
                $table->date('due_date')->nullable();
                $table->timestamp('started_at')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->timestamp('restored_at')->nullable();
                $table->timestamp('closed_at')->nullable();
                $table->unsignedInteger('downtime_minutes')->default(0);
                $table->unsignedInteger('labor_minutes')->default(0);
                $table->decimal('labor_cost', 14, 2)->default(0);
                $table->decimal('parts_cost', 14, 2)->default(0);
                $table->decimal('total_cost', 14, 2)->default(0);
                $table->uuid('assigned_to_user_id')->nullable();
                $table->uuid('technician_id')->nullable();
                $table->uuid('requested_by')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'number'], 'cmms_wo_number_uq');
                $table->unique(['tenant_id', 'cycle_key'], 'cmms_wo_cycle_uq');
                $table->index(['tenant_id', 'status', 'priority'], 'cmms_wo_status_idx');
                $table->index(['tenant_id', 'asset_id', 'type'], 'cmms_wo_asset_idx');
                $table->index(['tenant_id', 'type', 'failed_at'], 'cmms_wo_failure_idx');
            });
        }

        if (! Schema::hasTable('cmms_work_order_tasks')) {
            Schema::create('cmms_work_order_tasks', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('work_order_id')->constrained('cmms_work_orders')->cascadeOnDelete();
                $table->unsignedSmallInteger('sequence')->default(1);
                $table->string('title', 255);
                $table->text('description')->nullable();
                $table->string('task_type', 20)->default('boolean');
                $table->string('unit', 30)->nullable();
                $table->decimal('min_value', 16, 4)->nullable();
                $table->decimal('max_value', 16, 4)->nullable();
                $table->boolean('is_required')->default(true);
                $table->boolean('result_boolean')->nullable();
                $table->decimal('result_value', 16, 4)->nullable();
                $table->text('result_text')->nullable();
                $table->boolean('is_ok')->nullable();
                $table->text('notes')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->uuid('completed_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'work_order_id', 'sequence'], 'cmms_wo_task_idx');
            });
        }

        if (! Schema::hasTable('cmms_work_order_time_logs')) {
            Schema::create('cmms_work_order_time_logs', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('work_order_id')->constrained('cmms_work_orders')->cascadeOnDelete();
                $table->uuid('user_id')->nullable();
                $table->timestamp('started_at');
                $table->timestamp('ended_at')->nullable();
                $table->unsignedInteger('minutes')->default(0);
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'work_order_id'], 'cmms_wo_time_idx');
            });
        }

        if (! Schema::hasTable('cmms_work_order_parts')) {
            Schema::create('cmms_work_order_parts', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('work_order_id')->constrained('cmms_work_orders')->cascadeOnDelete();
                $table->uuid('product_id');
                $table->uuid('warehouse_id')->nullable();
                $table->decimal('quantity_planned', 14, 4)->default(0);
                $table->decimal('quantity_consumed', 14, 4)->default(0);
                $table->decimal('unit_cost', 14, 4)->default(0);
                $table->uuid('stock_movement_id')->nullable();
                $table->timestamp('consumed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'work_order_id'], 'cmms_wo_part_idx');
                $table->index(['tenant_id', 'product_id'], 'cmms_wo_part_product_idx');
            });
        }
    }

    private function spareParts(): void
    {
        if (Schema::hasTable('cmms_spare_parts')) {
            return;
        }

        Schema::create('cmms_spare_parts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('asset_id')->constrained('cmms_assets')->cascadeOnDelete();
            $table->uuid('product_id');
            $table->uuid('warehouse_id')->nullable();
            $table->uuid('supplier_id')->nullable();
            $table->decimal('recommended_quantity', 14, 4)->default(1);
            $table->boolean('is_critical')->default(false);
            $table->unsignedSmallInteger('lead_time_days')->default(0);
            $table->decimal('reorder_point', 14, 4)->default(0);
            $table->decimal('min_stock', 14, 4)->default(0);
            $table->decimal('safety_stock', 14, 4)->default(0);
            $table->decimal('reorder_quantity', 14, 4)->default(0);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'asset_id', 'product_id'], 'cmms_spare_part_uq');
            $table->index(['tenant_id', 'product_id'], 'cmms_spare_part_product_idx');
        });
    }

    private function reorderRequests(): void
    {
        if (Schema::hasTable('cmms_reorder_requests')) {
            return;
        }

        Schema::create('cmms_reorder_requests', function (Blueprint $table): void {
            $this->base($table);
            $table->string('number', 40);
            $table->uuid('spare_part_id')->nullable();
            $table->uuid('product_id');
            $table->uuid('warehouse_id')->nullable();
            $table->decimal('quantity', 14, 4);
            $table->string('status', 20)->default('pending');
            $table->string('trigger', 20)->default('manual');
            $table->uuid('work_order_id')->nullable();
            $table->uuid('purchase_requisition_id')->nullable();
            $table->uuid('requested_by')->nullable();
            $table->uuid('decided_by')->nullable();
            $table->timestamp('decided_at')->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'number'], 'cmms_reorder_number_uq');
            $table->index(['tenant_id', 'status'], 'cmms_reorder_status_idx');
            $table->index(['tenant_id', 'product_id', 'status'], 'cmms_reorder_product_idx');
        });
    }
};
