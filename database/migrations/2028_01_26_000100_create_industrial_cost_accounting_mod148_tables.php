<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #394 (Mod 148) — advanced industrial cost accounting: hierarchical cost centers (BAB / Betriebsabrechnungsbogen), allocation drivers and the
 * driver matrices, activity pools (ABC), the allocation cascade runs (step-down and reciprocal) with their per-center results, the ABC product cost
 * calculations with the three contribution margin levels, and the WIP / finished goods valuations (OIC 13 Italy, CO / Swiss GAAP FER Switzerland).
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only reference data, such as the
 * default drivers). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL). Rates and driver quantities are decimal(18,6),
 * money decimal(18,4).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->costCenters();
        $this->drivers();
        $this->driverMatrices();
        $this->activityPools();
        $this->runs();
        $this->periodResults();
        $this->productCalculations();
        $this->wipValuations();
    }

    public function down(): void
    {
        foreach ([
            'wip_inventory_valuations', 'abc_product_cost_calculations', 'cost_center_period_results', 'cost_allocation_cascade_runs',
            'abc_activity_pools', 'cost_center_driver_matrices', 'cost_allocation_drivers', 'industrial_cost_centers',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function costCenters(): void
    {
        if (Schema::hasTable('industrial_cost_centers')) {
            return;
        }

        Schema::create('industrial_cost_centers', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('parent_id')->nullable();
            $table->string('code', 40);
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->string('category', 30);
            $table->string('sub_category', 40)->nullable();
            // Position in the step-down waterfall: a center only cedes costs to the centers that come after it.
            $table->unsignedInteger('allocation_order')->default(0);
            $table->decimal('capacity_normal_hours', 18, 6)->default(0);
            $table->decimal('capacity_practical_hours', 18, 6)->default(0);
            $table->decimal('fixed_cost_pool', 18, 4)->default(0);
            $table->decimal('variable_cost_pool', 18, 4)->default(0);
            // Swiss imputed costs (Kalkulatorische Kosten): replacement-value depreciation delta and imputed interest on the invested capital.
            $table->decimal('kalkulatorische_depreciation_delta', 18, 4)->default(0);
            $table->decimal('kalkulatorische_interest_rate', 18, 6)->default(0);
            $table->decimal('invested_capital_base', 18, 4)->default(0);
            $table->decimal('standard_hourly_rate', 18, 6)->default(0);
            // Links to the ERP: the MES machine center that feeds the hours, and the general ledger account prefix that feeds the primary costs.
            $table->uuid('mes_machine_center_id')->nullable();
            $table->string('gl_account_prefix', 20)->nullable();
            $table->boolean('is_active')->default(true);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'indcc_code_uq');
            $table->index(['tenant_id', 'category', 'allocation_order'], 'indcc_cat_idx');
            $table->index(['parent_id'], 'indcc_parent_idx');
        });
    }

    private function drivers(): void
    {
        if (Schema::hasTable('cost_allocation_drivers')) {
            return;
        }

        Schema::create('cost_allocation_drivers', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('name', 160);
            $table->string('unit_of_measure', 40);
            $table->string('source_module', 30)->default('MANUAL');
            $table->string('driver_type', 20)->default('VARIABLE');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'costdrv_code_uq');
        });
    }

    private function driverMatrices(): void
    {
        if (Schema::hasTable('cost_center_driver_matrices')) {
            return;
        }

        Schema::create('cost_center_driver_matrices', function (Blueprint $table): void {
            $this->base($table);
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->foreignUuid('source_cost_center_id')->constrained('industrial_cost_centers')->cascadeOnDelete();
            $table->foreignUuid('target_cost_center_id')->constrained('industrial_cost_centers')->cascadeOnDelete();
            $table->foreignUuid('driver_id')->nullable()->constrained('cost_allocation_drivers')->nullOnDelete();
            $table->decimal('driver_quantity', 18, 6)->default(0);
            // A fixed split in percent wins over the driver volume (0..100).
            $table->decimal('allocation_percentage', 9, 4)->nullable();
            $table->boolean('is_override')->default(false);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'period_year', 'period_month', 'source_cost_center_id', 'target_cost_center_id', 'driver_id'], 'ccdm_cell_uq');
            $table->index(['tenant_id', 'period_year', 'period_month'], 'ccdm_period_idx');
        });
    }

    private function activityPools(): void
    {
        if (Schema::hasTable('abc_activity_pools')) {
            return;
        }

        Schema::create('abc_activity_pools', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('cost_center_id')->nullable()->constrained('industrial_cost_centers')->nullOnDelete();
            $table->string('code', 40);
            $table->string('name', 160);
            $table->string('activity_type', 40);
            $table->foreignUuid('driver_id')->nullable()->constrained('cost_allocation_drivers')->nullOnDelete();
            $table->decimal('total_activity_cost', 18, 4)->default(0);
            $table->decimal('total_driver_volume', 18, 6)->default(0);
            $table->decimal('calculated_rate_per_driver_unit', 18, 6)->default(0);
            $table->decimal('standard_rate_per_driver_unit', 18, 6)->default(0);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'abcpool_code_uq');
        });
    }

    private function runs(): void
    {
        if (Schema::hasTable('cost_allocation_cascade_runs')) {
            return;
        }

        Schema::create('cost_allocation_cascade_runs', function (Blueprint $table): void {
            $this->base($table);
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->string('accounting_standard', 20);
            $table->string('allocation_method', 20);
            $table->string('status', 20)->default('DRAFT');
            $table->json('step_down_allocations_json')->nullable();
            $table->json('kalkulatorische_adjustments_json')->nullable();
            $table->json('analytical_journal_entries_json')->nullable();
            $table->json('hours_input_json')->nullable();
            $table->uuid('executed_by')->nullable();
            $table->dateTime('closed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'period_year', 'period_month', 'status'], 'ccrun_period_idx');
        });
    }

    private function periodResults(): void
    {
        if (Schema::hasTable('cost_center_period_results')) {
            return;
        }

        Schema::create('cost_center_period_results', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('run_id')->constrained('cost_allocation_cascade_runs')->cascadeOnDelete();
            $table->foreignUuid('cost_center_id')->constrained('industrial_cost_centers')->cascadeOnDelete();
            $table->decimal('primary_fixed_costs', 18, 4)->default(0);
            $table->decimal('primary_variable_costs', 18, 4)->default(0);
            $table->decimal('kalkulatorische_costs', 18, 4)->default(0);
            $table->decimal('secondary_received_costs', 18, 4)->default(0);
            $table->decimal('secondary_ceded_costs', 18, 4)->default(0);
            $table->decimal('total_allocated_cost', 18, 4)->default(0);
            $table->decimal('actual_hours', 18, 6)->default(0);
            $table->decimal('standard_hours_allowed', 18, 6)->default(0);
            $table->decimal('capacity_normal_hours', 18, 6)->default(0);
            $table->decimal('actual_hourly_rate', 18, 6)->default(0);
            $table->decimal('standard_hourly_rate', 18, 6)->default(0);
            $table->decimal('price_variance', 18, 4)->default(0);
            $table->decimal('efficiency_variance', 18, 4)->default(0);
            $table->decimal('volume_absorption_variance', 18, 4)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['run_id', 'cost_center_id'], 'ccpr_run_center_uq');
        });
    }

    private function productCalculations(): void
    {
        if (Schema::hasTable('abc_product_cost_calculations')) {
            return;
        }

        Schema::create('abc_product_cost_calculations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('run_id')->nullable()->constrained('cost_allocation_cascade_runs')->nullOnDelete();
            $table->uuid('product_id')->nullable();
            $table->uuid('production_order_id')->nullable();
            $table->string('lot_number', 60)->nullable();
            $table->string('product_family', 80)->nullable();
            $table->uuid('customer_id')->nullable();
            $table->string('valuation_strategy', 20);
            $table->decimal('batch_quantity', 18, 6);
            $table->decimal('direct_material_cost', 18, 4)->default(0);
            $table->decimal('direct_labor_cost', 18, 4)->default(0);
            $table->decimal('direct_machine_cost', 18, 4)->default(0);
            $table->json('abc_indirect_activities_json')->nullable();
            $table->decimal('total_industrial_cost', 18, 4)->default(0);
            $table->decimal('commercial_admin_overhead_cost', 18, 4)->default(0);
            $table->decimal('full_commercial_cost', 18, 4)->default(0);
            $table->decimal('unit_industrial_cost', 18, 6)->default(0);
            $table->decimal('unit_full_cost', 18, 6)->default(0);
            $table->decimal('traditional_unit_cost', 18, 6)->default(0);
            $table->decimal('selling_price', 18, 6)->default(0);
            $table->decimal('contribution_margin_1', 18, 4)->default(0);
            $table->decimal('contribution_margin_2', 18, 4)->default(0);
            $table->decimal('contribution_margin_3', 18, 4)->default(0);
            $table->boolean('is_low_volume_margin_erosion')->default(false);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'created_at'], 'abcpc_created_idx');
            $table->index(['tenant_id', 'product_family'], 'abcpc_family_idx');
        });
    }

    private function wipValuations(): void
    {
        if (Schema::hasTable('wip_inventory_valuations')) {
            return;
        }

        Schema::create('wip_inventory_valuations', function (Blueprint $table): void {
            $this->base($table);
            $table->unsignedSmallInteger('fiscal_year');
            $table->unsignedTinyInteger('period_month');
            $table->string('accounting_standard', 20);
            $table->uuid('warehouse_id')->nullable();
            $table->uuid('product_id')->nullable();
            $table->string('product_label', 160)->nullable();
            $table->string('item_type', 30);
            $table->decimal('quantity', 18, 6);
            $table->decimal('completion_percentage', 9, 4)->default(100);
            $table->decimal('direct_cost_component', 18, 4)->default(0);
            $table->decimal('indirect_industrial_overhead_component', 18, 4)->default(0);
            $table->decimal('excluded_sub_activity_cost', 18, 4)->default(0);
            $table->decimal('excluded_admin_commercial_cost', 18, 4)->default(0);
            $table->decimal('unit_valuation', 18, 6)->default(0);
            $table->decimal('total_valuation', 18, 4)->default(0);
            $table->dateTime('exported_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'fiscal_year', 'period_month', 'accounting_standard'], 'wipval_period_idx');
        });
    }
};
