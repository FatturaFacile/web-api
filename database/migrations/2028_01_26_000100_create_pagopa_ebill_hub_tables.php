<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #597 (Mod 351) — PagoPA & eBill hub: the Italian creditor institution configuration, the GPD/ACA debt positions with their installments, the
 * real-time receipts (RT) and the PSP reporting flows (FDR) with their items; and the Swiss multi-biller eBill profiles with the cached recipient
 * subscriptions, the postal fallback queue and the hub columns of the existing eBill transmissions (Mod 283 owns `ebill_transmissions`).
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row). JSON columns instead of JSONB and no engine specific SQL, so the
 * same migration runs on SQLite (local, tests) and PostgreSQL (CI, production). Idempotent: every step skips what already exists.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->intermediaryConfigs();
        $this->iuvSequences();
        $this->debtPositions();
        $this->installments();
        $this->rtReceipts();
        $this->fdrFlows();
        $this->fdrFlowItems();
        $this->billerProfiles();
        $this->recipientSubscriptions();
        $this->postalDispatches();
        $this->transmissionColumns();
    }

    public function down(): void
    {
        if (Schema::hasTable('ebill_transmissions') && Schema::hasColumn('ebill_transmissions', 'biller_profile_id')) {
            Schema::table('ebill_transmissions', function (Blueprint $table): void {
                $table->dropConstrainedForeignId('biller_profile_id');
                $table->dropColumn(['fallback_method', 'fallback_executed_at', 'fallback_reference', 'viewed_at']);
            });
        }

        foreach ([
            'ebill_postal_dispatches', 'ebill_recipient_subscriptions', 'ebill_biller_profiles', 'pagopa_fdr_flow_items', 'pagopa_fdr_flows',
            'pagopa_rt_receipts', 'pagopa_installments', 'pagopa_debt_positions', 'pagopa_iuv_sequences', 'pagopa_intermediary_configs',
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

    private function intermediaryConfigs(): void
    {
        if (Schema::hasTable('pagopa_intermediary_configs')) {
            return;
        }

        Schema::create('pagopa_intermediary_configs', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->string('creditor_fiscal_code', 11);
            $table->string('creditor_name', 160);
            $table->string('station_id', 40);
            $table->string('intermediary_id', 40);
            $table->string('application_code', 2)->default('02');
            $table->string('aux_digit', 1)->default('3');
            $table->string('segregation_code', 2)->nullable();
            $table->string('cbill_code', 8)->nullable();
            $table->string('transport', 10)->default('rest');
            $table->string('provider', 20)->default('sandbox');
            $table->string('gpd_base_url', 255)->nullable();
            $table->string('aca_base_url', 255)->nullable();
            $table->string('fdr_base_url', 255)->nullable();
            $table->text('api_key')->nullable(); // encrypted cast
            $table->text('mtls_certificate_pem')->nullable(); // encrypted cast
            $table->text('mtls_private_key_pem')->nullable(); // encrypted cast
            $table->string('app_io_service_id', 80)->nullable();
            $table->text('app_io_api_key')->nullable(); // encrypted cast
            $table->string('default_iban', 34)->nullable();
            $table->string('secondary_iban', 34)->nullable();
            $table->json('split_rules')->nullable();
            $table->string('webhook_slug', 64);
            $table->text('webhook_secret')->nullable(); // encrypted cast
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique('webhook_slug', 'pagopacfg_slug_uq');
            $table->unique(['tenant_id', 'creditor_fiscal_code', 'station_id'], 'pagopacfg_creditor_uq');
            $table->index(['tenant_id', 'company_id'], 'pagopacfg_company_idx');
        });
    }

    private function iuvSequences(): void
    {
        if (Schema::hasTable('pagopa_iuv_sequences')) {
            return;
        }

        Schema::create('pagopa_iuv_sequences', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('config_id')->constrained('pagopa_intermediary_configs')->cascadeOnDelete();
            $table->unsignedBigInteger('last_sequence')->default(0);
            $table->timestamps();

            $table->unique('config_id', 'pagopaseq_config_uq');
        });
    }

    private function debtPositions(): void
    {
        if (Schema::hasTable('pagopa_debt_positions')) {
            return;
        }

        Schema::create('pagopa_debt_positions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('config_id')->constrained('pagopa_intermediary_configs')->cascadeOnDelete();
            $table->foreignUuid('company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->foreignUuid('invoice_id')->nullable()->constrained('invoices')->nullOnDelete();
            $table->string('iuv', 17);
            $table->string('notice_number', 18);
            $table->string('cbill_code', 8)->nullable();
            $table->string('causale', 140)->nullable();
            $table->string('debtor_fiscal_code', 16)->nullable();
            $table->string('debtor_full_name', 160);
            $table->unsignedBigInteger('amount_cents');
            $table->unsignedBigInteger('paid_amount_cents')->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->date('due_date');
            $table->date('validity_date')->nullable();
            $table->boolean('is_installment_plan')->default(false);
            $table->json('multi_beneficiary_splits')->nullable();
            $table->string('gpd_sync_status', 20)->default('draft');
            $table->string('payment_status', 20)->default('unpaid');
            $table->string('aca_external_id', 80)->nullable();
            $table->timestamp('gpd_published_at')->nullable();
            $table->string('app_io_message_id', 80)->nullable();
            $table->timestamp('app_io_notified_at')->nullable();
            $table->string('notice_pdf_path', 255)->nullable();
            $this->audit($table);

            $table->unique(['config_id', 'iuv'], 'pagopadp_iuv_uq');
            $table->unique(['config_id', 'notice_number'], 'pagopadp_notice_uq');
            $table->index(['tenant_id', 'payment_status'], 'pagopadp_payment_idx');
            $table->index(['tenant_id', 'gpd_sync_status'], 'pagopadp_sync_idx');
            $table->index(['tenant_id', 'invoice_id'], 'pagopadp_invoice_idx');
            $table->index(['tenant_id', 'due_date'], 'pagopadp_due_idx');
        });
    }

    private function installments(): void
    {
        if (Schema::hasTable('pagopa_installments')) {
            return;
        }

        Schema::create('pagopa_installments', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('debt_position_id')->constrained('pagopa_debt_positions')->cascadeOnDelete();
            $table->unsignedSmallInteger('installment_number');
            $table->string('iuv', 17);
            $table->string('notice_number', 18);
            $table->unsignedBigInteger('amount_cents');
            $table->unsignedBigInteger('paid_amount_cents')->default(0);
            $table->date('due_date');
            $table->string('status', 20)->default('unpaid');
            // Up to five transfers (one per beneficiary IBAN) per payment, SANP v3.
            $table->json('transfer_breakdown')->nullable();
            $table->timestamps();

            $table->unique(['debt_position_id', 'installment_number'], 'pagopainst_number_uq');
            $table->index(['tenant_id', 'iuv'], 'pagopainst_iuv_idx');
        });
    }

    private function rtReceipts(): void
    {
        if (Schema::hasTable('pagopa_rt_receipts')) {
            return;
        }

        Schema::create('pagopa_rt_receipts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('config_id')->constrained('pagopa_intermediary_configs')->cascadeOnDelete();
            $table->foreignUuid('debt_position_id')->nullable()->constrained('pagopa_debt_positions')->nullOnDelete();
            $table->foreignUuid('installment_id')->nullable()->constrained('pagopa_installments')->nullOnDelete();
            $table->string('iuv', 17);
            $table->string('notice_number', 18)->nullable();
            $table->string('ccp', 40);
            $table->string('psp_id', 40)->nullable();
            $table->string('psp_name', 160)->nullable();
            $table->string('payment_channel', 40)->nullable();
            $table->unsignedBigInteger('paid_amount_cents');
            $table->unsignedBigInteger('fee_cents')->default(0);
            $table->timestamp('payment_timestamp');
            $table->longText('raw_payload')->nullable();
            // Customer payment (and so the ledger entry) created in the Prima Nota when the receipt was matched.
            $table->uuid('payment_id')->nullable();
            $table->string('ledger_entry_id', 64)->nullable();
            $table->string('reconciliation_status', 20)->default('pending');
            $this->audit($table);

            $table->unique(['config_id', 'iuv', 'ccp'], 'pagoparc_payment_uq');
            $table->index(['tenant_id', 'reconciliation_status'], 'pagoparc_status_idx');
            $table->index(['tenant_id', 'debt_position_id'], 'pagoparc_position_idx');
        });
    }

    private function fdrFlows(): void
    {
        if (Schema::hasTable('pagopa_fdr_flows')) {
            return;
        }

        Schema::create('pagopa_fdr_flows', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('config_id')->constrained('pagopa_intermediary_configs')->cascadeOnDelete();
            $table->string('flow_id', 100);
            $table->date('flow_date');
            $table->string('psp_id', 40)->nullable();
            $table->string('psp_name', 160)->nullable();
            // identificativoUnivocoRegolamento: the reference of the cumulative wire the PSP sends to the creditor.
            $table->string('iur', 100);
            $table->date('regulation_date')->nullable();
            $table->unsignedInteger('total_payments_count')->default(0);
            $table->unsignedBigInteger('total_amount_cents')->default(0);
            $table->longText('raw_payload')->nullable();
            // Bank statement line (camt.053 / CBI) of the cumulative credit.
            $table->uuid('matched_bank_transaction_id')->nullable();
            $table->string('reconciliation_status', 20)->default('imported');
            $table->bigInteger('discrepancy_cents')->default(0);
            $table->json('discrepancy_notes')->nullable();
            $table->timestamp('reconciled_at')->nullable();
            $this->audit($table);

            $table->unique(['config_id', 'flow_id'], 'pagopafdr_flow_uq');
            $table->index(['tenant_id', 'iur'], 'pagopafdr_iur_idx');
            $table->index(['tenant_id', 'reconciliation_status'], 'pagopafdr_status_idx');
        });
    }

    private function fdrFlowItems(): void
    {
        if (Schema::hasTable('pagopa_fdr_flow_items')) {
            return;
        }

        Schema::create('pagopa_fdr_flow_items', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('fdr_flow_id')->constrained('pagopa_fdr_flows')->cascadeOnDelete();
            $table->foreignUuid('debt_position_id')->nullable()->constrained('pagopa_debt_positions')->nullOnDelete();
            $table->foreignUuid('installment_id')->nullable()->constrained('pagopa_installments')->nullOnDelete();
            $table->string('iuv', 17);
            $table->string('iur', 100);
            $table->unsignedBigInteger('paid_amount_cents');
            // 0 = paid, 9 = revoked / stand-in (the payment did not settle).
            $table->string('outcome_code', 2)->default('0');
            $table->date('settlement_date')->nullable();
            $table->string('match_status', 20)->default('unmatched');
            $table->timestamps();

            $table->index(['fdr_flow_id', 'iuv'], 'pagopafdritem_iuv_idx');
            $table->index(['tenant_id', 'iuv'], 'pagopafdritem_tenant_iuv_idx');
        });
    }

    private function billerProfiles(): void
    {
        if (Schema::hasTable('ebill_biller_profiles')) {
            return;
        }

        Schema::create('ebill_biller_profiles', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('company_id')->nullable()->constrained('companies')->nullOnDelete();
            $table->string('biller_id', 17);
            $table->string('biller_name', 160);
            $table->string('uid_che', 15)->nullable();
            $table->string('vat_number_che', 20)->nullable();
            $table->string('network_partner', 20)->default('six_paynet');
            $table->string('provider', 30)->default('sandbox_simulator');
            $table->string('api_base_url', 255)->nullable();
            $table->string('client_id', 190)->nullable();
            $table->text('client_secret')->nullable(); // encrypted cast
            $table->text('signing_certificate_pem')->nullable(); // encrypted cast
            $table->text('private_key_pem')->nullable(); // encrypted cast
            $table->timestamp('certificate_expires_at')->nullable();
            $table->string('default_iban', 34)->nullable();
            $table->string('default_qr_iban', 34)->nullable();
            $table->boolean('standing_approval_enabled')->default(false);
            $table->string('fallback_channel', 20)->default('email_qr_bill');
            $table->unsignedSmallInteger('fallback_delay_hours')->default(0);
            $table->boolean('attach_courtesy_pdf')->default(true);
            $table->string('webhook_slug', 64);
            $table->text('webhook_secret')->nullable(); // encrypted cast
            $table->boolean('active')->default(true);
            $this->audit($table);

            $table->unique('webhook_slug', 'ebillbiller_slug_uq');
            $table->unique(['tenant_id', 'biller_id'], 'ebillbiller_biller_uq');
            $table->index(['tenant_id', 'company_id'], 'ebillbiller_company_idx');
        });
    }

    private function recipientSubscriptions(): void
    {
        if (Schema::hasTable('ebill_recipient_subscriptions')) {
            return;
        }

        Schema::create('ebill_recipient_subscriptions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->constrained('contacts')->cascadeOnDelete();
            $table->foreignUuid('biller_profile_id')->constrained('ebill_biller_profiles')->cascadeOnDelete();
            $table->string('ebill_account_id', 40)->nullable();
            $table->string('lookup_email', 190)->nullable();
            $table->string('lookup_uid', 15)->nullable();
            $table->string('subscription_status', 20)->default('not_subscribed');
            $table->boolean('standing_approval_active')->default(false);
            $table->timestamp('last_verified_at')->nullable();
            $table->timestamps();

            $table->unique(['biller_profile_id', 'customer_id'], 'ebillsub_pair_uq');
            $table->index(['tenant_id', 'subscription_status'], 'ebillsub_status_idx');
        });
    }

    private function postalDispatches(): void
    {
        if (Schema::hasTable('ebill_postal_dispatches')) {
            return;
        }

        Schema::create('ebill_postal_dispatches', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('invoice_id')->nullable()->constrained('invoices')->nullOnDelete();
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->foreignUuid('biller_profile_id')->nullable()->constrained('ebill_biller_profiles')->nullOnDelete();
            $table->uuid('transmission_id')->nullable();
            $table->string('status', 20)->default('queued');
            $table->string('pdf_path', 255)->nullable();
            $table->json('recipient_address')->nullable();
            $table->timestamp('queued_at')->nullable();
            $table->timestamp('sent_at')->nullable();
            $table->timestamps();

            $table->index(['tenant_id', 'status'], 'ebillpostal_status_idx');
        });
    }

    private function transmissionColumns(): void
    {
        if (! Schema::hasTable('ebill_transmissions') || Schema::hasColumn('ebill_transmissions', 'biller_profile_id')) {
            return;
        }

        Schema::table('ebill_transmissions', function (Blueprint $table): void {
            $table->foreignUuid('biller_profile_id')->nullable()->constrained('ebill_biller_profiles')->nullOnDelete();
            $table->string('fallback_method', 20)->nullable();
            $table->timestamp('fallback_executed_at')->nullable();
            $table->string('fallback_reference', 120)->nullable();
            $table->timestamp('viewed_at')->nullable();
        });
    }
};
