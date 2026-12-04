<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #450 (Mod 204) — job cost allocation and three level full costing: overhead pools with their allocation keys, the monthly allocation runs (what-if
 * simulation, consolidation, reversal), the indirect hours reconciliation, the immutable cost postings per job and the monthly job full cost snapshots.
 * The run header is called job_cost_allocation_runs because cost_allocation_runs already belongs to the cost center step-down of Mod 064 Controlling.
 * Tenant isolation is the application level TenantScope. JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    private const array BASES = ['std', 'act'];

    private const array LINES = ['revenue', 'direct_materials', 'direct_labor', 'subcontracting', 'indirect_labor', 'industrial_overhead', 'general_admin', 'first_margin', 'second_margin', 'third_margin'];

    public function up(): void
    {
        $this->pools();
        $this->runs();
        $this->driverWeights();
        $this->reconciliations();
        $this->postings();
        $this->snapshots();
    }

    public function down(): void
    {
        foreach (['job_full_cost_snapshots', 'job_indirect_cost_postings', 'indirect_hour_reconciliations', 'allocation_driver_weights', 'job_cost_allocation_runs', 'cost_allocation_pools'] as $table) {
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

    private function pools(): void
    {
        if (Schema::hasTable('cost_allocation_pools')) {
            return;
        }

        Schema::create('cost_allocation_pools', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->string('cost_tier', 30);
            $table->string('driver_type', 40);
            $table->string('fallback_driver_type', 40)->nullable();
            $table->json('source_account_codes')->nullable();
            $table->json('source_cost_center_ids')->nullable();
            $table->json('eligibility_filters')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'code'], 'jca_pool_code_uq');
            $table->index(['tenant_id', 'cost_tier', 'is_active'], 'jca_pool_tier_idx');
        });
    }

    private function runs(): void
    {
        if (Schema::hasTable('job_cost_allocation_runs')) {
            return;
        }

        Schema::create('job_cost_allocation_runs', function (Blueprint $table): void {
            $this->base($table);
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->string('status', 30)->default('draft_simulation');
            $table->decimal('total_pool_amount', 18, 2)->default(0);
            $table->decimal('total_indirect_labor_amount', 18, 2)->default(0);
            $table->decimal('total_allocated_amount', 18, 2)->default(0);
            $table->decimal('total_indirect_hours', 18, 2)->default(0);
            $table->unsignedInteger('jobs_count')->default(0);
            $table->string('journal_reference', 60)->nullable();
            $table->string('reversal_reference', 60)->nullable();
            $table->json('preview')->nullable();
            $table->text('notes')->nullable();
            $table->timestamp('simulated_at')->nullable();
            $table->timestamp('consolidated_at')->nullable();
            $table->uuid('consolidated_by')->nullable();
            $table->timestamp('reversed_at')->nullable();
            $table->uuid('reversed_by')->nullable();
            $table->text('reversal_reason')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'period_year', 'period_month', 'status'], 'jca_run_period_idx');
            $table->unique(['tenant_id', 'journal_reference'], 'jca_run_journal_uq');
        });
    }

    private function driverWeights(): void
    {
        if (Schema::hasTable('allocation_driver_weights')) {
            return;
        }

        Schema::create('allocation_driver_weights', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('run_id')->nullable();
            $table->uuid('pool_id');
            $table->uuid('project_id');
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->string('driver_type', 40);
            $table->decimal('raw_base_value', 18, 4)->default(0);
            $table->decimal('weight_percentage', 18, 6)->default(0);
            $table->boolean('is_manual_override')->default(false);
            $this->audit($table);

            $table->foreign('run_id', 'jca_weight_run_fk')->references('id')->on('job_cost_allocation_runs')->cascadeOnDelete();
            $table->foreign('pool_id', 'jca_weight_pool_fk')->references('id')->on('cost_allocation_pools')->cascadeOnDelete();
            $table->index(['tenant_id', 'pool_id', 'period_year', 'period_month'], 'jca_weight_period_idx');
            $table->index(['tenant_id', 'run_id'], 'jca_weight_run_idx');
            $table->index(['tenant_id', 'project_id'], 'jca_weight_project_idx');
        });
    }

    private function reconciliations(): void
    {
        if (Schema::hasTable('indirect_hour_reconciliations')) {
            return;
        }

        Schema::create('indirect_hour_reconciliations', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('run_id');
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->uuid('employee_id');
            $table->uuid('department_id')->nullable();
            $table->decimal('payroll_hours', 18, 2)->default(0);
            $table->decimal('direct_hours', 18, 2)->default(0);
            $table->decimal('indirect_hours', 18, 2)->default(0);
            $table->decimal('overbooked_hours', 18, 2)->default(0);
            $table->decimal('hourly_cost_rate', 18, 6)->default(0);
            $table->decimal('indirect_cost', 18, 2)->default(0);
            $this->audit($table);

            $table->foreign('run_id', 'jca_recon_run_fk')->references('id')->on('job_cost_allocation_runs')->cascadeOnDelete();
            $table->index(['tenant_id', 'run_id'], 'jca_recon_run_idx');
            $table->index(['tenant_id', 'employee_id', 'period_year', 'period_month'], 'jca_recon_employee_idx');
        });
    }

    private function postings(): void
    {
        if (Schema::hasTable('job_indirect_cost_postings')) {
            return;
        }

        Schema::create('job_indirect_cost_postings', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('run_id');
            $table->uuid('pool_id')->nullable();
            $table->uuid('project_id');
            $table->date('posting_date');
            $table->string('posting_type', 30);
            $table->decimal('driver_base', 18, 4)->default(0);
            $table->decimal('weight_percentage', 18, 6)->default(0);
            $table->decimal('amount', 18, 2);
            $table->string('journal_reference', 60);
            $table->uuid('reverses_posting_id')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('run_id', 'jca_post_run_fk')->references('id')->on('job_cost_allocation_runs')->cascadeOnDelete();
            $table->index(['tenant_id', 'run_id'], 'jca_post_run_idx');
            $table->index(['tenant_id', 'project_id', 'posting_date'], 'jca_post_project_idx');
            $table->index(['tenant_id', 'journal_reference'], 'jca_post_journal_idx');
        });
    }

    private function snapshots(): void
    {
        if (Schema::hasTable('job_full_cost_snapshots')) {
            return;
        }

        Schema::create('job_full_cost_snapshots', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('run_id');
            $table->uuid('project_id');
            $table->string('project_number', 60)->nullable();
            $table->string('project_name', 200)->nullable();
            $table->uuid('customer_id')->nullable();
            $table->uuid('project_manager_id')->nullable();
            $table->string('project_status', 40)->nullable();
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->date('period_end');
            $table->decimal('progress_percentage', 8, 4)->default(0);

            foreach (self::BASES as $basis) {
                foreach (self::LINES as $line) {
                    $table->decimal($basis.'_'.$line, 18, 2)->default(0);
                }
            }

            $table->boolean('wip_eligible')->default(false);
            $table->string('wip_framework', 30)->nullable();
            $table->decimal('wip_valuation', 18, 2)->default(0);
            $table->timestamp('reversed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('run_id', 'jca_snap_run_fk')->references('id')->on('job_cost_allocation_runs')->cascadeOnDelete();
            $table->unique(['tenant_id', 'run_id', 'project_id'], 'jca_snap_run_project_uq');
            $table->index(['tenant_id', 'period_year', 'period_month'], 'jca_snap_period_idx');
            $table->index(['tenant_id', 'project_id'], 'jca_snap_project_idx');
        });
    }
};
