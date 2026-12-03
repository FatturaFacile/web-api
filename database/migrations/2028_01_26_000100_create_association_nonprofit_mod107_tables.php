<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #353 (Mod 107) gap fill of the associations module: restricted funds (fondi vincolati / zweckgebundene Fonds) with their movements, the annual
 * membership fee campaigns with one item per member, the cumulative annual donor tax certificates (CH Spendenbescheinigung, IT ricevuta erogazione
 * liberale) and the donation columns that tie a gift to a fund, a payment channel and its tax treatment. Members, families, fee plans, donors, legal books and
 * volunteers already exist in the module. No engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->settings();
        $this->voting();
        $this->funds();
        $this->donations();
        $this->certificates();
        $this->campaigns();
    }

    public function down(): void
    {
        foreach (['assoc_fee_campaign_items', 'assoc_fee_campaigns', 'assoc_donor_tax_certificates', 'assoc_fund_movements', 'assoc_fund_projects'] as $table) {
            Schema::dropIfExists($table);
        }

        Schema::table('assoc_donations', function (Blueprint $table): void {
            $table->dropColumn(['fund_project_id', 'payment_channel', 'is_tax_deductible', 'non_deductible_reason', 'certificate_id', 'tax_receipt_issued_at']);
        });

        Schema::table('assoc_members', function (Blueprint $table): void {
            $table->dropColumn(['voting_rights', 'is_household_head']);
        });

        Schema::table('assoc_membership_types', function (Blueprint $table): void {
            $table->dropColumn('has_voting_rights');
        });

        Schema::table('assoc_settings', function (Blueprint $table): void {
            $table->dropColumn(['jurisdiction', 'tax_exempt_reference', 'ets_status', 'certificate_prefix', 'fee_campaign_queue_threshold']);
        });
    }

    private function auditColumns(Blueprint $table): void
    {
        $table->timestamps();
        $table->softDeletes();
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
    }

    private function settings(): void
    {
        Schema::table('assoc_settings', function (Blueprint $table): void {
            // CH or IT; null follows the country of the company.
            $table->string('jurisdiction', 2)->nullable();
            $table->text('tax_exempt_reference')->nullable();
            // Status of the body for the Italian third sector: ets, aps, odv.
            $table->string('ets_status', 10)->nullable();
            $table->string('certificate_prefix', 20)->default('CERT-');
            $table->unsignedSmallInteger('fee_campaign_queue_threshold')->default(50);
        });
    }

    private function voting(): void
    {
        Schema::table('assoc_membership_types', function (Blueprint $table): void {
            // The default of the voting right of the members of the type; the member can have it granted or taken away.
            $table->boolean('has_voting_rights')->default(true);
        });

        Schema::table('assoc_members', function (Blueprint $table): void {
            $table->boolean('voting_rights')->nullable();
            $table->boolean('is_household_head')->default(false);
        });
    }

    private function funds(): void
    {
        Schema::create('assoc_fund_projects', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('code', 50);
            $table->string('name');
            $table->text('description')->nullable();
            $table->string('fund_type', 30);
            $table->decimal('target_amount', 14, 2)->nullable();
            $table->date('starts_on')->nullable();
            $table->date('ends_on')->nullable();
            $table->boolean('is_active')->default(true);
            $this->auditColumns($table);

            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'is_active']);
        });

        // Releases and allocations of a fund besides the donations earmarked for it: an expense charged to the fund, a transfer between funds, an opening balance.
        Schema::create('assoc_fund_movements', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('fund_project_id')->constrained('assoc_fund_projects')->restrictOnDelete();
            $table->string('direction', 10);
            $table->decimal('amount', 14, 2);
            $table->date('moved_on');
            $table->string('description', 500);
            $table->uuid('journal_entry_id')->nullable();
            $table->string('source_type', 50)->nullable();
            $table->uuid('source_id')->nullable();
            $this->auditColumns($table);

            $table->index(['tenant_id', 'fund_project_id', 'moved_on']);
        });
    }

    private function donations(): void
    {
        Schema::table('assoc_donations', function (Blueprint $table): void {
            // Null means the unrestricted fund (fondo libero).
            $table->uuid('fund_project_id')->nullable();
            $table->string('payment_channel', 30)->nullable();
            $table->boolean('is_tax_deductible')->default(true);
            $table->string('non_deductible_reason', 100)->nullable();
            $table->uuid('certificate_id')->nullable();
            $table->timestamp('tax_receipt_issued_at')->nullable();

            $table->index(['tenant_id', 'fund_project_id']);
        });
    }

    private function certificates(): void
    {
        Schema::create('assoc_donor_tax_certificates', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('donor_id')->constrained('assoc_donors')->restrictOnDelete();
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('certificate_number', 50);
            $table->unsignedInteger('sequential_number');
            $table->string('jurisdiction', 2);
            $table->decimal('total_deductible_amount', 14, 2);
            $table->decimal('total_non_deductible_amount', 14, 2)->default(0);
            $table->unsignedInteger('donations_count');
            $table->date('issued_on');
            $table->text('holder');
            $table->timestamp('cancelled_at')->nullable();
            $table->string('cancellation_reason', 500)->nullable();
            $this->auditColumns($table);

            $table->unique(['tenant_id', 'certificate_number']);
            $table->index(['tenant_id', 'fiscal_year', 'donor_id']);
        });
    }

    private function campaigns(): void
    {
        Schema::create('assoc_fee_campaigns', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('campaign_name');
            $table->date('billing_date');
            $table->date('due_date');
            $table->string('jurisdiction', 2);
            $table->string('payment_channel', 30);
            $table->boolean('include_open_amount_donation_slip')->default(false);
            $table->json('membership_type_ids')->nullable();
            $table->string('status', 20)->default('draft');
            $table->unsignedInteger('members_count')->default(0);
            $table->unsignedInteger('processed_count')->default(0);
            $table->unsignedInteger('generated_invoices_count')->default(0);
            $table->decimal('total_billed_amount', 14, 2)->default(0);
            $table->decimal('total_collected_amount', 14, 2)->default(0);
            $table->timestamp('started_at')->nullable();
            $table->timestamp('finished_at')->nullable();
            $this->auditColumns($table);

            $table->index(['tenant_id', 'fiscal_year']);
        });

        Schema::create('assoc_fee_campaign_items', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('campaign_id')->constrained('assoc_fee_campaigns')->cascadeOnDelete();
            $table->foreignUuid('member_id')->constrained('assoc_members')->restrictOnDelete();
            $table->uuid('fee_assignment_id')->nullable();
            $table->uuid('invoice_id')->nullable();
            $table->decimal('base_amount', 12, 2);
            $table->decimal('discount_amount', 12, 2)->default(0);
            $table->decimal('final_amount', 12, 2);
            $table->string('payment_channel', 30);
            $table->string('payment_reference', 40)->nullable();
            $table->string('status', 20)->default('pending');
            $table->string('waive_reason', 100)->nullable();
            $table->string('failure_reason', 500)->nullable();
            $this->auditColumns($table);

            $table->unique(['campaign_id', 'member_id']);
            $table->index(['tenant_id', 'campaign_id', 'status']);
        });
    }
};
