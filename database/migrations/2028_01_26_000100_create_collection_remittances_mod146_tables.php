<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #392 (Mod 146) — collection remittances: Ri.Ba. CBI, SEPA SDD (Core / B2B), LSV+ / PostFinance BDD, invoice advance (SBF) and factoring.
 * Direct debit mandates, bank credit lines (castelletto), remittance batches and items, unpaid returns / R-transactions with the reopened receivable
 * and the penalty debit note, the customer collection rating and the ISO 20022 / CBI return reason code catalogue. Tenant isolation is the
 * application level TenantScope (nullable tenant_id; null rows are global read-only reference data). No engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->mandates();
        $this->creditLines();
        $this->batches();
        $this->items();
        $this->reasonCodes();
        $this->reopened();
        $this->penaltyNotes();
        $this->unpaids();
        $this->ratings();
    }

    public function down(): void
    {
        foreach ([
            'customer_collection_ratings', 'collection_unpaid_returns', 'collection_penalty_debit_notes', 'collection_reopened_installments',
            'collection_return_reason_codes', 'collection_remittance_items', 'collection_remittance_batches', 'bank_credit_lines', 'direct_debit_mandates',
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

    private function mandates(): void
    {
        if (Schema::hasTable('direct_debit_mandates')) {
            return;
        }

        Schema::create('direct_debit_mandates', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->constrained('contacts')->restrictOnDelete();
            $table->foreignUuid('company_bank_account_id')->nullable()->constrained('bank_accounts')->nullOnDelete();
            $table->string('scheme_type', 30);
            $table->string('unique_mandate_reference', 35);
            $table->string('creditor_identifier', 35);
            $table->string('debtor_iban', 34);
            $table->string('debtor_bic', 11)->nullable();
            $table->string('debtor_name', 140);
            $table->text('debtor_address')->nullable();
            $table->string('sequence_type', 4)->default('FRST');
            $table->string('status', 20)->default('DRAFT');
            $table->date('signed_at')->nullable();
            $table->string('signed_mandate_document_path', 255)->nullable();
            $table->string('signed_mandate_document_sha256', 64)->nullable();
            $table->dateTime('revoked_at')->nullable();
            $table->string('revocation_reason', 255)->nullable();
            $table->date('last_collection_date')->nullable();
            $table->string('esr_qrr_reference_prefix', 20)->nullable();
            // SDD B2B: the debtor bank must hold the mandate registration before any collection.
            $table->boolean('bank_mandate_registered')->default(false);
            $table->boolean('debtor_is_business')->default(false);
            // Swiss customers migrating from LSV+ / BDD to eBill direct debit (CH-DD).
            $table->boolean('ebill_direct_debit_active')->default(false);
            $table->string('ebill_transition_status', 20)->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'unique_mandate_reference'], 'ddm_umr_uq');
            $table->index(['tenant_id', 'customer_id', 'status'], 'ddm_customer_idx');
            $table->index(['tenant_id', 'scheme_type', 'status'], 'ddm_scheme_idx');
        });
    }

    private function creditLines(): void
    {
        if (Schema::hasTable('bank_credit_lines')) {
            return;
        }

        Schema::create('bank_credit_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('company_bank_account_id')->constrained('bank_accounts')->cascadeOnDelete();
            $table->string('facility_type', 30);
            $table->decimal('granted_limit_amount', 16, 2);
            $table->decimal('utilized_amount', 16, 2)->default(0);
            $table->decimal('available_amount', 16, 2)->default(0);
            $table->decimal('interest_rate_percentage', 7, 4)->default(0);
            $table->decimal('commission_fee_amount', 14, 2)->default(0);
            $table->decimal('advance_percentage', 6, 2)->default(80);
            $table->string('currency', 3)->default('EUR');
            $table->date('valid_from')->nullable();
            $table->date('valid_to')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->index(['tenant_id', 'company_bank_account_id', 'facility_type'], 'bcl_bank_idx');
        });
    }

    private function batches(): void
    {
        if (Schema::hasTable('collection_remittance_batches')) {
            return;
        }

        Schema::create('collection_remittance_batches', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('company_bank_account_id')->constrained('bank_accounts')->restrictOnDelete();
            $table->foreignUuid('bank_credit_line_id')->nullable()->constrained('bank_credit_lines')->nullOnDelete();
            $table->unsignedInteger('batch_number');
            $table->date('remittance_date');
            $table->date('execution_date');
            $table->string('batch_type', 30);
            $table->string('accounting_mode', 30);
            $table->string('status', 24)->default('DRAFT');
            $table->string('currency', 3)->default('EUR');
            $table->decimal('total_amount', 16, 2)->default(0);
            $table->decimal('advance_percentage', 6, 2)->default(0);
            $table->decimal('advance_amount', 16, 2)->default(0);
            $table->decimal('credit_line_limit_used', 16, 2)->default(0);
            $table->decimal('accrued_interest_estimate', 14, 2)->default(0);
            $table->decimal('commission_amount', 14, 2)->default(0);
            $table->unsignedSmallInteger('grace_days')->default(5);
            // Creditor side data frozen at the creation, so that the file can be generated again identically.
            $table->string('creditor_identifier', 35)->nullable();
            $table->string('sia_code', 5)->nullable();
            $table->string('factor_name', 140)->nullable();
            $table->string('factor_iban', 34)->nullable();
            $table->string('pain008_version', 8)->nullable();
            $table->string('generated_file_path', 255)->nullable();
            $table->string('generated_file_name', 160)->nullable();
            $table->string('generated_file_sha256', 64)->nullable();
            $table->string('assifact_xml_file_path', 255)->nullable();
            $table->string('fatturapa_cession_xml_path', 255)->nullable();
            $table->string('cession_bordereau_path', 255)->nullable();
            $table->uuid('presentation_journal_entry_id')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'batch_number'], 'crb_number_uq');
            $table->index(['tenant_id', 'status'], 'crb_status_idx');
            $table->index(['tenant_id', 'company_bank_account_id', 'batch_type'], 'crb_bank_idx');
        });
    }

    private function items(): void
    {
        if (Schema::hasTable('collection_remittance_items')) {
            return;
        }

        Schema::create('collection_remittance_items', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('batch_id')->constrained('collection_remittance_batches')->cascadeOnDelete();
            $table->foreignUuid('installment_id')->constrained('invoice_installments')->restrictOnDelete();
            $table->foreignUuid('customer_id')->constrained('contacts')->restrictOnDelete();
            $table->foreignUuid('mandate_id')->nullable()->constrained('direct_debit_mandates')->nullOnDelete();
            $table->decimal('amount', 14, 2);
            $table->decimal('advance_amount', 14, 2)->default(0);
            // Share of the factor commission and interest deducted at the cession (pro soluto), so that the maturity closes the factor receivable exactly.
            $table->decimal('fee_amount', 14, 2)->default(0);
            // SEPA Core: end of the 8-week unconditional refund right of the debtor (null for the other schemes).
            $table->date('refund_window_ends_at')->nullable();
            $table->date('due_date');
            $table->string('mandate_reference', 35)->nullable();
            $table->string('sequence_type', 4)->nullable();
            $table->string('debtor_iban', 34)->nullable();
            $table->string('debtor_abi', 5)->nullable();
            $table->string('debtor_cab', 5)->nullable();
            $table->string('qrr_reference', 27)->nullable();
            $table->string('end_to_end_id', 35);
            $table->string('status', 20)->default('PENDING');
            $table->uuid('settlement_journal_entry_id')->nullable();
            $table->dateTime('settled_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'installment_id', 'status'], 'cri_installment_idx');
            $table->index(['tenant_id', 'batch_id', 'status'], 'cri_batch_idx');
            $table->index(['tenant_id', 'end_to_end_id'], 'cri_e2e_idx');
        });
    }

    private function reasonCodes(): void
    {
        if (Schema::hasTable('collection_return_reason_codes')) {
            return;
        }

        Schema::create('collection_return_reason_codes', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('company_id')->nullable();
            $table->string('code', 10);
            $table->string('source', 10);
            $table->string('iso_equivalent', 4)->nullable();
            $table->string('label_key', 120);
            $table->boolean('is_customer_fault')->default(true);
            $table->boolean('is_retryable')->default(false);
            $this->audit($table);

            $table->unique(['tenant_id', 'source', 'code'], 'crrc_code_uq');
        });
    }

    private function reopened(): void
    {
        if (Schema::hasTable('collection_reopened_installments')) {
            return;
        }

        Schema::create('collection_reopened_installments', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('original_installment_id')->constrained('invoice_installments')->restrictOnDelete();
            $table->foreignUuid('invoice_id')->constrained('invoices')->restrictOnDelete();
            $table->foreignUuid('customer_id')->constrained('contacts')->restrictOnDelete();
            $table->date('due_date');
            $table->decimal('amount', 14, 2);
            $table->string('status', 20)->default('UNPAID_REOPENED');
            $this->audit($table);

            $table->index(['tenant_id', 'original_installment_id'], 'cri2_orig_idx');
        });
    }

    private function penaltyNotes(): void
    {
        if (Schema::hasTable('collection_penalty_debit_notes')) {
            return;
        }

        Schema::create('collection_penalty_debit_notes', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->constrained('contacts')->restrictOnDelete();
            $table->foreignUuid('invoice_id')->nullable()->constrained('invoices')->nullOnDelete();
            $table->string('note_number', 40);
            $table->date('issue_date');
            $table->string('currency', 3)->default('EUR');
            $table->decimal('amount', 14, 2);
            $table->string('status', 12)->default('DRAFT');
            $table->string('description', 255)->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'note_number'], 'cpdn_number_uq');
        });
    }

    private function unpaids(): void
    {
        if (Schema::hasTable('collection_unpaid_returns')) {
            return;
        }

        Schema::create('collection_unpaid_returns', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('remittance_batch_id')->constrained('collection_remittance_batches')->restrictOnDelete();
            $table->foreignUuid('remittance_item_id')->constrained('collection_remittance_items')->restrictOnDelete();
            $table->foreignUuid('original_installment_id')->constrained('invoice_installments')->restrictOnDelete();
            $table->foreignUuid('customer_id')->constrained('contacts')->restrictOnDelete();
            $table->string('return_type', 30);
            $table->string('r_transaction', 12)->nullable();
            $table->string('return_reason_code_iso', 10);
            $table->string('return_reason_source', 10)->default('ISO');
            $table->date('return_date');
            $table->decimal('original_amount', 14, 2);
            $table->decimal('bank_unpaid_charges_amount', 12, 2)->default(0);
            $table->decimal('customer_penalty_rebill_amount', 12, 2)->default(0);
            $table->foreignUuid('reopened_installment_id')->nullable()->constrained('collection_reopened_installments')->nullOnDelete();
            $table->foreignUuid('penalty_debit_note_id')->nullable()->constrained('collection_penalty_debit_notes')->nullOnDelete();
            $table->uuid('journal_entry_id')->nullable();
            $table->string('input_channel', 20)->default('MANUAL');
            $this->audit($table);

            $table->unique(['tenant_id', 'remittance_item_id'], 'cur_item_uq');
            $table->index(['tenant_id', 'return_date'], 'cur_date_idx');
            $table->index(['tenant_id', 'customer_id'], 'cur_customer_idx');
        });
    }

    private function ratings(): void
    {
        if (Schema::hasTable('customer_collection_ratings')) {
            return;
        }

        Schema::create('customer_collection_ratings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->constrained('contacts')->cascadeOnDelete();
            $table->unsignedSmallInteger('score')->default(100);
            $table->unsignedInteger('unpaid_count')->default(0);
            $table->decimal('unpaid_total_amount', 16, 2)->default(0);
            $table->string('risk_status', 12)->default('LOW');
            $table->dateTime('last_unpaid_at')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'customer_id'], 'ccr_customer_uq');
        });
    }
};
