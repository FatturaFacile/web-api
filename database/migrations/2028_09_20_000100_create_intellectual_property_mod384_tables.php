<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #630 (Mod 384) — intellectual property portfolio (patents, utility models, designs, trademarks, domains, know-how, software copyright), statutory
 * deadlines and annuities, employee inventor awards, licensing agreements with royalty statements (tiers, advance recoupment, minimum guarantee, CDI CH-IT
 * withholding) and the Patent Box ledgers (CH Art. 24a-24b LAID, IT D.L. 146/2021 110% with 8-year recapture). Tenant isolation is the application level
 * TenantScope (nullable tenant_id on every row); JSON columns instead of JSONB and no engine specific SQL, so the same migration runs on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->families();
        $this->filings();
        $this->annuities();
        $this->inventorAwards();
        $this->agreements();
        $this->statements();
        $this->patentBoxLedgers();
    }

    public function down(): void
    {
        foreach (['ip_patent_box_nexus_ledgers', 'ip_royalty_statements', 'ip_licensing_agreements', 'ip_inventor_awards', 'ip_annuity_renewal_schedules', 'ip_national_filings', 'ip_families'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function families(): void
    {
        if (Schema::hasTable('ip_families')) {
            return;
        }

        Schema::create('ip_families', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('title', 255);
            $table->text('abstract')->nullable();
            $table->string('ip_type', 30);
            $table->string('status', 30)->default('DRAFT');
            $table->date('earliest_priority_date')->nullable();
            $table->string('priority_country_code', 3)->nullable();
            $table->string('priority_application_number', 60)->nullable();
            $table->foreignUuid('rd_project_id')->nullable()->constrained('projects')->nullOnDelete();
            $table->json('protected_product_skus')->nullable();
            $table->decimal('oecd_nexus_ratio', 5, 4)->nullable();
            $table->json('metadata')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'ipfam_code_uq');
            $table->index(['tenant_id', 'ip_type', 'status'], 'ipfam_type_status_idx');
            $table->index(['tenant_id', 'rd_project_id'], 'ipfam_project_idx');
        });
    }

    private function filings(): void
    {
        if (Schema::hasTable('ip_national_filings')) {
            return;
        }

        Schema::create('ip_national_filings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('ip_family_id')->constrained('ip_families')->cascadeOnDelete();
            $table->string('jurisdiction_office', 20);
            $table->string('country_code', 3);
            $table->string('application_number', 80);
            $table->date('filing_date');
            $table->string('publication_number', 80)->nullable();
            $table->date('publication_date')->nullable();
            $table->string('registration_grant_number', 80)->nullable();
            $table->date('registration_grant_date')->nullable();
            $table->date('expiration_date')->nullable();
            $table->date('priority_deadline_12m_6m')->nullable();
            $table->date('pct_national_phase_deadline_30m_31m')->nullable();
            $table->json('nice_class_numbers')->nullable();
            $table->string('trademark_mark_type', 20)->nullable();
            $table->boolean('watch_service_active')->default(false);
            $table->date('opposition_deadline')->nullable();
            $table->string('opposition_status', 20)->default('NONE');
            $table->foreignUuid('patent_attorney_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->foreignUuid('intangible_asset_id')->nullable()->constrained('eam_fixed_assets')->nullOnDelete();
            $table->string('status', 30)->default('FILED');
            $table->text('notes')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'jurisdiction_office', 'application_number'], 'ipfil_application_uq');
            $table->index(['tenant_id', 'ip_family_id'], 'ipfil_family_idx');
            $table->index(['tenant_id', 'country_code', 'status'], 'ipfil_country_idx');
            $table->index(['tenant_id', 'opposition_deadline'], 'ipfil_opposition_idx');
        });
    }

    private function annuities(): void
    {
        if (Schema::hasTable('ip_annuity_renewal_schedules')) {
            return;
        }

        Schema::create('ip_annuity_renewal_schedules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('ip_national_filing_id')->constrained('ip_national_filings')->cascadeOnDelete();
            $table->unsignedSmallInteger('annuity_year_or_cycle');
            $table->string('fee_type', 30);
            $table->date('due_date');
            $table->date('grace_period_end_date');
            $table->decimal('official_fee_amount', 15, 2)->default(0);
            $table->decimal('attorney_fee_amount', 15, 2)->default(0);
            $table->decimal('late_surcharge_amount', 15, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->dateTime('alert_90d_sent_at')->nullable();
            $table->dateTime('alert_60d_sent_at')->nullable();
            $table->dateTime('alert_30d_sent_at')->nullable();
            $table->string('payment_status', 30)->default('UPCOMING');
            $table->date('paid_date')->nullable();
            $table->foreignUuid('expense_invoice_id')->nullable()->constrained('passive_invoices')->nullOnDelete();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['ip_national_filing_id', 'fee_type', 'annuity_year_or_cycle'], 'ipann_cycle_uq');
            $table->index(['tenant_id', 'payment_status', 'due_date'], 'ipann_status_due_idx');
        });
    }

    private function inventorAwards(): void
    {
        if (Schema::hasTable('ip_inventor_awards')) {
            return;
        }

        Schema::create('ip_inventor_awards', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('ip_family_id')->constrained('ip_families')->cascadeOnDelete();
            $table->foreignUuid('employee_id')->nullable()->constrained('hr_employees')->nullOnDelete();
            $table->string('external_inventor_name', 160)->nullable();
            $table->decimal('contribution_percentage', 5, 2)->default(0);
            $table->string('legal_regime', 20);
            $table->string('invention_category', 30);
            $table->json('award_calculation_basis')->nullable();
            $table->decimal('award_amount', 15, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->string('payment_status', 20)->default('CALCULATED');
            $table->date('paid_date')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'ip_family_id'], 'ipaw_family_idx');
            $table->index(['tenant_id', 'employee_id'], 'ipaw_employee_idx');
        });
    }

    private function agreements(): void
    {
        if (Schema::hasTable('ip_licensing_agreements')) {
            return;
        }

        Schema::create('ip_licensing_agreements', function (Blueprint $table): void {
            $this->base($table);
            $table->string('contract_code', 40);
            $table->string('title', 255);
            $table->string('direction', 20);
            $table->foreignUuid('counterparty_id')->constrained('contacts')->restrictOnDelete();
            $table->json('ip_family_ids')->nullable();
            $table->json('covered_product_skus')->nullable();
            $table->json('territory_codes')->nullable();
            $table->string('exclusivity', 20)->default('NON_EXCLUSIVE');
            $table->date('effective_date');
            $table->date('expiration_date')->nullable();
            $table->string('royalty_basis', 30);
            // PROGRESSIVE charges every slice at its own rate; WHOLE_VOLUME charges the whole volume at the rate of the bracket reached.
            $table->string('tier_mode', 20)->default('PROGRESSIVE');
            $table->json('royalty_rate_tiers')->nullable();
            $table->json('deductible_items_config')->nullable();
            $table->string('billing_frequency', 20)->default('QUARTERLY');
            $table->decimal('minimum_guarantee_amount', 15, 2)->default(0);
            $table->string('minimum_guarantee_period', 20)->nullable();
            $table->decimal('upfront_advance_amount', 15, 2)->default(0);
            $table->decimal('advance_recoupment_balance', 15, 2)->default(0);
            $table->string('withholding_tax_regime', 40)->default('NONE');
            $table->decimal('withholding_tax_rate', 5, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->string('status', 20)->default('DRAFT');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'contract_code'], 'iplic_code_uq');
            $table->index(['tenant_id', 'status', 'direction'], 'iplic_status_idx');
            $table->index(['tenant_id', 'counterparty_id'], 'iplic_counterparty_idx');
        });
    }

    private function statements(): void
    {
        if (Schema::hasTable('ip_royalty_statements')) {
            return;
        }

        Schema::create('ip_royalty_statements', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('agreement_id')->constrained('ip_licensing_agreements')->cascadeOnDelete();
            $table->string('statement_number', 40);
            $table->date('period_start');
            $table->date('period_end');
            $table->decimal('gross_sales_amount', 15, 2)->default(0);
            $table->decimal('deductions_amount', 15, 2)->default(0);
            $table->decimal('net_royalty_base_amount', 15, 2)->default(0);
            $table->decimal('units_sold', 15, 4)->default(0);
            $table->json('tier_breakdown')->nullable();
            $table->decimal('calculated_royalty_amount', 15, 2)->default(0);
            $table->decimal('advance_recouped_amount', 15, 2)->default(0);
            $table->decimal('net_royalty_after_recoupment', 15, 2)->default(0);
            $table->decimal('minimum_guarantee_target', 15, 2)->default(0);
            $table->decimal('minimum_guarantee_shortfall_amount', 15, 2)->default(0);
            $table->decimal('total_payable_or_receivable_gross', 15, 2)->default(0);
            $table->decimal('withholding_tax_rate', 5, 2)->default(0);
            $table->decimal('withholding_tax_amount', 15, 2)->default(0);
            $table->decimal('net_settlement_amount', 15, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            // Sales invoice (licensing out) or passive invoice / self-invoice (licensing in); the type tells which table the id belongs to.
            $table->uuid('generated_invoice_id')->nullable();
            $table->string('generated_invoice_type', 20)->nullable();
            // Aggregation of the ERP sales (by SKU, skipped invoices) and the figures reported by hand; the statement is recalculated from it on confirmation.
            $table->json('source_data')->nullable();
            $table->string('status', 20)->default('DRAFT');
            $table->dateTime('confirmed_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'statement_number'], 'iprst_number_uq');
            $table->index(['tenant_id', 'agreement_id', 'period_start'], 'iprst_period_idx');
            $table->index(['tenant_id', 'status'], 'iprst_status_idx');
        });
    }

    private function patentBoxLedgers(): void
    {
        if (Schema::hasTable('ip_patent_box_nexus_ledgers')) {
            return;
        }

        Schema::create('ip_patent_box_nexus_ledgers', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('ip_family_id')->constrained('ip_families')->cascadeOnDelete();
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('tax_regime', 50);
            $table->decimal('qualifying_rd_internal_costs', 15, 2)->default(0);
            $table->decimal('qualifying_rd_unrelated_outsourced_costs', 15, 2)->default(0);
            $table->decimal('non_qualifying_related_party_rd_costs', 15, 2)->default(0);
            $table->decimal('ip_acquisition_costs', 15, 2)->default(0);
            $table->decimal('oecd_nexus_ratio', 5, 4)->default(0);
            $table->decimal('eligible_ip_gross_income', 15, 2)->default(0);
            $table->decimal('eligible_ip_net_profit', 15, 2)->default(0);
            $table->decimal('ch_cantonal_relief_percentage', 5, 2)->nullable();
            $table->decimal('ch_tax_exempt_ip_income', 15, 2)->default(0);
            $table->decimal('ch_rd_super_deduction_extra_amount', 15, 2)->default(0);
            $table->decimal('it_super_deduction_110_amount', 15, 2)->default(0);
            $table->json('it_recapture_8yr_tracking')->nullable();
            $table->decimal('estimated_tax_saving_amount', 15, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->string('penalty_protection_dossier_status', 30)->default('NOT_STARTED');
            $table->string('digital_timestamp_hash', 64)->nullable();
            $table->dateTime('digital_timestamp_at')->nullable();
            $table->string('digital_timestamp_provider', 80)->nullable();
            // A local clock stamp is not a qualified time stamp (eIDAS): the flag tells the dossier which one it carries.
            $table->boolean('digital_timestamp_qualified')->default(false);
            $table->text('digital_timestamp_token')->nullable();
            $table->json('dossier_snapshot')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'ip_family_id', 'fiscal_year', 'tax_regime'], 'ippbx_year_uq');
            $table->index(['tenant_id', 'fiscal_year', 'tax_regime'], 'ippbx_regime_idx');
        });
    }
};
