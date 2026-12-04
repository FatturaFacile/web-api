<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Aruba Fatturazione Elettronica API v2: per-tenant configuration with encrypted credentials and tokens, linked companies (multicedenti), the ledger of
 * sent and received invoices, SDI notifications, financial communications (LIPE / dati fatture), buyer outcomes (esito committente), asynchronous
 * downloads and the raw log of the callbacks. Tenant isolation is the application level TenantScope. JSON columns instead of JSONB, no engine
 * specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->configurations();
        $this->multicedenti();
        $this->transmissions();
        $this->notifications();
        $this->financialCommunications();
        $this->esiti();
        $this->downloads();
        $this->webhookLogs();
    }

    public function down(): void
    {
        foreach ([
            'aruba_webhook_logs', 'aruba_downloads', 'aruba_esiti_committente', 'aruba_financial_communications', 'aruba_notifications',
            'aruba_transmissions', 'aruba_multicedenti', 'aruba_configurations',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function configurations(): void
    {
        if (Schema::hasTable('aruba_configurations')) {
            return;
        }

        Schema::create('aruba_configurations', function (Blueprint $table): void {
            $this->base($table);
            $table->string('environment', 12)->default('demo');
            // Encrypted by the model casts (ciphertext is longer than the clear value).
            $table->text('username')->nullable();
            $table->text('password')->nullable();
            $table->text('access_token')->nullable();
            $table->text('refresh_token')->nullable();
            $table->dateTime('access_token_expires_at')->nullable();
            $table->dateTime('refresh_token_expires_at')->nullable();
            $table->string('codice_destinatario', 7)->default('KRRH6B9');
            $table->text('webhook_secret')->nullable();
            // SHA-256 of the webhook secret: the callbacks carry only the API key, so the tenant is found by this hash.
            $table->string('webhook_secret_hash', 64)->nullable()->index('aruba_cfg_secret_idx');
            $table->string('sender_vat_code', 20)->nullable();
            $table->string('sender_country_code', 2)->default('IT');
            $table->boolean('auto_sign')->default(true);
            $table->boolean('enabled')->default(true);
            $table->unsignedTinyInteger('tier')->default(0);
            $table->unsignedInteger('hourly_limit')->default(60);
            $table->unsignedInteger('hourly_used')->default(0);
            $table->dateTime('hourly_window_started_at')->nullable();
            $table->unsignedBigInteger('annual_limit')->default(10000);
            $table->unsignedBigInteger('used_space_kb')->nullable();
            $table->unsignedBigInteger('max_space_kb')->nullable();
            $table->json('user_info')->nullable();
            $table->dateTime('last_signin_at')->nullable();
            $table->dateTime('last_connection_test_at')->nullable();
            $table->dateTime('last_sync_out_at')->nullable();
            $table->dateTime('last_sync_in_at')->nullable();
            $table->dateTime('last_multicedenti_sync_at')->nullable();
            $table->dateTime('last_usage_update_at')->nullable();
            $table->text('last_error')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id'], 'aruba_cfg_tenant_uq');
        });
    }

    private function multicedenti(): void
    {
        if (Schema::hasTable('aruba_multicedenti')) {
            return;
        }

        Schema::create('aruba_multicedenti', function (Blueprint $table): void {
            $this->base($table);
            $table->string('aruba_id', 80);
            $table->string('country_code', 2)->nullable();
            $table->string('vat_code', 30)->nullable();
            $table->string('description', 255)->nullable();
            $table->string('status', 40)->nullable();
            $table->unsignedBigInteger('used_space_kb')->nullable();
            $table->dateTime('aruba_created_at')->nullable();
            $table->json('report')->nullable();
            $table->dateTime('synced_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'aruba_id'], 'aruba_mc_uq');
            $table->index(['tenant_id', 'vat_code'], 'aruba_mc_vat_idx');
        });
    }

    private function transmissions(): void
    {
        if (Schema::hasTable('aruba_transmissions')) {
            return;
        }

        Schema::create('aruba_transmissions', function (Blueprint $table): void {
            $this->base($table);
            $table->string('direction', 3);
            $table->string('aruba_id', 80)->nullable();
            $table->string('filename', 255);
            $table->string('sdi_id', 40)->nullable();
            $table->unsignedTinyInteger('status_code')->nullable();
            $table->string('status', 40)->default('processing');
            $table->string('status_description', 500)->nullable();
            $table->string('doc_type', 20)->nullable();
            $table->string('invoice_type', 20)->nullable();
            $table->string('sender_description', 255)->nullable();
            $table->string('sender_vat_code', 30)->nullable();
            $table->string('sender_fiscal_code', 30)->nullable();
            $table->string('receiver_description', 255)->nullable();
            $table->string('receiver_vat_code', 30)->nullable();
            $table->string('receiver_fiscal_code', 30)->nullable();
            $table->string('invoice_number', 60)->nullable();
            $table->date('invoice_date')->nullable();
            $table->decimal('total_document', 14, 2)->nullable();
            $table->boolean('signed')->default(false);
            $table->boolean('pdd_available')->default(false);
            $table->string('source', 12)->default('sync');
            $table->string('sync_error_code', 12)->nullable();
            $table->string('sync_error_description', 500)->nullable();
            $table->json('async_errors')->nullable();
            $table->uuid('invoice_id')->nullable();
            $table->uuid('passive_invoice_id')->nullable();
            $table->string('xml_path', 500)->nullable();
            $table->string('zip_path', 500)->nullable();
            $table->string('pdd_path', 500)->nullable();
            $table->dateTime('aruba_created_at')->nullable();
            $table->dateTime('aruba_updated_at')->nullable();
            $table->dateTime('imported_at')->nullable();
            $table->dateTime('last_synced_at')->nullable();
            $table->json('payload')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'direction', 'filename'], 'aruba_tx_file_uq');
            $table->index(['tenant_id', 'direction', 'status'], 'aruba_tx_status_idx');
            $table->index(['tenant_id', 'sdi_id'], 'aruba_tx_sdi_idx');
            $table->index(['tenant_id', 'invoice_id'], 'aruba_tx_invoice_idx');
        });
    }

    private function notifications(): void
    {
        if (Schema::hasTable('aruba_notifications')) {
            return;
        }

        Schema::create('aruba_notifications', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('aruba_transmission_id')->nullable()->constrained('aruba_transmissions')->nullOnDelete();
            $table->string('direction', 3);
            $table->string('notify_type', 12);
            $table->string('filename', 255);
            $table->string('invoice_filename', 255)->nullable();
            $table->string('sdi_id', 40)->nullable();
            $table->string('result', 60)->nullable();
            $table->string('outcome_code', 12)->nullable();
            $table->dateTime('notified_at')->nullable();
            $table->longText('xml_content')->nullable();
            $table->json('payload')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'direction', 'filename'], 'aruba_nt_file_uq');
            $table->index(['tenant_id', 'aruba_transmission_id'], 'aruba_nt_tx_idx');
        });
    }

    private function financialCommunications(): void
    {
        if (Schema::hasTable('aruba_financial_communications')) {
            return;
        }

        Schema::create('aruba_financial_communications', function (Blueprint $table): void {
            $this->base($table);
            $table->string('comunication_type', 2);
            $table->string('request_id', 80)->nullable();
            $table->string('file_name', 255)->nullable();
            $table->string('file_id', 80)->nullable();
            $table->string('status', 20)->default('pending');
            $table->string('result', 12)->nullable();
            $table->string('notify_result', 12)->nullable();
            $table->string('elaborated_result', 12)->nullable();
            $table->dateTime('receipt_at')->nullable();
            $table->boolean('pdd_available')->default(false);
            $table->string('pdd_path', 500)->nullable();
            $table->string('error', 500)->nullable();
            $table->string('source_path', 500)->nullable();
            $table->dateTime('submitted_at')->nullable();
            $table->dateTime('last_checked_at')->nullable();
            $table->json('payload')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'request_id'], 'aruba_fc_req_uq');
            $table->index(['tenant_id', 'status'], 'aruba_fc_status_idx');
        });
    }

    private function esiti(): void
    {
        if (Schema::hasTable('aruba_esiti_committente')) {
            return;
        }

        Schema::create('aruba_esiti_committente', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('aruba_transmission_id')->nullable()->constrained('aruba_transmissions')->nullOnDelete();
            $table->string('filename', 255);
            $table->string('sdi_id', 40);
            $table->string('esito', 4);
            $table->string('numero', 40)->nullable();
            $table->unsignedSmallInteger('anno')->nullable();
            $table->unsignedSmallInteger('posizione')->nullable();
            $table->string('descrizione', 255)->nullable();
            $table->string('message_id', 80)->nullable();
            $table->string('esito_filename', 255)->nullable();
            $table->string('status', 40)->default('submitted');
            $table->string('error_code', 12)->nullable();
            $table->string('error_description', 500)->nullable();
            $table->dateTime('submitted_at')->nullable();
            $table->dateTime('last_checked_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'filename'], 'aruba_ec_file_idx');
            $table->index(['tenant_id', 'status'], 'aruba_ec_status_idx');
        });
    }

    private function downloads(): void
    {
        if (Schema::hasTable('aruba_downloads')) {
            return;
        }

        Schema::create('aruba_downloads', function (Blueprint $table): void {
            $this->base($table);
            $table->string('direction', 3);
            $table->json('invoice_ids');
            $table->json('types');
            $table->string('job_id', 120)->nullable();
            $table->string('status', 20)->default('requested');
            $table->string('storage_path', 500)->nullable();
            $table->string('error', 500)->nullable();
            $table->dateTime('requested_at')->nullable();
            $table->dateTime('completed_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status'], 'aruba_dl_status_idx');
        });
    }

    private function webhookLogs(): void
    {
        if (Schema::hasTable('aruba_webhook_logs')) {
            return;
        }

        Schema::create('aruba_webhook_logs', function (Blueprint $table): void {
            $this->base($table);
            $table->string('endpoint', 30);
            $table->string('idempotency_key', 64);
            $table->string('aruba_username', 190)->nullable();
            $table->json('headers')->nullable();
            $table->longText('payload')->nullable();
            $table->string('source_ip', 45)->nullable();
            $table->boolean('signature_valid')->default(false);
            $table->string('state', 12)->default('received');
            $table->text('error')->nullable();
            $table->dateTime('processed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['endpoint', 'idempotency_key'], 'aruba_wh_idem_uq');
            $table->index(['tenant_id', 'state'], 'aruba_wh_state_idx');
        });
    }
};
