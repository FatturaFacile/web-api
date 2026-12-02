<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 147 (Issue #393): loans and mortgages (IT EURIBOR / CH SARON), leasing (OIC 12 / IFRS 16 / FER 13) and bank
 * guarantees, with the unified amortization schedule and the benchmark rate history.
 *
 * No engine specific SQL (SQLite and PostgreSQL). Amounts are decimal(18,4), rates decimal(18,6).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->referenceRates();
        $this->loans();
        $this->leasing();
        $this->installments();
        $this->maxicanonePostings();
        $this->facilityLines();
        $this->guarantees();
        $this->guaranteeCommissions();
        $this->guaranteeAlerts();
    }

    public function down(): void
    {
        foreach ([
            'bank_guarantee_alerts', 'bank_guarantee_commissions', 'bank_guarantees_sureties', 'guarantee_facility_lines',
            'leasing_maxicanone_postings', 'loan_leasing_amortization_installments', 'leasing_contracts',
            'financial_loans_mortgages', 'reference_interest_rates',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
        $table->uuid('company_id')->nullable();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function referenceRates(): void
    {
        if (Schema::hasTable('reference_interest_rates')) {
            return;
        }
        Schema::create('reference_interest_rates', function (Blueprint $table): void {
            $this->base($table);
            $table->string('benchmark', 20);
            $table->string('category', 40)->default('');
            $table->date('fixing_date');
            $table->decimal('rate_percent', 18, 6);
            $table->string('source', 80)->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'benchmark', 'category', 'fixing_date'], 'rir_fixing_uq');
            $table->index(['tenant_id', 'benchmark', 'fixing_date'], 'rir_bench_idx');
        });
    }

    private function loans(): void
    {
        if (Schema::hasTable('financial_loans_mortgages')) {
            return;
        }
        Schema::create('financial_loans_mortgages', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('bank_partner_id')->constrained('contacts')->restrictOnDelete();
            $table->uuid('ledger_account_id')->nullable();
            $table->uuid('interest_expense_account_id')->nullable();
            $table->uuid('fees_expense_account_id')->nullable();
            $table->uuid('payment_bank_account_id')->nullable();
            $table->string('code', 40);
            $table->string('description', 255)->nullable();
            $table->string('contract_number', 80)->nullable();
            $table->string('jurisdiction', 2);
            $table->string('loan_type', 40);
            $table->string('mortgage_rank', 20)->default('none');
            $table->string('currency', 3);
            $table->decimal('principal_amount', 18, 4);
            $table->decimal('residual_principal', 18, 4);
            $table->date('disbursement_date');
            $table->date('first_installment_date');
            $table->date('maturity_date');
            $table->unsignedSmallInteger('duration_months');
            $table->string('installment_frequency', 20);
            $table->string('interest_type', 40);
            $table->decimal('base_rate_percent', 18, 6)->default(0);
            $table->decimal('spread_bps', 10, 2)->default(0);
            $table->decimal('floor_rate_percent', 18, 6)->nullable();
            $table->decimal('cap_rate_percent', 18, 6)->nullable();
            $table->unsignedSmallInteger('saron_lookback_days')->default(5);
            $table->boolean('saron_observation_shift')->default(false);
            $table->string('amortization_method', 40);
            $table->string('amortization_mode', 20)->default('direct');
            $table->decimal('amortizing_amount', 18, 4)->nullable();
            $table->unsignedSmallInteger('amortization_months')->nullable();
            $table->date('borrower_retirement_date')->nullable();
            $table->string('day_count_convention', 20);
            $table->decimal('ancillary_fees_per_installment', 18, 4)->default(0);
            $table->decimal('upfront_costs', 18, 4)->default(0);
            $table->decimal('early_settlement_penalty_percent', 10, 4)->default(0);
            $table->decimal('taeg_isc_percent', 18, 6)->nullable();
            $table->decimal('tegm_usury_threshold_percent', 18, 6)->nullable();
            $table->string('status', 20)->default('draft');
            $table->uuid('renegotiated_from_id')->nullable();
            $table->date('settled_at')->nullable();
            $table->timestamp('schedule_generated_at')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'code'], 'flm_code_uq');
            $table->index(['tenant_id', 'status'], 'flm_status_idx');
            $table->index(['tenant_id', 'bank_partner_id'], 'flm_bank_idx');
            $table->index(['tenant_id', 'maturity_date'], 'flm_maturity_idx');
        });
    }

    private function leasing(): void
    {
        if (Schema::hasTable('leasing_contracts')) {
            return;
        }
        Schema::create('leasing_contracts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('lessor_company_id')->constrained('contacts')->restrictOnDelete();
            $table->uuid('linked_asset_id')->nullable();
            $table->uuid('lease_liability_account_id')->nullable();
            $table->uuid('interest_expense_account_id')->nullable();
            $table->uuid('lease_cost_account_id')->nullable();
            $table->uuid('prepaid_account_id')->nullable();
            $table->uuid('asset_acquisition_account_id')->nullable();
            $table->uuid('payment_bank_account_id')->nullable();
            $table->string('contract_number', 80);
            $table->string('description', 255)->nullable();
            $table->string('currency', 3);
            $table->decimal('asset_value', 18, 4);
            $table->decimal('initial_down_payment_maxicanone', 18, 4)->default(0);
            $table->unsignedSmallInteger('monthly_installments_count');
            $table->decimal('periodic_installment_amount', 18, 4);
            $table->decimal('final_redemption_buyout_amount', 18, 4)->default(0);
            $table->string('installment_frequency', 20)->default('monthly');
            $table->decimal('implicit_interest_rate_tir', 18, 6)->nullable();
            $table->date('start_date');
            $table->date('end_date');
            $table->unsignedInteger('total_contract_days');
            $table->unsignedSmallInteger('useful_life_months')->nullable();
            $table->string('accounting_method', 40);
            $table->string('status', 20)->default('active');
            $table->timestamp('schedule_generated_at')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'contract_number'], 'lsc_number_uq');
            $table->index(['tenant_id', 'status'], 'lsc_status_idx');
            $table->index(['tenant_id', 'lessor_company_id'], 'lsc_lessor_idx');
        });
    }

    private function installments(): void
    {
        if (Schema::hasTable('loan_leasing_amortization_installments')) {
            return;
        }
        Schema::create('loan_leasing_amortization_installments', function (Blueprint $table): void {
            $this->base($table);
            $table->string('owner_type', 10);
            $table->uuid('owner_id');
            $table->unsignedSmallInteger('installment_number');
            $table->date('due_date');
            $table->date('period_start_date');
            $table->date('period_end_date');
            $table->unsignedSmallInteger('day_count_days');
            $table->decimal('applied_annual_rate_percent', 18, 6);
            $table->decimal('opening_principal', 18, 4);
            $table->decimal('principal_share', 18, 4);
            $table->decimal('interest_share', 18, 4);
            $table->decimal('ancillary_fees', 18, 4)->default(0);
            $table->decimal('total_installment_amount', 18, 4);
            $table->decimal('closing_principal', 18, 4);
            $table->decimal('indirect_amortization_contribution', 18, 4)->default(0);
            $table->decimal('maxicanone_deferral_quota', 18, 4)->default(0);
            $table->boolean('is_recalculated')->default(false);
            $table->string('payment_status', 20)->default('scheduled');
            $table->uuid('journal_entry_id')->nullable();
            $table->timestamp('posted_at')->nullable();
            $table->date('paid_at')->nullable();
            $table->timestamp('cashflow_synced_at')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'owner_type', 'owner_id', 'installment_number'], 'llai_owner_nr_uq');
            $table->index(['tenant_id', 'owner_type', 'owner_id'], 'llai_owner_idx');
            $table->index(['tenant_id', 'due_date', 'payment_status'], 'llai_due_idx');
        });
    }

    private function maxicanonePostings(): void
    {
        if (Schema::hasTable('leasing_maxicanone_postings')) {
            return;
        }
        Schema::create('leasing_maxicanone_postings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('leasing_contract_id')->constrained('leasing_contracts')->cascadeOnDelete();
            $table->unsignedSmallInteger('fiscal_year');
            $table->unsignedSmallInteger('days');
            $table->decimal('competence_amount', 18, 4);
            $table->decimal('deferred_end_of_year', 18, 4);
            $table->decimal('movement_amount', 18, 4);
            $table->uuid('journal_entry_id')->nullable();
            $table->timestamp('posted_at')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'leasing_contract_id', 'fiscal_year'], 'lmp_year_uq');
            $table->index(['tenant_id', 'leasing_contract_id'], 'lmp_lease_idx');
        });
    }

    private function facilityLines(): void
    {
        if (Schema::hasTable('guarantee_facility_lines')) {
            return;
        }
        Schema::create('guarantee_facility_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('issuer_bank_id')->constrained('contacts')->restrictOnDelete();
            $table->string('code', 40);
            $table->string('description', 255)->nullable();
            $table->string('currency', 3);
            $table->decimal('ceiling_amount', 18, 4);
            $table->date('valid_from')->nullable();
            $table->date('valid_until')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);
            $table->unique(['tenant_id', 'code'], 'gfl_code_uq');
            $table->index(['tenant_id', 'issuer_bank_id'], 'gfl_bank_idx');
        });
    }

    private function guarantees(): void
    {
        if (Schema::hasTable('bank_guarantees_sureties')) {
            return;
        }
        Schema::create('bank_guarantees_sureties', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('issuer_bank_or_insurance_id')->constrained('contacts')->restrictOnDelete();
            $table->foreignUuid('beneficiary_partner_id')->constrained('contacts')->restrictOnDelete();
            $table->foreignUuid('credit_facility_line_id')->nullable()->constrained('guarantee_facility_lines')->nullOnDelete();
            $table->uuid('commission_expense_account_id')->nullable();
            $table->string('guarantee_number', 80);
            $table->string('guarantee_purpose', 40);
            $table->string('description', 255)->nullable();
            $table->string('currency', 3);
            $table->decimal('guaranteed_amount', 18, 4);
            $table->decimal('commission_rate_percent', 18, 6)->default(0);
            $table->string('commission_billing_frequency', 20)->default('quarterly');
            $table->decimal('minimum_commission_amount', 18, 4)->default(0);
            $table->date('issue_date');
            $table->date('expiry_date');
            $table->date('project_completion_expected_date')->nullable();
            $table->boolean('auto_renewal_flag')->default(false);
            $table->unsignedSmallInteger('auto_renewal_notice_days')->default(0);
            $table->date('released_returned_at')->nullable();
            $table->date('called_at')->nullable();
            $table->decimal('called_amount', 18, 4)->nullable();
            $table->string('status', 20)->default('active');
            $table->text('notes')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'guarantee_number'], 'bgs_number_uq');
            $table->index(['tenant_id', 'status', 'expiry_date'], 'bgs_status_idx');
            $table->index(['tenant_id', 'credit_facility_line_id'], 'bgs_facility_idx');
        });
    }

    private function guaranteeCommissions(): void
    {
        if (Schema::hasTable('bank_guarantee_commissions')) {
            return;
        }
        Schema::create('bank_guarantee_commissions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('bank_guarantee_id')->constrained('bank_guarantees_sureties')->cascadeOnDelete();
            $table->date('period_start_date');
            $table->date('period_end_date');
            $table->date('due_date');
            $table->decimal('base_amount', 18, 4);
            $table->decimal('rate_percent', 18, 6);
            $table->decimal('commission_amount', 18, 4);
            $table->string('status', 20)->default('scheduled');
            $table->uuid('journal_entry_id')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'bank_guarantee_id', 'period_start_date'], 'bgc_period_uq');
            $table->index(['tenant_id', 'due_date', 'status'], 'bgc_due_idx');
        });
    }

    private function guaranteeAlerts(): void
    {
        if (Schema::hasTable('bank_guarantee_alerts')) {
            return;
        }
        Schema::create('bank_guarantee_alerts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('bank_guarantee_id')->nullable()->constrained('bank_guarantees_sureties')->cascadeOnDelete();
            $table->foreignUuid('credit_facility_line_id')->nullable()->constrained('guarantee_facility_lines')->cascadeOnDelete();
            $table->string('alert_type', 40);
            $table->string('dedupe_key', 160);
            $table->string('severity', 10);
            $table->date('due_date');
            $table->json('params')->nullable();
            $table->string('status', 20)->default('open');
            $table->timestamp('acknowledged_at')->nullable();
            $table->uuid('acknowledged_by')->nullable();
            $this->audit($table);
            $table->unique(['tenant_id', 'dedupe_key'], 'bga_alert_uq');
            $table->index(['tenant_id', 'status', 'due_date'], 'bga_status_idx');
        });
    }
};
