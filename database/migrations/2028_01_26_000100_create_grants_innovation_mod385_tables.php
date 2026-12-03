<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #631 (Mod 385) — grants, R&D tax credits, Transizione 5.0 (IT) and Innosuisse projects (CH): the subsidised projects, the Transizione 5.0
 * dossiers (energy classes, ENEA photovoltaic bonus, GSE ex-ante / ex-post, auditor certification), the supplier invoice compliance checks (CUP and
 * statutory clause), the R&D / Innosuisse timesheets with the anti double funding guard, the OIC 16 deferred income schedules, the F24 credit quotas,
 * the Innolink milestones, the academic partner cash payments and the purchase order links. Tenant isolation is the application level TenantScope
 * (nullable tenant_id: null rows are global read-only reference data). Links to other modules (assets, purchase orders, inbound invoices, employees,
 * IoT devices) are plain uuid columns so the module installs on its own. JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->projects();
        $this->dossiers();
        $this->invoiceChecks();
        $this->timesheets();
        $this->deferredIncome();
        $this->f24Ceilings();
        $this->lookups();
        $this->milestones();
        $this->partnerPayments();
        $this->purchaseOrderLinks();
    }

    public function down(): void
    {
        foreach ([
            'grants_purchase_order_links', 'grants_partner_payments', 'grants_milestones', 'grants_lookup_values', 'grants_f24_credit_ceilings',
            'grants_deferred_income_schedules_oic16', 'grants_rd_innosuisse_timesheets', 'grants_invoice_compliance_checks',
            'grants_transition50_dossiers', 'grants_innovation_projects',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function projects(): void
    {
        if (Schema::hasTable('grants_innovation_projects')) {
            return;
        }

        Schema::create('grants_innovation_projects', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('company_id')->nullable()->index();
            $table->string('code', 40);
            $table->string('title', 255);
            $table->string('project_type', 30);
            $table->string('cup_code', 15)->nullable();
            $table->string('granting_authority', 30);
            $table->string('external_portal_ref', 80)->nullable();
            $table->text('statutory_clause_template')->nullable();
            $table->date('start_date')->nullable();
            $table->date('end_date')->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->decimal('total_approved_budget', 15, 2)->default(0);
            $table->decimal('approved_grant_amount', 15, 2)->default(0);
            $table->decimal('cash_contribution_budget', 15, 2)->default(0);
            $table->decimal('in_kind_contribution_budget', 15, 2)->default(0);
            $table->boolean('double_dipping_strict_lock')->default(true);
            $table->string('status', 20)->default('draft');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'grants_proj_code_unique');
            $table->index(['tenant_id', 'project_type', 'status'], 'grants_proj_type_idx');
        });
    }

    private function dossiers(): void
    {
        if (Schema::hasTable('grants_transition50_dossiers')) {
            return;
        }

        Schema::create('grants_transition50_dossiers', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('project_id')->constrained('grants_innovation_projects')->cascadeOnDelete();
            $table->uuid('fixed_asset_id')->nullable()->index();
            $table->uuid('iot_device_id')->nullable();
            $table->decimal('investment_amount', 15, 2)->default(0);
            $table->decimal('pv_investment_amount', 15, 2)->default(0);
            $table->decimal('energy_reduction_facility_pct', 6, 2)->nullable();
            $table->decimal('energy_reduction_process_pct', 6, 2)->nullable();
            $table->decimal('energy_savings_tep', 12, 3)->nullable();
            $table->string('energy_reduction_tier', 12)->default('none');
            $table->string('pv_module_enea_registry_tier', 12)->default('none');
            $table->decimal('pv_bonus_amount', 15, 2)->default(0);
            $table->decimal('calculated_tax_credit_rate', 7, 4)->default(0);
            $table->decimal('calculated_tax_credit_amount', 15, 2)->default(0);
            $table->string('gse_ex_ante_protocol', 80)->nullable();
            $table->date('gse_ex_ante_date')->nullable();
            $table->string('gse_ex_ante_status', 16)->default('not_submitted');
            $table->date('interconnection_date')->nullable();
            $table->boolean('interconnection_verified')->default(false);
            $table->string('gse_ex_post_protocol', 80)->nullable();
            $table->date('gse_ex_post_date')->nullable();
            $table->string('gse_ex_post_status', 16)->default('not_submitted');
            $table->string('auditor_certification_ref', 80)->nullable();
            $table->date('auditor_certification_date')->nullable();
            $table->boolean('auditor_certified')->default(false);
            $table->json('compliance_pillars_state')->nullable();
            $table->string('status', 16)->default('draft');
            $table->timestamp('closed_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'project_id'], 'grants_dos_project_idx');
        });
    }

    private function invoiceChecks(): void
    {
        if (Schema::hasTable('grants_invoice_compliance_checks')) {
            return;
        }

        Schema::create('grants_invoice_compliance_checks', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('project_id')->constrained('grants_innovation_projects')->cascadeOnDelete();
            $table->foreignUuid('dossier_id')->nullable()->constrained('grants_transition50_dossiers')->nullOnDelete();
            $table->uuid('purchase_order_id')->nullable()->index();
            $table->uuid('inbound_invoice_id')->nullable()->index();
            $table->string('invoice_number', 40)->nullable();
            $table->string('supplier_name', 160)->nullable();
            $table->string('expected_cup_code', 15)->nullable();
            $table->text('expected_statutory_clause')->nullable();
            $table->boolean('cup_found')->default(false);
            $table->boolean('clause_found')->default(false);
            $table->json('xml_matched_fields')->nullable();
            $table->text('xml_snippet')->nullable();
            $table->string('compliance_status', 20);
            $table->string('regularization_document_type', 30)->nullable();
            $table->text('regularization_notes')->nullable();
            $table->json('regularization_draft')->nullable();
            $table->timestamp('resolved_at')->nullable();
            $table->uuid('resolved_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'project_id', 'compliance_status'], 'grants_inv_status_idx');
        });
    }

    private function timesheets(): void
    {
        if (Schema::hasTable('grants_rd_innosuisse_timesheets')) {
            return;
        }

        Schema::create('grants_rd_innosuisse_timesheets', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('project_id')->constrained('grants_innovation_projects')->cascadeOnDelete();
            $table->uuid('employee_id');
            $table->unsignedSmallInteger('period_year');
            $table->unsignedTinyInteger('period_month');
            $table->string('contribution_type', 24);
            $table->string('role_category', 30)->nullable();
            $table->decimal('hours_logged', 8, 2);
            $table->decimal('total_employee_worked_hours_month', 8, 2);
            $table->decimal('actual_hourly_employer_cost', 10, 4)->default(0);
            $table->json('cost_breakdown')->nullable();
            $table->decimal('innosuisse_max_hourly_cap', 10, 2)->nullable();
            $table->decimal('applied_hourly_rate', 10, 4)->default(0);
            $table->decimal('total_eligible_cost', 15, 2)->default(0);
            $table->boolean('double_dipping_verified')->default(false);
            $table->timestamp('researcher_signed_at')->nullable();
            $table->string('researcher_signature_hash', 64)->nullable();
            $table->uuid('researcher_signed_by')->nullable();
            $table->timestamp('pm_signed_at')->nullable();
            $table->string('pm_signature_hash', 64)->nullable();
            $table->uuid('pm_signed_by')->nullable();
            $table->string('status', 12)->default('draft');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'employee_id', 'period_year', 'period_month'], 'grants_ts_employee_idx');
            $table->index(['tenant_id', 'project_id', 'period_year', 'period_month'], 'grants_ts_project_idx');
        });
    }

    private function deferredIncome(): void
    {
        if (Schema::hasTable('grants_deferred_income_schedules_oic16')) {
            return;
        }

        Schema::create('grants_deferred_income_schedules_oic16', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('dossier_id')->constrained('grants_transition50_dossiers')->cascadeOnDelete();
            $table->uuid('fixed_asset_id')->index();
            $table->unsignedSmallInteger('fiscal_year');
            $table->decimal('asset_depreciation_rate_pct', 8, 4)->default(0);
            $table->decimal('asset_depreciation_amount', 15, 2)->default(0);
            $table->decimal('grant_revenue_recognized_amount', 15, 2)->default(0);
            $table->decimal('remaining_deferred_income_balance', 15, 2)->default(0);
            $table->uuid('journal_entry_id')->nullable();
            $table->boolean('is_posted')->default(false);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['dossier_id', 'fiscal_year'], 'grants_oic16_year_unique');
        });
    }

    private function f24Ceilings(): void
    {
        if (Schema::hasTable('grants_f24_credit_ceilings')) {
            return;
        }

        Schema::create('grants_f24_credit_ceilings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('project_id')->constrained('grants_innovation_projects')->cascadeOnDelete();
            $table->foreignUuid('dossier_id')->nullable()->constrained('grants_transition50_dossiers')->cascadeOnDelete();
            $table->string('tax_code', 12);
            $table->unsignedSmallInteger('installment_year');
            $table->unsignedTinyInteger('installment_number');
            $table->unsignedTinyInteger('total_installments');
            $table->decimal('allocated_quota_amount', 15, 2);
            $table->decimal('utilized_amount', 15, 2)->default(0);
            $table->decimal('available_balance', 15, 2);
            $table->boolean('unlock_condition_met')->default(false);
            $table->string('status', 16)->default('locked');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['dossier_id', 'installment_number'], 'grants_f24_quota_unique');
            $table->index(['tenant_id', 'project_id', 'status'], 'grants_f24_status_idx');
        });
    }

    private function lookups(): void
    {
        if (Schema::hasTable('grants_lookup_values')) {
            return;
        }

        Schema::create('grants_lookup_values', function (Blueprint $table): void {
            $this->base($table);
            $table->string('kind', 30);
            $table->string('code', 40);
            $table->string('jurisdiction', 2)->nullable();
            $table->decimal('numeric_value', 15, 4)->nullable();
            $table->string('currency', 3)->nullable();
            $table->string('label_key', 120);
            $table->text('text_value')->nullable();
            $table->unsignedSmallInteger('sort_order')->default(0);
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'kind', 'code'], 'grants_lookup_unique');
        });
    }

    private function milestones(): void
    {
        if (Schema::hasTable('grants_milestones')) {
            return;
        }

        Schema::create('grants_milestones', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('project_id')->constrained('grants_innovation_projects')->cascadeOnDelete();
            $table->string('code', 30);
            $table->string('title', 160);
            $table->date('due_date')->nullable();
            $table->decimal('cash_budget', 15, 2)->default(0);
            $table->decimal('in_kind_budget', 15, 2)->default(0);
            $table->string('status', 16)->default('planned');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['project_id', 'code'], 'grants_ms_code_unique');
        });
    }

    private function partnerPayments(): void
    {
        if (Schema::hasTable('grants_partner_payments')) {
            return;
        }

        Schema::create('grants_partner_payments', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('project_id')->constrained('grants_innovation_projects')->cascadeOnDelete();
            $table->foreignUuid('milestone_id')->nullable()->constrained('grants_milestones')->nullOnDelete();
            $table->string('partner_code', 30);
            $table->string('invoice_ref', 60)->nullable();
            $table->decimal('amount', 15, 2);
            $table->date('paid_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'project_id'], 'grants_pay_project_idx');
        });
    }

    private function purchaseOrderLinks(): void
    {
        if (Schema::hasTable('grants_purchase_order_links')) {
            return;
        }

        Schema::create('grants_purchase_order_links', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('project_id')->constrained('grants_innovation_projects')->cascadeOnDelete();
            $table->uuid('purchase_order_id');
            $table->timestamp('annotated_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'purchase_order_id'], 'grants_po_link_unique');
        });
    }
};
