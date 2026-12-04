<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 235 — Multi-echelon inventory optimization (issue #481): optimization policies (per company or per warehouse), the monthly ABC x XYZ
 * classification snapshots, the seasonal demand indices, the dynamic safety stock / reorder point / EOQ calculations and the inter-branch
 * transfer suggestions (transfer vs. buy). Tenant isolation is enforced by the BelongsToTenant global scope (nullable tenant_id on every
 * table). Dialect-agnostic: runs identically on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    /**
     * @var list<string>
     */
    private const array TABLES = [
        'inter_branch_transfer_suggestions', 'safety_stock_calculations', 'seasonal_indices', 'abc_xyz_classifications', 'inventory_optimization_policies',
    ];

    public function up(): void
    {
        $this->policies();
        $this->classifications();
        $this->seasonalIndices();
        $this->safetyStock();
        $this->transferSuggestions();
    }

    public function down(): void
    {
        foreach (self::TABLES as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function policies(): void
    {
        if (Schema::hasTable('inventory_optimization_policies')) {
            return;
        }

        Schema::create('inventory_optimization_policies', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            // Null = the default policy of the company; a value overrides it for one warehouse / branch.
            $table->foreignUuid('warehouse_id')->nullable()->constrained('warehouses')->cascadeOnDelete();
            $table->string('abc_criterion', 30)->default('revenue');
            $table->decimal('abc_a_pct', 5, 2)->default(80);
            $table->decimal('abc_b_pct', 5, 2)->default(15);
            $table->decimal('abc_c_pct', 5, 2)->default(5);
            $table->unsignedSmallInteger('lookback_months')->default(12);
            $table->decimal('xyz_x_max_cv', 8, 4)->default(0.5);
            $table->decimal('xyz_y_max_cv', 8, 4)->default(1.0);
            $table->decimal('intermittent_zero_ratio', 5, 4)->default(0.6);
            $table->decimal('croston_alpha', 4, 3)->default(0.2);
            // Target service level in percent per quadrant: {"AX": 99, "AY": 98, ...}.
            $table->json('service_levels');
            $table->unsignedSmallInteger('excess_stock_days')->default(60);
            $table->decimal('ordering_cost', 12, 2)->default(50);
            $table->decimal('holding_cost_rate_pct', 6, 2)->default(20);
            $table->unsignedSmallInteger('review_period_days')->default(30);
            $table->unsignedSmallInteger('default_lead_time_days')->default(14);
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'warehouse_id'], 'iop_scope_uq');
            $table->index(['tenant_id', 'is_active'], 'iop_active_ix');
        });
    }

    private function classifications(): void
    {
        if (Schema::hasTable('abc_xyz_classifications')) {
            return;
        }

        Schema::create('abc_xyz_classifications', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->foreignUuid('stock_item_id')->constrained('stock_items')->cascadeOnDelete();
            // Null = the classification of the item over the whole company; a value is the classification inside one warehouse.
            $table->foreignUuid('warehouse_id')->nullable()->constrained('warehouses')->cascadeOnDelete();
            $table->string('abc_class', 1);
            $table->string('xyz_class', 1);
            $table->string('combined_quadrant', 2);
            $table->decimal('metric_value', 18, 4)->default(0);
            $table->decimal('cumulative_share_pct', 7, 4)->default(0);
            $table->decimal('mean_demand', 18, 6)->default(0);
            $table->decimal('std_dev_demand', 18, 6)->default(0);
            $table->decimal('coefficient_of_variation', 12, 6)->default(0);
            $table->boolean('is_intermittent_croston')->default(false);
            $table->decimal('croston_demand_rate', 18, 6)->nullable();
            $table->decimal('target_service_level_pct', 6, 3)->default(95);
            $table->decimal('z_score', 8, 5)->default(0);
            $table->decimal('stock_value', 18, 2)->default(0);
            $this->audit($table);

            $table->unique(['tenant_id', 'period_year', 'period_month', 'stock_item_id', 'warehouse_id'], 'axc_period_item_uq');
            $table->index(['tenant_id', 'period_year', 'period_month', 'combined_quadrant'], 'axc_quadrant_ix');
            $table->index(['tenant_id', 'warehouse_id', 'period_year', 'period_month'], 'axc_warehouse_ix');
        });
    }

    private function seasonalIndices(): void
    {
        if (Schema::hasTable('seasonal_indices')) {
            return;
        }

        Schema::create('seasonal_indices', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('stock_item_id')->constrained('stock_items')->cascadeOnDelete();
            // Fallback on the category when the item has too little history of its own.
            $table->foreignUuid('category_id')->nullable()->constrained('stock_item_categories')->nullOnDelete();
            $table->foreignUuid('warehouse_id')->nullable()->constrained('warehouses')->cascadeOnDelete();
            $table->unsignedTinyInteger('month');
            $table->decimal('seasonality_index', 10, 4)->default(1);
            $table->decimal('historical_avg_demand', 18, 6)->default(0);
            $table->decimal('de_seasonalized_demand', 18, 6)->default(0);
            $table->boolean('is_default')->default(true);
            $table->timestamp('calculated_at')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'stock_item_id', 'warehouse_id', 'month'], 'si_item_month_uq');
            $table->index(['tenant_id', 'warehouse_id', 'month'], 'si_warehouse_ix');
        });
    }

    private function safetyStock(): void
    {
        if (Schema::hasTable('safety_stock_calculations')) {
            return;
        }

        Schema::create('safety_stock_calculations', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('stock_item_id')->constrained('stock_items')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->date('calculation_date');
            $table->string('combined_quadrant', 2)->nullable();
            $table->decimal('avg_daily_demand', 18, 6)->default(0);
            $table->decimal('seasonal_daily_demand', 18, 6)->default(0);
            $table->decimal('demand_std_dev', 18, 6)->default(0);
            $table->decimal('avg_lead_time_days', 10, 4)->default(0);
            $table->decimal('lead_time_std_dev_days', 10, 4)->default(0);
            $table->string('lead_time_source', 20)->default('policy');
            $table->unsignedInteger('lead_time_sample_size')->default(0);
            $table->decimal('target_service_level_pct', 6, 3)->default(95);
            $table->decimal('z_score', 8, 5)->default(0);
            $table->decimal('safety_stock_qty', 18, 4)->default(0);
            $table->decimal('reorder_point_qty', 18, 4)->default(0);
            $table->decimal('economic_order_quantity', 18, 4)->default(0);
            $table->decimal('annual_demand', 18, 4)->default(0);
            $table->decimal('ordering_cost', 12, 2)->default(0);
            $table->decimal('unit_holding_cost', 14, 4)->default(0);
            $table->decimal('unit_cost', 14, 4)->default(0);
            $table->decimal('current_stock_qty', 18, 4)->default(0);
            $table->decimal('available_stock_qty', 18, 4)->default(0);
            // What is missing to refill the warehouse and how much of it still has to be bought once the transfer suggestions are deducted.
            $table->decimal('needed_qty', 18, 4)->default(0);
            $table->decimal('suggested_po_qty', 18, 4)->default(0);
            $table->string('suggested_action', 20)->default('OK');
            $this->audit($table);

            $table->unique(['tenant_id', 'stock_item_id', 'warehouse_id', 'calculation_date'], 'ssc_item_wh_date_uq');
            $table->index(['tenant_id', 'warehouse_id', 'calculation_date'], 'ssc_warehouse_ix');
            $table->index(['tenant_id', 'combined_quadrant'], 'ssc_quadrant_ix');
            $table->index(['tenant_id', 'suggested_action'], 'ssc_action_ix');
        });
    }

    private function transferSuggestions(): void
    {
        if (Schema::hasTable('inter_branch_transfer_suggestions')) {
            return;
        }

        Schema::create('inter_branch_transfer_suggestions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('stock_item_id')->constrained('stock_items')->cascadeOnDelete();
            $table->foreignUuid('source_warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->foreignUuid('destination_warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->decimal('suggested_qty', 18, 4);
            $table->decimal('source_available_qty', 18, 4)->default(0);
            $table->decimal('source_excess_qty', 18, 4)->default(0);
            $table->decimal('destination_current_qty', 18, 4)->default(0);
            $table->decimal('destination_rop', 18, 4)->default(0);
            $table->decimal('estimated_transfer_cost', 14, 2)->default(0);
            $table->decimal('estimated_po_savings', 14, 2)->default(0);
            $table->string('status', 12)->default('PENDING');
            $table->foreignUuid('generated_transfer_order_id')->nullable()->constrained('transfer_orders')->nullOnDelete();
            $table->uuid('approved_by')->nullable();
            $table->timestamp('approved_at')->nullable();
            $table->uuid('rejected_by')->nullable();
            $table->timestamp('rejected_at')->nullable();
            $table->string('rejection_reason', 500)->nullable();
            $table->date('calculation_date');
            $this->audit($table);

            $table->index(['tenant_id', 'status', 'calculation_date'], 'ibts_status_ix');
            $table->index(['tenant_id', 'stock_item_id', 'destination_warehouse_id', 'status'], 'ibts_item_dest_ix');
            $table->index(['tenant_id', 'source_warehouse_id'], 'ibts_source_ix');
        });
    }
};
