<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #471 (Mod 225) — corporate insurance and claims: the policy register (with cover terms, fiscal terms IT / CH and the year-end adjustment
 * parameters), the insured assets (fixed assets, fleet vehicles, sites), the premium competence plan (risconti attivi), the year-end premium adjustments and
 * the claim dossiers with their cost ledger. Tenant isolation is the application level TenantScope (nullable tenant_id on every row). JSON columns instead of
 * JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->policies();
        $this->coveredAssets();
        $this->deferrals();
        $this->adjustments();
        $this->claims();
        $this->claimCosts();
    }

    public function down(): void
    {
        foreach (['corporate_claim_costs', 'corporate_claims', 'premium_adjustments', 'policy_deferral_schedules', 'policy_covered_assets', 'corporate_policies'] as $table) {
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
        $table->timestamps();
        $table->softDeletes();
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
    }

    private function policies(): void
    {
        if (Schema::hasTable('corporate_policies')) {
            return;
        }

        Schema::create('corporate_policies', function (Blueprint $table): void {
            $this->base($table);
            $table->string('policy_number', 80);
            $table->string('internal_protocol', 40);
            $table->string('category', 30);
            $table->string('status', 20)->default('DRAFT');
            // Insurer and broker: the insurer is a business partner (supplier contact) when it exists there.
            $table->foreignUuid('insurer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('insurer_name', 160);
            $table->foreignUuid('broker_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('broker_name', 160)->nullable();
            $table->string('broker_email', 160)->nullable();
            $table->string('broker_phone', 40)->nullable();
            $table->date('effective_date');
            // First day NOT covered (the policy runs over [effective_date, expiration_date)).
            $table->date('expiration_date');
            $table->boolean('tacit_renewal')->default(false);
            $table->unsignedSmallInteger('cancellation_notice_days')->default(60);
            $table->json('alert_thresholds')->nullable();
            // Financial terms.
            $table->decimal('provisional_premium', 14, 2)->default(0);
            $table->string('payment_frequency', 20)->default('ANNUAL');
            $table->string('currency', 3)->default('CHF');
            $table->string('fiscal_jurisdiction', 2)->default('CH');
            $table->decimal('tax_rate', 7, 3)->default(0);
            $table->decimal('tax_amount', 14, 2)->default(0);
            $table->decimal('gross_premium', 14, 2)->default(0);
            $table->string('vat_exemption_code', 40)->nullable();
            // Cover terms: ceiling (massimale), sub-limits, fixed deductible (franchigia) and uncovered share (scoperto) with minimum and maximum.
            $table->decimal('ceiling_amount', 16, 2)->nullable();
            $table->json('sub_limits')->nullable();
            $table->decimal('deductible_fixed', 14, 2)->default(0);
            $table->decimal('uncovered_percentage', 5, 2)->default(0);
            $table->decimal('uncovered_min', 14, 2)->default(0);
            $table->decimal('uncovered_max', 14, 2)->nullable();
            // Year-end adjustment parameters.
            $table->boolean('is_adjustable')->default(false);
            $table->string('adjustment_basis', 30)->nullable();
            $table->decimal('adjustment_rate_per_mille', 10, 4)->nullable();
            $table->json('adjustment_rate_overrides')->nullable();
            $table->decimal('minimum_guaranteed_premium', 14, 2)->nullable();
            // Competence plan and premium booking.
            $table->uuid('inception_journal_entry_id')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'company_id']);
            $table->index(['tenant_id', 'status', 'expiration_date']);
            $table->index(['tenant_id', 'category']);
            $table->index(['tenant_id', 'policy_number']);
        });
    }

    private function coveredAssets(): void
    {
        if (Schema::hasTable('policy_covered_assets')) {
            return;
        }

        Schema::create('policy_covered_assets', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('policy_id')->constrained('corporate_policies')->cascadeOnDelete();
            // fixed_asset (eam_fixed_assets), vehicle (fleet_vehicles) or site (warehouses): typed link, no foreign key across the modules.
            $table->string('asset_type', 20);
            $table->uuid('asset_id');
            $table->string('asset_label', 200);
            $table->decimal('declared_value', 16, 2)->default(0);
            $table->decimal('sub_limit', 16, 2)->nullable();
            $table->date('coverage_start');
            $table->date('coverage_end')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'company_id']);
            $table->index(['tenant_id', 'policy_id']);
            $table->index(['tenant_id', 'asset_type', 'asset_id']);
        });
    }

    private function deferrals(): void
    {
        if (Schema::hasTable('policy_deferral_schedules')) {
            return;
        }

        Schema::create('policy_deferral_schedules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('policy_id')->constrained('corporate_policies')->cascadeOnDelete();
            $table->date('period_start');
            $table->date('period_end');
            $table->unsignedSmallInteger('fiscal_year');
            $table->unsignedSmallInteger('days');
            $table->unsignedSmallInteger('total_days');
            $table->decimal('amount', 14, 2);
            $table->string('status', 10)->default('pending');
            $table->uuid('journal_entry_id')->nullable();
            $table->timestamp('posted_at')->nullable();
            $table->uuid('posted_by')->nullable();
            $this->audit($table);

            $table->unique(['policy_id', 'period_start']);
            $table->index(['tenant_id', 'company_id']);
            $table->index(['tenant_id', 'status', 'period_end']);
            $table->index(['tenant_id', 'fiscal_year']);
        });
    }

    private function adjustments(): void
    {
        if (Schema::hasTable('premium_adjustments')) {
            return;
        }

        Schema::create('premium_adjustments', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('policy_id')->constrained('corporate_policies')->cascadeOnDelete();
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('status', 20)->default('DRAFT');
            // The auditable extraction (revenue by zone, payroll by risk class, average stock, asset values) and the overrides the user typed, with their notes.
            $table->json('extracted_data')->nullable();
            $table->json('manual_overrides')->nullable();
            $table->text('override_notes')->nullable();
            $table->json('components')->nullable();
            $table->decimal('declared_base', 18, 2)->default(0);
            $table->decimal('computed_premium', 14, 2)->default(0);
            $table->boolean('minimum_applied')->default(false);
            $table->decimal('final_premium', 14, 2)->default(0);
            $table->decimal('provisional_premium_paid', 14, 2)->default(0);
            $table->decimal('adjustment_delta', 14, 2)->default(0);
            $table->decimal('tax_rate', 7, 3)->default(0);
            $table->decimal('tax_amount', 14, 2)->default(0);
            $table->decimal('gross_delta', 14, 2)->default(0);
            $table->string('direction', 10)->default('payable');
            $table->string('currency', 3)->default('CHF');
            $table->timestamp('extracted_at')->nullable();
            $table->timestamp('certified_at')->nullable();
            $table->uuid('certified_by')->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->timestamp('settled_at')->nullable();
            $table->string('settlement_reference', 80)->nullable();
            $table->uuid('accrual_journal_entry_id')->nullable();
            $table->date('accrual_posting_date')->nullable();
            $table->timestamp('accrual_posted_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'company_id']);
            $table->index(['tenant_id', 'policy_id', 'fiscal_year']);
            $table->index(['tenant_id', 'status']);
        });
    }

    private function claims(): void
    {
        if (Schema::hasTable('corporate_claims')) {
            return;
        }

        Schema::create('corporate_claims', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('policy_id')->constrained('corporate_policies')->restrictOnDelete();
            $table->string('claim_number', 80)->nullable();
            $table->string('dossier_code', 40);
            $table->string('direction', 30);
            $table->string('status', 20)->default('OPEN');
            $table->string('asset_type', 20)->nullable();
            $table->uuid('asset_id')->nullable();
            $table->string('asset_label', 200)->nullable();
            $table->date('event_date');
            $table->date('notified_at')->nullable();
            $table->text('description');
            $table->string('location', 200)->nullable();
            // Police / authority report (verbale): authority, number, date.
            $table->json('authority_report')->nullable();
            // Metadata of the uploaded photos, appraisals, invoices and reports.
            $table->json('attachments')->nullable();
            $table->string('currency', 3)->default('CHF');
            $table->decimal('initial_damage_estimate', 14, 2)->default(0);
            $table->uuid('cost_center_id')->nullable();
            $table->string('repair_order_reference', 80)->nullable();
            $table->decimal('appraisal_recognized_amount', 14, 2)->nullable();
            $table->date('appraisal_date')->nullable();
            $table->string('loss_adjuster_name', 160)->nullable();
            $table->decimal('deductible_applied', 14, 2)->default(0);
            $table->decimal('uncovered_applied', 14, 2)->default(0);
            $table->decimal('net_indemnity_expected', 14, 2)->default(0);
            $table->decimal('indemnity_collected', 14, 2)->default(0);
            $table->uuid('receivable_journal_entry_id')->nullable();
            $table->date('approved_at')->nullable();
            $table->date('closed_at')->nullable();
            $table->string('rejection_reason', 255)->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'company_id']);
            $table->index(['tenant_id', 'policy_id']);
            $table->index(['tenant_id', 'status', 'direction']);
            $table->index(['tenant_id', 'dossier_code']);
        });
    }

    private function claimCosts(): void
    {
        if (Schema::hasTable('corporate_claim_costs')) {
            return;
        }

        Schema::create('corporate_claim_costs', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('claim_id')->constrained('corporate_claims')->cascadeOnDelete();
            $table->string('cost_type', 30);
            $table->string('description', 255);
            $table->date('cost_date');
            $table->decimal('amount', 14, 2);
            $table->foreignUuid('supplier_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->uuid('cost_center_id')->nullable();
            $table->string('document_reference', 80)->nullable();
            $table->uuid('journal_entry_id')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'company_id']);
            $table->index(['tenant_id', 'claim_id', 'cost_type']);
        });
    }
};
