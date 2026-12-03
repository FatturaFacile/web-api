<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Master Production Schedule and demand forecasting (Mod 062): planning horizons with their time fences, the item
 * schedules (lot sizing, safety stock), the time buckets (forecast, firm orders, netting, suggested and confirmed receipts,
 * PAB and ATP), the audit trail of manual cell overrides, the rough-cut capacity (RCCP) load rows and the released MPS lines
 * that MRP I & II (Mod 063) reads as independent demand. Cross-module references (item, product, warehouse, work centre,
 * calendar) are plain uuid columns. Every table carries a nullable tenant_id.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('mps_planning_horizons', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 48);
            $table->string('name', 160);
            $table->boolean('is_active')->default(true);
            $table->date('horizon_start');
            $table->date('horizon_end');
            $table->date('anchor_date');
            $table->string('bucket_granularity', 16);
            $table->unsignedSmallInteger('frozen_time_fence_days')->default(0);
            $table->unsignedSmallInteger('slushy_time_fence_days')->default(0);
            $table->unsignedSmallInteger('liquid_time_fence_days')->default(0);
            $table->string('net_demand_consumption_rule', 48);
            $table->unsignedTinyInteger('consumption_backward_buckets')->default(1);
            $table->unsignedTinyInteger('consumption_forward_buckets')->default(1);
            $table->uuid('working_calendar_id')->nullable();
            $table->dateTime('last_import_at')->nullable();
            $table->dateTime('last_recalculated_at')->nullable();
            $table->dateTime('released_at')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'is_active']);
        });

        Schema::create('mps_item_schedules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('mps_planning_horizon_id')->constrained('mps_planning_horizons')->cascadeOnDelete();
            $table->uuid('mfg_item_id');
            $table->uuid('product_id')->nullable();
            $table->uuid('warehouse_id')->nullable();
            $table->string('lot_sizing_policy', 32);
            $table->decimal('fixed_order_qty', 18, 4)->default(0);
            $table->decimal('eoq_qty', 18, 4)->default(0);
            $table->unsignedTinyInteger('period_order_buckets')->default(1);
            $table->decimal('minimum_order_qty', 18, 4)->default(0);
            $table->decimal('order_multiple_qty', 18, 4)->default(0);
            $table->unsignedSmallInteger('lead_time_days')->default(0);
            $table->decimal('safety_stock_qty', 18, 4)->default(0);
            $table->decimal('initial_on_hand_qty', 18, 4)->default(0);
            $table->string('net_demand_consumption_rule', 48)->nullable();
            $table->decimal('sales_quota_share_pct', 7, 4)->default(0);
            $table->string('status', 24)->default('Draft');
            $this->audit($table);

            $table->index(['tenant_id', 'mps_planning_horizon_id', 'mfg_item_id'], 'mps_sched_tenant_horizon_item_index');
        });

        Schema::create('mps_time_buckets', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('mps_item_schedule_id')->constrained('mps_item_schedules')->cascadeOnDelete();
            $table->uuid('mps_planning_horizon_id');
            $table->unsignedSmallInteger('bucket_index');
            $table->date('period_start');
            $table->date('period_end');
            $table->unsignedSmallInteger('working_days_count')->default(0);
            $table->string('time_fence_zone', 12)->default('Liquid');
            $table->boolean('is_frozen')->default(false);
            $table->boolean('is_manually_locked')->default(false);
            $table->decimal('forecast_demand_qty', 18, 4)->default(0);
            $table->boolean('forecast_is_manual')->default(false);
            $table->decimal('firm_sales_order_qty', 18, 4)->default(0);
            $table->decimal('consumed_forecast_qty', 18, 4)->default(0);
            $table->decimal('net_demand_qty', 18, 4)->default(0);
            $table->decimal('suggested_mps_receipt_qty', 18, 4)->default(0);
            $table->decimal('confirmed_mps_receipt_qty', 18, 4)->nullable();
            $table->boolean('confirmed_is_manual')->default(false);
            $table->decimal('projected_available_balance_pab', 18, 4)->default(0);
            $table->decimal('available_to_promise_atp', 18, 4)->nullable();
            $table->text('override_reason')->nullable();
            $table->dateTime('released_at')->nullable();
            $this->audit($table);

            $table->unique(['mps_item_schedule_id', 'period_start'], 'mps_bucket_schedule_period_unique');
            $table->index(['tenant_id', 'mps_planning_horizon_id', 'period_start'], 'mps_bucket_tenant_horizon_period_index');
        });

        Schema::create('mps_override_logs', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('mps_time_bucket_id')->index();
            $table->uuid('mps_item_schedule_id');
            $table->string('field', 48);
            $table->decimal('old_value', 18, 4)->nullable();
            $table->decimal('new_value', 18, 4)->nullable();
            $table->string('time_fence_zone', 12);
            $table->boolean('management_override')->default(false);
            $table->text('reason')->nullable();
            $table->uuid('user_id')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'mps_item_schedule_id'], 'mps_override_tenant_schedule_index');
        });

        Schema::create('mps_rccp_loads', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('mps_planning_horizon_id')->constrained('mps_planning_horizons')->cascadeOnDelete();
            $table->uuid('work_center_id');
            $table->string('work_center_name', 160);
            $table->date('period_start');
            $table->date('period_end');
            $table->decimal('available_hours', 18, 4)->default(0);
            $table->decimal('required_hours', 18, 4)->default(0);
            $table->decimal('load_pct', 10, 2)->default(0);
            $table->boolean('is_overloaded')->default(false);
            $this->audit($table);

            $table->index(['tenant_id', 'mps_planning_horizon_id', 'period_start'], 'mps_rccp_tenant_horizon_period_index');
        });

        Schema::create('mps_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('mfg_item_id');
            $table->date('due_date');
            $table->decimal('quantity', 18, 4);
            $table->uuid('mps_planning_horizon_id');
            $table->uuid('mps_item_schedule_id');
            $table->uuid('mps_time_bucket_id')->unique();
            $table->dateTime('released_at');
            $table->uuid('released_by')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'due_date'], 'mps_lines_tenant_due_index');
            $table->index(['tenant_id', 'mfg_item_id'], 'mps_lines_tenant_item_index');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('mps_lines');
        Schema::dropIfExists('mps_rccp_loads');
        Schema::dropIfExists('mps_override_logs');
        Schema::dropIfExists('mps_time_buckets');
        Schema::dropIfExists('mps_item_schedules');
        Schema::dropIfExists('mps_planning_horizons');
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->timestamps();
        $table->softDeletes();
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
    }
};
