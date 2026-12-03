<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('project_baseline_budgets')) {
            Schema::create('project_baseline_budgets', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('project_id')->index();
                $table->unsignedInteger('version_number')->default(0);
                $table->decimal('contracted_revenue_amount', 18, 4)->default(0);
                $table->decimal('target_gross_margin_pct', 8, 4)->default(0);
                $table->decimal('tolerance_pct', 8, 4)->default(0);
                $table->string('wip_method', 64)->default('poc_cost_to_cost');
                $table->string('status', 32)->default('draft');
                $table->timestamp('locked_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'project_id', 'version_number'], 'pbb_tenant_project_version_unique');
            });
        }

        if (! Schema::hasTable('project_baseline_wbs_cost_lines')) {
            Schema::create('project_baseline_wbs_cost_lines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('baseline_budget_id')->index();
                $table->uuid('wbs_node_id')->index();
                $table->string('cost_category', 64);
                $table->decimal('budgeted_qty', 18, 4)->default(0);
                $table->decimal('budgeted_unit_cost', 18, 4)->default(0);
                $table->decimal('total_baseline_cost', 18, 4)->default(0);
                $table->decimal('approved_variations', 18, 4)->default(0);
                $table->decimal('revised_budget', 18, 4)->default(0);
                $table->decimal('manual_etc_override', 18, 4)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(
                    ['tenant_id', 'baseline_budget_id', 'wbs_node_id', 'cost_category'],
                    'pbwcl_budget_wbs_cat_unique'
                );
            });
        }

        if (! Schema::hasTable('realtime_project_cost_commitments')) {
            Schema::create('realtime_project_cost_commitments', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('project_id')->index();
                $table->uuid('wbs_node_id')->index();
                $table->string('cost_category', 64);
                $table->decimal('committed_uninvoiced_amount', 18, 4)->default(0);
                $table->decimal('received_uninvoiced_accrual_amount', 18, 4)->default(0);
                $table->decimal('actual_invoiced_or_labor_amount', 18, 4)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(
                    ['tenant_id', 'project_id', 'wbs_node_id', 'cost_category'],
                    'rpcc_tenant_proj_wbs_cat_unique'
                );
            });
        }

        if (! Schema::hasTable('earned_value_wip_valuations')) {
            Schema::create('earned_value_wip_valuations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('project_id')->index();
                $table->date('as_of_date')->index();
                $table->decimal('pv_bcws', 18, 4)->default(0);
                $table->decimal('ev_bcwp', 18, 4)->default(0);
                $table->decimal('ac_acwp', 18, 4)->default(0);
                $table->decimal('cv', 18, 4)->default(0);
                $table->decimal('sv', 18, 4)->default(0);
                $table->decimal('cpi', 10, 4)->default(1);
                $table->decimal('spi', 10, 4)->default(1);
                $table->decimal('etc', 18, 4)->default(0);
                $table->decimal('eac', 18, 4)->default(0);
                $table->decimal('poc_pct', 8, 4)->default(0);
                $table->decimal('accrued_wip_asset_amount', 18, 4)->default(0);
                $table->decimal('deferred_revenue_liability_amount', 18, 4)->default(0);
                $table->decimal('onerous_contract_loss_provision_amount', 18, 4)->default(0);
                $table->string('standard_applied', 64);
                $table->uuid('journal_entry_id')->nullable();
                $table->json('tax_schedule_payload')->nullable();
                $table->boolean('cfo_red_alert_triggered')->default(false);
                $table->timestamps();
                $table->softDeletes();
            });
        }

        if (! Schema::hasTable('project_po_budget_derogations')) {
            Schema::create('project_po_budget_derogations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('project_id')->index();
                $table->uuid('wbs_node_id')->index();
                $table->uuid('purchase_order_id')->index();
                $table->string('cost_category', 64);
                $table->decimal('requested_amount', 18, 4);
                $table->decimal('authorized_budget', 18, 4);
                $table->decimal('current_exposure', 18, 4);
                $table->decimal('overrun_amount', 18, 4);
                $table->string('status', 32)->default('pending');
                $table->uuid('decided_by')->nullable();
                $table->timestamp('decided_at')->nullable();
                $table->text('decision_notes')->nullable();
                $table->uuid('change_order_id')->nullable();
                $table->timestamps();
                $table->softDeletes();
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('project_po_budget_derogations');
        Schema::dropIfExists('earned_value_wip_valuations');
        Schema::dropIfExists('realtime_project_cost_commitments');
        Schema::dropIfExists('project_baseline_wbs_cost_lines');
        Schema::dropIfExists('project_baseline_budgets');
    }
};
