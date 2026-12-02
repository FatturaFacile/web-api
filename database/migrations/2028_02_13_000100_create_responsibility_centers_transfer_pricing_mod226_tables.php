<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #472 (Mod 226) — responsibility center accounting (profit / investment centers, ROCE, ROI), OECD transfer pricing, CH-IT intercompany management
 * fee allocation (cost plus engine with certified drivers) and the country file / benefit test dossier. Tenant isolation is the application level
 * TenantScope (nullable tenant_id on every row; null rows are global read-only reference data, used by the benchmark corridors). JSON columns instead of
 * JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->centers();
        $this->transfers();
        $this->agreements();
        $this->corridors();
        $this->runs();
        $this->runLines();
        $this->runInvoices();
        $this->dossiers();
    }

    public function down(): void
    {
        foreach ([
            'tp_country_file_dossiers', 'tp_run_invoices', 'tp_allocation_run_lines', 'tp_allocation_runs', 'tp_benchmark_corridors',
            'tp_intercompany_agreements', 'rc_internal_transfers', 'rc_responsibility_centers',
        ] as $table) {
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

    private function centers(): void
    {
        if (Schema::hasTable('rc_responsibility_centers')) {
            return;
        }

        Schema::create('rc_responsibility_centers', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('parent_id')->nullable();
            $table->foreignUuid('company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->foreignUuid('analytical_cost_center_id')->nullable()->constrained('analytical_cost_centers')->nullOnDelete();
            $table->string('code', 40);
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->string('center_type', 20);
            $table->uuid('manager_user_id')->nullable();
            $table->string('manager_name', 160)->nullable();
            $table->string('currency', 3)->default('CHF');
            $table->decimal('invested_capital', 16, 2)->default(0);
            $table->string('internal_transfer_pricing_rule', 20)->default('STANDARD_COST');
            $table->decimal('internal_markup_pct', 7, 4)->default(0);
            $table->boolean('is_active')->default(true);
            $table->date('valid_from')->nullable();
            $table->date('valid_to')->nullable();
            $this->audit($table);

            $table->foreign('parent_id')->references('id')->on('rc_responsibility_centers')->nullOnDelete();
            $table->unique(['tenant_id', 'code'], 'rc_centers_code_uq');
            $table->index(['tenant_id', 'center_type'], 'rc_centers_type_idx');
            $table->index(['tenant_id', 'parent_id'], 'rc_centers_parent_idx');
        });
    }

    private function transfers(): void
    {
        if (Schema::hasTable('rc_internal_transfers')) {
            return;
        }

        Schema::create('rc_internal_transfers', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('from_center_id')->constrained('rc_responsibility_centers')->restrictOnDelete();
            $table->foreignUuid('to_center_id')->constrained('rc_responsibility_centers')->restrictOnDelete();
            $table->date('transfer_date');
            $table->string('description', 255);
            $table->decimal('quantity', 14, 4)->default(1);
            $table->decimal('unit_cost', 16, 4)->default(0);
            $table->string('pricing_rule', 20);
            $table->decimal('markup_pct', 7, 4)->default(0);
            // Cost of the transfer at standard cost, and what the receiving center is charged (equal under STANDARD_COST).
            $table->decimal('standard_cost_amount', 16, 2)->default(0);
            $table->decimal('amount', 16, 2)->default(0);
            $table->string('currency', 3)->default('CHF');
            $table->string('reference', 120)->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'transfer_date'], 'rc_transfers_date_idx');
            $table->index(['from_center_id'], 'rc_transfers_from_idx');
            $table->index(['to_center_id'], 'rc_transfers_to_idx');
        });
    }

    private function agreements(): void
    {
        if (Schema::hasTable('tp_intercompany_agreements')) {
            return;
        }

        Schema::create('tp_intercompany_agreements', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('group_id')->nullable()->constrained('gl_consolidation_groups')->nullOnDelete();
            $table->foreignUuid('provider_company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->foreignUuid('provider_tenant_id')->constrained('tenants')->restrictOnDelete();
            $table->foreignUuid('recipient_company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->foreignUuid('recipient_tenant_id')->constrained('tenants')->restrictOnDelete();
            // The customer contact that stands for the recipient in the books of the provider (the intercompany party link resolves the mirror).
            $table->foreignUuid('recipient_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('contract_code', 40);
            $table->string('title', 200);
            $table->string('service_category', 24);
            $table->string('tp_method', 20)->default('COST_PLUS');
            $table->decimal('markup_percentage', 7, 4)->default(5);
            $table->string('allocation_driver', 20)->default('HEADCOUNT');
            $table->json('driver_certified_values')->nullable();
            $table->text('benefit_test_description')->nullable();
            $table->boolean('benefit_test_verified')->default(false);
            $table->json('benefit_test_checklist')->nullable();
            // Analytical cost centers (shared service centers of the provider) whose cost the agreement recharges, and the classification rules.
            $table->json('shared_cost_center_ids')->nullable();
            $table->json('classification_rules')->nullable();
            $table->string('currency', 3)->default('CHF');
            $table->decimal('vat_rate', 5, 2)->default(0);
            $table->string('jurisdiction_axis', 12)->default('CH_IT');
            $table->date('effective_from');
            $table->date('effective_to')->nullable();
            $table->string('status', 12)->default('DRAFT');
            $table->string('contract_attachment_path', 500)->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'contract_code'], 'tp_agreements_code_uq');
            $table->index(['tenant_id', 'status'], 'tp_agreements_status_idx');
            $table->index(['tenant_id', 'recipient_tenant_id'], 'tp_agreements_recipient_idx');
        });
    }

    private function corridors(): void
    {
        if (Schema::hasTable('tp_benchmark_corridors')) {
            return;
        }

        Schema::create('tp_benchmark_corridors', function (Blueprint $table): void {
            $this->base($table);
            $table->string('service_category', 24);
            $table->string('tp_method', 20);
            $table->string('profit_level_indicator', 16);
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('jurisdiction_axis', 12)->default('CH_IT');
            $table->string('study_reference', 255);
            $table->unsignedSmallInteger('sample_size')->default(0);
            $table->decimal('min_value', 10, 4);
            $table->decimal('q1_value', 10, 4);
            $table->decimal('median_value', 10, 4);
            $table->decimal('q3_value', 10, 4);
            $table->decimal('max_value', 10, 4);
            $table->text('notes')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->index(['tenant_id', 'fiscal_year', 'service_category'], 'tp_corridors_lookup_idx');
        });
    }

    private function runs(): void
    {
        if (Schema::hasTable('tp_allocation_runs')) {
            return;
        }

        Schema::create('tp_allocation_runs', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('group_id')->nullable()->constrained('gl_consolidation_groups')->nullOnDelete();
            $table->foreignUuid('provider_company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->foreignUuid('provider_tenant_id')->constrained('tenants')->restrictOnDelete();
            $table->string('run_code', 40);
            $table->date('period_start');
            $table->date('period_end');
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('period_kind', 12)->default('MONTHLY');
            $table->string('run_type', 24)->default('REGULAR');
            $table->string('status', 12)->default('DRAFT');
            $table->json('agreement_ids');
            $table->decimal('total_raw_costs', 16, 2)->default(0);
            $table->decimal('excluded_shareholder_costs', 16, 2)->default(0);
            $table->decimal('passthrough_costs', 16, 2)->default(0);
            $table->decimal('eligible_cost_base', 16, 2)->default(0);
            $table->decimal('applied_markup_amount', 16, 2)->default(0);
            $table->decimal('total_recharge_amount', 16, 2)->default(0);
            $table->string('currency', 3)->default('CHF');
            $table->decimal('exchange_rate', 14, 6)->default(1);
            $table->text('notes')->nullable();
            $table->text('reversal_reason')->nullable();
            $table->uuid('approved_by')->nullable();
            $table->dateTime('approved_at')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'run_code'], 'tp_runs_code_uq');
            $table->index(['tenant_id', 'status'], 'tp_runs_status_idx');
            $table->index(['tenant_id', 'fiscal_year'], 'tp_runs_year_idx');
        });
    }

    private function runLines(): void
    {
        if (Schema::hasTable('tp_allocation_run_lines')) {
            return;
        }

        Schema::create('tp_allocation_run_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('run_id')->constrained('tp_allocation_runs')->cascadeOnDelete();
            $table->foreignUuid('agreement_id')->constrained('tp_intercompany_agreements')->restrictOnDelete();
            $table->foreignUuid('recipient_tenant_id')->constrained('tenants')->restrictOnDelete();
            $table->foreignUuid('recipient_company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->string('cost_classification', 28);
            // The classification the rules gave before a manual override, and the audit note of the override.
            $table->string('original_classification', 28)->nullable();
            $table->text('override_note')->nullable();
            $table->decimal('raw_amount', 16, 2)->default(0);
            $table->decimal('driver_share_pct', 9, 6)->default(0);
            $table->decimal('allocated_base_amount', 16, 2)->default(0);
            $table->decimal('markup_pct', 7, 4)->default(0);
            $table->decimal('markup_amount', 16, 2)->default(0);
            $table->decimal('total_line_amount', 16, 2)->default(0);
            $table->string('source_reference_type', 40)->nullable();
            $table->string('source_reference_id', 64)->nullable();
            $table->string('source_description', 255)->nullable();
            $table->string('account_code', 40)->nullable();
            $table->uuid('cost_center_id')->nullable();
            $table->date('posting_date')->nullable();
            $table->json('benefit_test_evidence')->nullable();
            $this->audit($table);

            $table->index(['run_id', 'agreement_id'], 'tp_lines_run_idx');
            $table->index(['tenant_id', 'source_reference_type', 'source_reference_id'], 'tp_lines_source_idx');
        });
    }

    private function runInvoices(): void
    {
        if (Schema::hasTable('tp_run_invoices')) {
            return;
        }

        Schema::create('tp_run_invoices', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('run_id')->constrained('tp_allocation_runs')->cascadeOnDelete();
            $table->foreignUuid('agreement_id')->constrained('tp_intercompany_agreements')->restrictOnDelete();
            $table->foreignUuid('recipient_tenant_id')->constrained('tenants')->restrictOnDelete();
            // Active invoice of the provider, passive invoice of the recipient and the intercompany transaction link that pairs them.
            $table->uuid('active_invoice_id')->nullable();
            $table->string('active_invoice_number', 60)->nullable();
            $table->uuid('passive_invoice_id')->nullable();
            $table->uuid('transaction_link_id')->nullable();
            $table->uuid('credit_note_id')->nullable();
            $table->string('status', 12)->default('PENDING');
            $table->decimal('net_amount', 16, 2)->default(0);
            $table->string('currency', 3)->default('CHF');
            $table->text('error_message')->nullable();
            $this->audit($table);

            $table->index(['run_id', 'agreement_id'], 'tp_run_invoices_run_idx');
        });
    }

    private function dossiers(): void
    {
        if (Schema::hasTable('tp_country_file_dossiers')) {
            return;
        }

        Schema::create('tp_country_file_dossiers', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('run_id')->nullable()->constrained('tp_allocation_runs')->cascadeOnDelete();
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('scope', 12)->default('RUN');
            $table->string('status', 12)->default('GENERATED');
            $table->json('it_country_file');
            $table->json('ch_estv_dossier');
            $table->json('cost_base_reconciliation');
            $table->json('benefit_test_evidence')->nullable();
            $table->string('checksum', 64);
            $table->dateTime('generated_at');
            $table->uuid('verified_by')->nullable();
            $table->dateTime('verified_at')->nullable();
            $table->text('verification_note')->nullable();
            $table->dateTime('locked_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'fiscal_year'], 'tp_dossiers_year_idx');
            $table->index(['run_id'], 'tp_dossiers_run_idx');
        });
    }
};
