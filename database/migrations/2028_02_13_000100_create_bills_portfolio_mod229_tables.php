<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #475 (Mod 229) — bills of exchange and checks portfolio: the portfolio effects (cheques, pagherò, accepted drafts, payable bills) with their
 * strict lifecycle, the immutable lifecycle events, the bank presentation lists (discount, SBF, after collection, cheque deposit), the protest / unpaid /
 * recall dossiers, the schedule allocations, the scans of the instruments and the stamp duty rules. The bank accounts get the castelletto ceiling for
 * discount and SBF (`fido_castelletto_sbf_sconto`). Tenant isolation is the application level TenantScope (nullable tenant_id; null rows are global
 * read-only reference data). No engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->bankCeiling();
        $this->stampRules();
        $this->accountDefaults();
        $this->lists();
        $this->effects();
        $this->listItems();
        $this->allocations();
        $this->attachments();
        $this->dossiers();
        $this->events();
    }

    public function down(): void
    {
        foreach ([
            'effect_lifecycle_events', 'protest_dossiers', 'portfolio_effect_attachments', 'portfolio_effect_allocations', 'bill_discount_list_items',
            'portfolio_effects', 'bill_discount_lists', 'portfolio_account_defaults', 'portfolio_stamp_rules',
        ] as $table) {
            Schema::dropIfExists($table);
        }

        if (Schema::hasColumn('bank_accounts', 'fido_castelletto_sbf_sconto')) {
            Schema::table('bank_accounts', function (Blueprint $table): void {
                $table->dropColumn('fido_castelletto_sbf_sconto');
            });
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

    private function bankCeiling(): void
    {
        if (Schema::hasColumn('bank_accounts', 'fido_castelletto_sbf_sconto')) {
            return;
        }

        Schema::table('bank_accounts', function (Blueprint $table): void {
            $table->decimal('fido_castelletto_sbf_sconto', 16, 2)->default(0);
        });
    }

    private function stampRules(): void
    {
        if (Schema::hasTable('portfolio_stamp_rules')) {
            return;
        }

        Schema::create('portfolio_stamp_rules', function (Blueprint $table): void {
            $this->base($table);
            $table->string('country', 2);
            $table->string('effect_type', 30);
            $table->decimal('rate_per_mille', 7, 3)->default(0);
            // The duty is charged on each started block of this amount (IT: every 100 euro or fraction).
            $table->decimal('rounding_unit', 12, 2)->default(100);
            $table->decimal('min_amount', 12, 2)->default(0);
            $table->date('valid_from')->nullable();
            $table->date('valid_to')->nullable();
            $table->boolean('is_active')->default(true);
            $table->string('legal_reference', 160)->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'country', 'effect_type'], 'pfsr_lookup_idx');
        });
    }

    private function accountDefaults(): void
    {
        if (Schema::hasTable('portfolio_account_defaults')) {
            return;
        }

        Schema::create('portfolio_account_defaults', function (Blueprint $table): void {
            $this->base($table);
            $table->string('role', 40);
            $table->string('account_code', 20);
            $table->string('account_name', 120);
            $table->string('account_type', 16);
            $table->string('normal_balance', 8);
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'role'], 'pfad_role_uq');
        });
    }

    private function lists(): void
    {
        if (Schema::hasTable('bill_discount_lists')) {
            return;
        }

        Schema::create('bill_discount_lists', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('company_bank_account_id')->constrained('bank_accounts')->restrictOnDelete();
            $table->unsignedInteger('batch_number');
            $table->string('list_number', 24);
            $table->string('list_type', 30);
            $table->string('status', 16)->default('BOZZA');
            $table->date('presentation_date');
            $table->date('value_date')->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->unsignedInteger('effects_count')->default(0);
            $table->decimal('total_nominal_amount', 16, 2)->default(0);
            $table->decimal('advance_percentage', 6, 2)->default(100);
            $table->decimal('discount_rate_percentage', 7, 4)->default(0);
            $table->unsignedSmallInteger('value_days')->default(0);
            $table->decimal('average_bank_days', 8, 2)->default(0);
            $table->decimal('commission_percentage', 7, 4)->default(0);
            $table->decimal('commission_fixed_per_effect', 12, 2)->default(0);
            $table->decimal('discount_interest_amount', 14, 2)->default(0);
            $table->decimal('collection_commission_amount', 14, 2)->default(0);
            $table->decimal('bank_exposure_amount', 16, 2)->default(0);
            $table->decimal('net_proceeds_amount', 16, 2)->default(0);
            $table->date('credited_at')->nullable();
            $table->date('closed_at')->nullable();
            $table->uuid('presentation_journal_entry_id')->nullable();
            $table->uuid('settlement_journal_entry_id')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'batch_number'], 'bdl_batch_uq');
            $table->index(['tenant_id', 'list_type', 'status'], 'bdl_type_idx');
            $table->index(['tenant_id', 'company_bank_account_id'], 'bdl_bank_idx');
        });
    }

    private function effects(): void
    {
        if (Schema::hasTable('portfolio_effects')) {
            return;
        }

        Schema::create('portfolio_effects', function (Blueprint $table): void {
            $this->base($table);
            $table->string('protocol_number', 20);
            $table->string('effect_type', 30);
            $table->string('direction', 10);
            $table->string('status', 30)->default('IN_PORTAFOGLIO');
            $table->string('effect_number', 40);
            $table->date('issue_date');
            $table->date('due_date');
            $table->decimal('amount', 16, 2);
            $table->string('currency', 3)->default('EUR');
            $table->string('payment_place', 120)->nullable();
            $table->string('domicile_bank_name', 120)->nullable();
            $table->string('abi', 5)->nullable();
            $table->string('cab', 5)->nullable();
            $table->string('iban', 34)->nullable();
            $table->string('swiss_iid', 5)->nullable();
            $table->string('bic', 11)->nullable();
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->foreignUuid('supplier_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('drawer_name', 140)->nullable();
            $table->string('drawee_name', 140)->nullable();
            $table->string('payee_name', 140)->nullable();
            $table->decimal('stamp_rate_per_mille', 7, 3)->default(0);
            $table->decimal('stamp_duty_expected', 12, 2)->default(0);
            $table->decimal('stamp_duty_declared', 12, 2)->nullable();
            $table->string('stamp_duty_status', 16)->default('NON_DOVUTO');
            $table->unsignedSmallInteger('value_days')->default(0);
            $table->uuid('renewed_from_effect_id')->nullable();
            $table->decimal('renewal_interest_amount', 14, 2)->default(0);
            $table->foreignUuid('current_list_id')->nullable()->constrained('bill_discount_lists')->nullOnDelete();
            $table->foreignUuid('endorsed_to_supplier_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->date('endorsed_at')->nullable();
            $table->foreignUuid('bank_account_id')->nullable()->constrained('bank_accounts')->nullOnDelete();
            $table->date('settled_at')->nullable();
            $table->uuid('registration_journal_entry_id')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'protocol_number'], 'pfe_protocol_uq');
            $table->index(['tenant_id', 'status'], 'pfe_status_idx');
            $table->index(['tenant_id', 'due_date'], 'pfe_due_idx');
            $table->index(['tenant_id', 'customer_id'], 'pfe_customer_idx');
            $table->index(['tenant_id', 'effect_type', 'effect_number'], 'pfe_number_idx');
            $table->index('renewed_from_effect_id', 'pfe_renewed_idx');
        });
    }

    private function listItems(): void
    {
        if (Schema::hasTable('bill_discount_list_items')) {
            return;
        }

        Schema::create('bill_discount_list_items', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('bill_discount_list_id')->constrained('bill_discount_lists')->cascadeOnDelete();
            $table->foreignUuid('portfolio_effect_id')->constrained('portfolio_effects')->restrictOnDelete();
            $table->date('due_date');
            $table->decimal('nominal_amount', 16, 2);
            $table->decimal('exposure_amount', 16, 2)->default(0);
            $table->unsignedInteger('bank_days')->default(0);
            $table->decimal('interest_amount', 14, 2)->default(0);
            $table->decimal('commission_amount', 14, 2)->default(0);
            $table->decimal('net_amount', 16, 2)->default(0);
            $table->string('status', 12)->default('OPEN');
            $table->dateTime('released_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'bill_discount_list_id'], 'bdli_list_idx');
            $table->index(['tenant_id', 'portfolio_effect_id'], 'bdli_effect_idx');
        });
    }

    private function allocations(): void
    {
        if (Schema::hasTable('portfolio_effect_allocations')) {
            return;
        }

        Schema::create('portfolio_effect_allocations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('portfolio_effect_id')->constrained('portfolio_effects')->cascadeOnDelete();
            $table->string('kind', 24);
            $table->foreignUuid('invoice_installment_id')->nullable()->constrained('invoice_installments')->nullOnDelete();
            $table->foreignUuid('invoice_id')->nullable()->constrained('invoices')->nullOnDelete();
            $table->uuid('ap_open_item_id')->nullable();
            $table->uuid('supplier_payment_id')->nullable();
            $table->decimal('amount', 16, 2);
            $table->dateTime('reversed_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'portfolio_effect_id'], 'pfea_effect_idx');
            $table->index(['tenant_id', 'invoice_installment_id'], 'pfea_installment_idx');
            $table->index(['tenant_id', 'ap_open_item_id'], 'pfea_ap_idx');
        });
    }

    private function attachments(): void
    {
        if (Schema::hasTable('portfolio_effect_attachments')) {
            return;
        }

        Schema::create('portfolio_effect_attachments', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('portfolio_effect_id')->constrained('portfolio_effects')->cascadeOnDelete();
            $table->string('side', 8);
            $table->string('storage_path', 255);
            $table->string('original_name', 190);
            $table->string('mime_type', 80);
            $table->unsignedInteger('size_bytes');
            $table->string('sha256', 64);
            $this->audit($table);

            $table->index(['tenant_id', 'portfolio_effect_id', 'side'], 'pfeat_effect_idx');
        });
    }

    private function dossiers(): void
    {
        if (Schema::hasTable('protest_dossiers')) {
            return;
        }

        Schema::create('protest_dossiers', function (Blueprint $table): void {
            $this->base($table);
            $table->string('case_number', 20);
            $table->foreignUuid('portfolio_effect_id')->constrained('portfolio_effects')->restrictOnDelete();
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('kind', 12);
            $table->string('reason_code', 30)->nullable();
            $table->text('reason')->nullable();
            $table->date('event_date');
            $table->string('notary_name', 140)->nullable();
            $table->decimal('nominal_amount', 16, 2);
            $table->decimal('bank_fees_amount', 14, 2)->default(0);
            $table->decimal('protest_fees_amount', 14, 2)->default(0);
            $table->decimal('default_interest_amount', 14, 2)->default(0);
            $table->decimal('total_recharged_amount', 16, 2)->default(0);
            $table->boolean('fees_vat_exempt')->default(true);
            $table->boolean('credit_block_applied')->default(false);
            $table->string('recovery_status', 20)->default('APERTO');
            $table->uuid('journal_entry_id')->nullable();
            $table->json('reopened_installment_ids')->nullable();
            $table->uuid('penalty_debit_note_id')->nullable();
            $table->string('previous_status', 30)->nullable();
            $table->date('closed_at')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'case_number'], 'prd_case_uq');
            $table->index(['tenant_id', 'recovery_status'], 'prd_recovery_idx');
            $table->index(['tenant_id', 'portfolio_effect_id'], 'prd_effect_idx');
        });
    }

    private function events(): void
    {
        if (Schema::hasTable('effect_lifecycle_events')) {
            return;
        }

        Schema::create('effect_lifecycle_events', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('portfolio_effect_id')->constrained('portfolio_effects')->cascadeOnDelete();
            $table->string('event_type', 30);
            $table->string('from_status', 30)->nullable();
            $table->string('to_status', 30);
            $table->decimal('amount', 16, 2)->nullable();
            $table->json('financials')->nullable();
            $table->uuid('prima_nota_id')->nullable();
            $table->uuid('bill_discount_list_id')->nullable();
            $table->uuid('protest_dossier_id')->nullable();
            $table->uuid('user_id')->nullable();
            $table->dateTime('occurred_at');
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'portfolio_effect_id', 'occurred_at'], 'efle_effect_idx');
        });
    }
};
