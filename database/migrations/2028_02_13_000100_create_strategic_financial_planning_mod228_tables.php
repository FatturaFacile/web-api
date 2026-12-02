<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #474 (Mod 228) — multi-year strategic financial planning: three statement plans (IT OIC / CH Swiss GAAP FER), scenarios with their
 * parametric drivers, headcount / capex / debt plans, bank covenant thresholds, the projected monthly statements and the solvency assessments
 * (DSCR, Art. 2086 c.c., Art. 725 / 725a / 725b CO). Tenant isolation is the application level TenantScope. No engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    /** @var list<string> */
    private const array TABLES = [
        'financial_plans', 'financial_scenarios', 'scenario_assumptions', 'plan_headcount_lines', 'plan_capex_items', 'plan_debt_facilities',
        'covenant_thresholds', 'projected_statements_monthly', 'solvency_assessments',
    ];

    public function up(): void
    {
        $this->plans();
        $this->scenarios();
        $this->assumptions();
        $this->headcount();
        $this->capex();
        $this->debts();
        $this->covenants();
        $this->statements();
        $this->assessments();
    }

    public function down(): void
    {
        foreach (array_reverse(self::TABLES) as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
        $table->uuid('company_id')->nullable();
        $table->index('tenant_id');
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function plans(): void
    {
        if (Schema::hasTable('financial_plans')) {
            return;
        }

        Schema::create('financial_plans', function (Blueprint $table): void {
            $this->base($table);
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->string('jurisdiction', 10);
            $table->string('currency', 3)->default('EUR');
            $table->decimal('fx_chf_eur', 14, 6)->nullable();
            $table->unsignedSmallInteger('horizon_months')->default(36);
            $table->date('start_month');
            $table->string('status', 20)->default('draft');
            $table->string('opening_source', 20)->default('manual');
            $table->date('opening_as_of')->nullable();
            $table->json('opening_snapshot')->nullable();
            $this->audit($table);
            $table->index(['tenant_id', 'status']);
        });
    }

    private function scenarios(): void
    {
        if (Schema::hasTable('financial_scenarios')) {
            return;
        }

        Schema::create('financial_scenarios', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plan_id')->constrained('financial_plans')->cascadeOnDelete();
            $table->string('kind', 20);
            $table->string('name', 160)->nullable();
            $table->unsignedSmallInteger('sort_order')->default(0);
            $table->json('revenue_mix')->nullable();
            $this->audit($table);
            $table->index(['plan_id', 'sort_order']);
        });
    }

    private function assumptions(): void
    {
        if (Schema::hasTable('scenario_assumptions')) {
            return;
        }

        Schema::create('scenario_assumptions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('scenario_id')->constrained('financial_scenarios')->cascadeOnDelete();
            $table->string('driver_key', 60);
            $table->decimal('value', 18, 4);
            $table->unsignedSmallInteger('month_from')->nullable();
            $table->unsignedSmallInteger('month_to')->nullable();
            $this->audit($table);
            $table->index(['scenario_id', 'driver_key']);
        });
    }

    private function headcount(): void
    {
        if (Schema::hasTable('plan_headcount_lines')) {
            return;
        }

        Schema::create('plan_headcount_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plan_id')->constrained('financial_plans')->cascadeOnDelete();
            $table->string('role', 120);
            $table->decimal('headcount', 10, 2);
            $table->decimal('gross_annual_salary', 18, 2);
            $table->unsignedSmallInteger('start_month');
            $table->unsignedSmallInteger('end_month')->nullable();
            $this->audit($table);
            $table->index('plan_id');
        });
    }

    private function capex(): void
    {
        if (Schema::hasTable('plan_capex_items')) {
            return;
        }

        Schema::create('plan_capex_items', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plan_id')->constrained('financial_plans')->cascadeOnDelete();
            $table->string('category', 120);
            $table->decimal('amount', 18, 2);
            $table->unsignedSmallInteger('month');
            $table->unsignedSmallInteger('useful_life_months');
            $table->unsignedSmallInteger('depreciation_start_month');
            $this->audit($table);
            $table->index('plan_id');
        });
    }

    private function debts(): void
    {
        if (Schema::hasTable('plan_debt_facilities')) {
            return;
        }

        Schema::create('plan_debt_facilities', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plan_id')->constrained('financial_plans')->cascadeOnDelete();
            $table->string('name', 160);
            $table->decimal('principal', 18, 2);
            $table->unsignedSmallInteger('start_month');
            $table->unsignedSmallInteger('duration_months');
            $table->string('amortization', 10);
            $table->string('benchmark', 10);
            $table->decimal('fixed_rate_pct', 8, 4)->default(0);
            $table->decimal('spread_bps', 8, 2)->default(0);
            $this->audit($table);
            $table->index('plan_id');
        });
    }

    private function covenants(): void
    {
        if (Schema::hasTable('covenant_thresholds')) {
            return;
        }

        Schema::create('covenant_thresholds', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('plan_id')->constrained('financial_plans')->cascadeOnDelete();
            $table->string('code', 30);
            $table->string('comparator', 3);
            $table->decimal('threshold', 18, 4);
            $table->decimal('warning_margin', 18, 4)->default(0);
            $table->boolean('is_active')->default(true);
            $this->audit($table);
            $table->index(['plan_id', 'code']);
        });
    }

    private function statements(): void
    {
        if (Schema::hasTable('projected_statements_monthly')) {
            return;
        }

        Schema::create('projected_statements_monthly', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('scenario_id')->constrained('financial_scenarios')->cascadeOnDelete();
            $table->unsignedSmallInteger('month_index');
            $table->date('period');
            $table->json('income');
            $table->json('balance');
            $table->json('cashflow');
            $table->json('debt');
            $table->decimal('ending_cash', 18, 2);
            $table->decimal('ebitda', 18, 2);
            $table->decimal('net_income', 18, 2);
            $table->decimal('balance_check', 18, 2)->default(0);
            $table->unsignedSmallInteger('solver_iterations')->default(1);
            $table->timestamp('calculated_at')->nullable();
            $this->audit($table);
            $table->index(['scenario_id', 'month_index']);
        });
    }

    private function assessments(): void
    {
        if (Schema::hasTable('solvency_assessments')) {
            return;
        }

        Schema::create('solvency_assessments', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('scenario_id')->constrained('financial_scenarios')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('assessment_group', 20);
            $table->string('status', 10);
            $table->decimal('worst_value', 18, 4)->nullable();
            $table->decimal('threshold', 18, 4)->nullable();
            $table->unsignedSmallInteger('first_warning_month')->nullable();
            $table->unsignedSmallInteger('first_breach_month')->nullable();
            $table->json('details')->nullable();
            $table->timestamp('evaluated_at')->nullable();
            $this->audit($table);
            $table->index(['scenario_id', 'code']);
        });
    }
};
