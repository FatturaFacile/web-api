<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #344 (Mod 067) — manufacturing costing: versioned multi-level standard cost rollups (item summaries and the exploded tree), the cost ledger of each
 * production order (planned versus actual per cost bucket, WIP balance, settlement), the immutable ledger entries of every WIP posting, the variance
 * decomposition of each order and the co/by-product cost allocation rules.
 * Tenant isolation is the application level TenantScope. JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL). Unit costs and
 * rates are decimal(18,6), quantities decimal(18,4), amounts decimal(18,4). References to the manufacturing tables are plain uuid columns (indexed).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->versions();
        $this->itemBreakdowns();
        $this->rollupNodes();
        $this->orderLedgers();
        $this->ledgerEntries();
        $this->varianceBreakdowns();
        $this->coProductRules();
    }

    public function down(): void
    {
        foreach ([
            'co_product_cost_allocation_rules', 'production_cost_variance_breakdowns', 'production_cost_ledger_entries', 'production_order_cost_ledgers',
            'standard_cost_rollup_nodes', 'standard_cost_item_breakdowns', 'standard_cost_rollup_versions',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function versions(): void
    {
        if (Schema::hasTable('standard_cost_rollup_versions')) {
            return;
        }

        Schema::create('standard_cost_rollup_versions', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('name', 160);
            $table->unsignedSmallInteger('fiscal_year');
            $table->date('effective_from');
            $table->date('effective_to')->nullable();
            $table->string('status', 20)->default('simulated');
            $table->string('valuation_standard', 30);
            $table->string('currency_code', 3);
            $table->text('notes')->nullable();
            $table->json('root_item_ids')->nullable();
            $table->unsignedInteger('items_count')->default(0);
            $table->unsignedInteger('nodes_count')->default(0);
            $table->decimal('total_standard_value', 18, 4)->default(0);
            $table->timestamp('calculated_at')->nullable();
            $table->timestamp('frozen_at')->nullable();
            $table->uuid('frozen_by')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'scrv_code_uq');
            $table->index(['tenant_id', 'fiscal_year', 'status'], 'scrv_year_idx');
        });
    }

    private function itemBreakdowns(): void
    {
        if (Schema::hasTable('standard_cost_item_breakdowns')) {
            return;
        }

        Schema::create('standard_cost_item_breakdowns', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('rollup_version_id');
            $table->uuid('mfg_item_id');
            $table->uuid('bom_id')->nullable();
            $table->uuid('routing_id')->nullable();
            $table->unsignedSmallInteger('low_level')->default(0);
            $table->boolean('is_manufactured')->default(false);
            $table->decimal('base_quantity', 18, 4)->default(1);
            $table->decimal('component_material_cost', 18, 6)->default(0);
            $table->decimal('direct_labor_cost', 18, 6)->default(0);
            $table->decimal('machine_run_and_setup_cost', 18, 6)->default(0);
            $table->decimal('subcontracting_cost', 18, 6)->default(0);
            $table->decimal('manufacturing_overhead_surcharge', 18, 6)->default(0);
            $table->decimal('co_product_by_product_credit', 18, 6)->default(0);
            $table->decimal('total_standard_unit_cost', 18, 6)->default(0);
            $table->decimal('excluded_non_production_cost', 18, 6)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['rollup_version_id', 'mfg_item_id'], 'scib_item_uq');
            $table->index(['tenant_id', 'mfg_item_id'], 'scib_tenant_item_idx');
            $table->foreign('rollup_version_id')->references('id')->on('standard_cost_rollup_versions')->cascadeOnDelete();
        });
    }

    private function rollupNodes(): void
    {
        if (Schema::hasTable('standard_cost_rollup_nodes')) {
            return;
        }

        Schema::create('standard_cost_rollup_nodes', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('rollup_version_id');
            $table->uuid('root_item_id');
            $table->uuid('parent_node_id')->nullable();
            $table->string('node_type', 12)->default('item');
            $table->unsignedSmallInteger('level')->default(0);
            $table->unsignedInteger('sequence')->default(0);
            $table->uuid('item_id')->nullable();
            $table->uuid('bom_id')->nullable();
            $table->uuid('routing_id')->nullable();
            $table->uuid('subcontracting_phase_id')->nullable();
            $table->uuid('cost_center_id')->nullable();
            $table->string('label', 200)->nullable();
            $table->decimal('quantity_per_parent', 18, 6)->default(1);
            $table->decimal('scrap_factor', 10, 6)->default(0);
            $table->decimal('component_material_cost', 18, 6)->default(0);
            $table->decimal('direct_labor_cost', 18, 6)->default(0);
            $table->decimal('machine_run_and_setup_cost', 18, 6)->default(0);
            $table->decimal('subcontracting_cost', 18, 6)->default(0);
            $table->decimal('manufacturing_overhead_surcharge', 18, 6)->default(0);
            $table->decimal('co_product_by_product_credit', 18, 6)->default(0);
            $table->decimal('total_standard_unit_cost', 18, 6)->default(0);
            $table->decimal('extended_cost', 18, 6)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['rollup_version_id', 'root_item_id', 'sequence'], 'scrn_tree_idx');
            $table->index(['tenant_id', 'item_id'], 'scrn_item_idx');
            $table->foreign('rollup_version_id')->references('id')->on('standard_cost_rollup_versions')->cascadeOnDelete();
        });
    }

    private function orderLedgers(): void
    {
        if (Schema::hasTable('production_order_cost_ledgers')) {
            return;
        }

        Schema::create('production_order_cost_ledgers', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('production_order_id');
            $table->uuid('standard_cost_rollup_version_id')->nullable();
            $table->string('valuation_method', 20)->default('standard_cost');
            $table->string('status', 20)->default('open');
            $table->string('currency_code', 3);
            foreach ([
                'planned_material_cost', 'actual_material_cost', 'planned_labor_cost', 'actual_labor_cost', 'planned_machine_cost', 'actual_machine_cost',
                'planned_subcontracting_cost', 'actual_subcontracting_cost', 'planned_overhead_cost', 'applied_overhead_cost', 'co_product_allocated_cost',
                'by_product_scrap_credit', 'current_wip_balance', 'settled_finished_goods_value', 'total_variance_amount',
            ] as $column) {
                $table->decimal($column, 18, 4)->default(0);
            }
            $table->decimal('planned_labor_minutes', 18, 4)->default(0);
            $table->decimal('actual_labor_minutes', 18, 4)->default(0);
            $table->decimal('planned_machine_minutes', 18, 4)->default(0);
            $table->decimal('actual_machine_minutes', 18, 4)->default(0);
            $table->decimal('actual_unit_cost', 18, 6)->default(0);
            $table->decimal('standard_unit_cost', 18, 6)->default(0);
            $table->decimal('target_quantity', 18, 4)->default(0);
            $table->decimal('completed_quantity', 18, 4)->default(0);
            $table->decimal('scrapped_quantity', 18, 4)->default(0);
            $table->boolean('post_to_gl')->default(true);
            $table->timestamp('settled_at')->nullable();
            $table->uuid('settled_by')->nullable();
            $table->uuid('settlement_journal_entry_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'production_order_id'], 'pocl_order_uq');
            $table->index(['tenant_id', 'status'], 'pocl_status_idx');
        });
    }

    private function ledgerEntries(): void
    {
        if (Schema::hasTable('production_cost_ledger_entries')) {
            return;
        }

        Schema::create('production_cost_ledger_entries', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('cost_ledger_id');
            $table->uuid('production_order_id');
            $table->string('entry_type', 30);
            $table->date('posting_date');
            $table->string('source_type', 60)->nullable();
            $table->string('source_id', 64)->nullable();
            $table->uuid('mfg_item_id')->nullable();
            $table->uuid('work_center_id')->nullable();
            $table->decimal('quantity', 18, 4)->default(0);
            $table->decimal('standard_rate', 18, 6)->default(0);
            $table->decimal('actual_rate', 18, 6)->default(0);
            $table->decimal('standard_amount', 18, 4)->default(0);
            $table->decimal('actual_amount', 18, 4)->default(0);
            $table->decimal('wip_delta', 18, 4)->default(0);
            $table->decimal('wip_balance_after', 18, 4)->default(0);
            $table->uuid('journal_entry_id')->nullable();
            $table->string('description', 240)->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamp('created_at')->nullable();
            $table->softDeletes();

            $table->unique(['cost_ledger_id', 'entry_type', 'source_type', 'source_id'], 'pcle_source_unique');
            $table->index(['tenant_id', 'production_order_id', 'posting_date'], 'pcle_order_idx');
            $table->foreign('cost_ledger_id')->references('id')->on('production_order_cost_ledgers')->cascadeOnDelete();
        });
    }

    private function varianceBreakdowns(): void
    {
        if (Schema::hasTable('production_cost_variance_breakdowns')) {
            return;
        }

        Schema::create('production_cost_variance_breakdowns', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('cost_ledger_id');
            $table->uuid('production_order_id');
            $table->uuid('mfg_item_id')->nullable();
            $table->uuid('work_center_id')->nullable();
            $table->string('scope', 12)->default('order');
            $table->string('line_reference', 64)->nullable();
            $table->string('label', 200)->nullable();
            $table->string('department_code', 40)->nullable();
            $table->date('settled_on');
            $table->decimal('standard_cost_for_output', 18, 4)->default(0);
            $table->decimal('actual_cost', 18, 4)->default(0);
            foreach ([
                'material_usage_variance', 'material_price_variance', 'scrap_yield_variance', 'labor_efficiency_variance', 'labor_rate_variance',
                'machine_efficiency_variance', 'machine_rate_variance', 'subcontracting_variance', 'overhead_absorption_variance', 'total_variance',
            ] as $column) {
                $table->decimal($column, 18, 4)->default(0);
            }
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'production_order_id', 'scope'], 'pcvb_order_idx');
            $table->index(['tenant_id', 'settled_on'], 'pcvb_settled_idx');
            $table->foreign('cost_ledger_id')->references('id')->on('production_order_cost_ledgers')->cascadeOnDelete();
        });
    }

    private function coProductRules(): void
    {
        if (Schema::hasTable('co_product_cost_allocation_rules')) {
            return;
        }

        Schema::create('co_product_cost_allocation_rules', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('bom_id');
            $table->uuid('product_item_id');
            $table->string('product_type', 12);
            $table->string('allocation_method', 30);
            $table->decimal('output_ratio_qty', 18, 4)->default(1);
            $table->decimal('unit_sales_price', 18, 6)->default(0);
            $table->decimal('further_processing_cost_unit', 18, 6)->default(0);
            $table->decimal('selling_cost_unit', 18, 6)->default(0);
            $table->decimal('physical_basis_unit', 18, 6)->default(0);
            $table->decimal('fixed_percentage', 8, 4)->nullable();
            $table->boolean('is_active')->default(true);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'bom_id', 'product_item_id'], 'cpcr_output_uq');
            $table->index(['tenant_id', 'bom_id'], 'cpcr_bom_idx');
        });
    }
};
