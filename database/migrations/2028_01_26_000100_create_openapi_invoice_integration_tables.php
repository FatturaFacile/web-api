<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * OpenAPI.com Invoice integration (invoice.openapi.com): per-tenant credentials, registered company configurations (IT/FR/DE/BE),
 * electronic invoices with their status timeline, electronic receipts / e-receipts, cashiers, store events, FR e-reporting,
 * the idempotent webhook inbox and the API call log. Only portable column types (uuid, string, text, json, decimal, timestamp)
 * so the migration runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('oai_settings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->boolean('is_enabled')->default(false);
            $table->string('environment', 12)->default('sandbox');
            $table->text('api_token')->nullable();
            $table->string('webhook_slug', 80);
            $table->text('webhook_secret')->nullable();
            $table->unsignedSmallInteger('timeout_seconds')->default(30);
            $table->boolean('auto_sync_invoices')->default(true);
            $table->json('enabled_countries')->nullable();
            $table->string('connection_status', 20)->default('unknown');
            $table->timestamp('last_connection_tested_at')->nullable();
            $table->unsignedInteger('last_connection_latency_ms')->nullable();
            $table->text('last_connection_message')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id']);
            $table->unique(['webhook_slug']);
        });

        Schema::create('oai_company_configurations', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('country', 2);
            $table->string('fiscal_id', 40);
            $table->string('remote_id', 80)->nullable();
            $table->string('vat_id', 40)->nullable();
            $table->string('name');
            $table->string('email');
            $table->boolean('active')->default(true);
            $table->json('flags')->nullable();
            $table->json('address')->nullable();
            $table->json('stores')->nullable();
            $table->json('api_configurations')->nullable();
            $table->string('receipts_tax_code', 40)->nullable();
            $table->json('annuaire')->nullable();
            $table->timestamp('webhooks_registered_at')->nullable();
            $table->timestamp('last_synced_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'country', 'fiscal_id']);
            $table->index(['tenant_id', 'country']);
        });

        Schema::create('oai_invoices', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('country', 2);
            $table->string('remote_id', 80)->nullable();
            $table->string('direction', 10)->default('outgoing');
            $table->string('state', 12)->default('QUEUED');
            $table->string('external_status', 30)->nullable();
            $table->string('fiscal_id', 40)->nullable();
            $table->string('document_type', 10)->nullable();
            $table->string('document_number', 60)->nullable();
            $table->date('issue_date')->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->decimal('total_amount_excluding_tax', 15, 2)->nullable();
            $table->decimal('total_tax_amount', 15, 2)->nullable();
            $table->decimal('total_amount_including_tax', 15, 2)->nullable();
            $table->string('transmission_id', 80)->nullable();
            $table->json('sender')->nullable();
            $table->json('recipient')->nullable();
            $table->json('details')->nullable();
            $table->json('attachments')->nullable();
            $table->json('request_payload')->nullable();
            $table->longText('xml_payload')->nullable();
            $table->string('local_invoice_id', 40)->nullable();
            $table->boolean('simulated')->default(false);
            $table->unsignedSmallInteger('attempts')->default(0);
            $table->string('error_code', 60)->nullable();
            $table->text('error_message')->nullable();
            $table->timestamp('transmitted_at')->nullable();
            $table->timestamp('last_synced_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'country', 'remote_id']);
            $table->index(['tenant_id', 'country', 'state']);
            $table->index(['tenant_id', 'document_number']);
            $table->index(['tenant_id', 'local_invoice_id']);
        });

        Schema::create('oai_invoice_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('invoice_id')->constrained('oai_invoices')->cascadeOnDelete();
            $table->string('source', 12);
            $table->string('state', 12)->nullable();
            $table->string('external_status', 30)->nullable();
            $table->text('message')->nullable();
            $table->json('payload')->nullable();
            $table->timestamp('occurred_at');
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'invoice_id', 'occurred_at']);
        });

        Schema::create('oai_receipts', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('kind', 12);
            $table->string('remote_id', 80)->nullable();
            $table->string('fiscal_id', 40)->nullable();
            $table->string('type', 10)->default('sale');
            $table->string('status', 20)->default('new');
            $table->string('document_number', 60)->nullable();
            $table->timestamp('document_date')->nullable();
            $table->decimal('total_amount', 15, 2)->nullable();
            $table->string('parent_receipt_id', 80)->nullable();
            $table->string('store_id', 80)->nullable();
            $table->string('cr_id', 80)->nullable();
            $table->string('cashier_id', 80)->nullable();
            $table->boolean('is_voidable')->default(false);
            $table->boolean('is_returnable')->default(false);
            $table->json('items')->nullable();
            $table->json('request_payload')->nullable();
            $table->json('payload')->nullable();
            $table->string('error_code', 60)->nullable();
            $table->text('error_message')->nullable();
            $table->timestamp('queued_window_notice_at')->nullable();
            $table->timestamp('last_synced_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'kind', 'remote_id']);
            $table->index(['tenant_id', 'kind', 'status']);
            $table->index(['tenant_id', 'parent_receipt_id']);
        });

        Schema::create('oai_cashiers', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('remote_id', 80);
            $table->string('fiscal_id', 40)->nullable();
            $table->string('name');
            $table->string('email');
            $table->string('status', 30)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'remote_id']);
        });

        Schema::create('oai_store_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('remote_id', 80)->nullable();
            $table->string('fiscal_id', 40)->nullable();
            $table->string('store_id', 80);
            $table->string('pem_serial', 80)->nullable();
            $table->string('action', 40);
            $table->json('request_data')->nullable();
            $table->json('response')->nullable();
            $table->timestamp('occurred_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'store_id', 'occurred_at']);
            $table->unique(['tenant_id', 'remote_id']);
        });

        Schema::create('oai_ereports', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('kind', 24);
            $table->string('remote_id', 80)->nullable();
            $table->string('fiscal_id', 40)->nullable();
            $table->string('type_code', 4)->nullable();
            $table->string('document_id', 80)->nullable();
            $table->string('state', 30)->nullable();
            $table->json('request_payload')->nullable();
            $table->json('payload')->nullable();
            $table->string('error_code', 60)->nullable();
            $table->text('error_message')->nullable();
            $table->timestamp('last_synced_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'kind', 'remote_id']);
            $table->index(['tenant_id', 'kind', 'state']);
        });

        Schema::create('oai_webhook_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('dedup_key', 64);
            $table->string('event', 40);
            $table->string('resource', 24)->nullable();
            $table->string('remote_id', 80)->nullable();
            $table->string('status', 12)->default('received');
            $table->unsignedSmallInteger('attempts')->default(0);
            $table->json('payload')->nullable();
            $table->text('error_message')->nullable();
            $table->timestamp('received_at');
            $table->timestamp('processed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'dedup_key']);
            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'event']);
        });

        Schema::create('oai_api_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('method', 8);
            $table->string('path', 255);
            $table->string('environment', 12);
            $table->unsignedSmallInteger('status_code')->nullable();
            $table->boolean('success')->default(false);
            $table->unsignedSmallInteger('attempts')->default(1);
            $table->unsignedInteger('duration_ms')->default(0);
            $table->json('request_summary')->nullable();
            $table->json('response_summary')->nullable();
            $table->text('error_message')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'created_at']);
            $table->index(['tenant_id', 'success']);
        });
    }

    public function down(): void
    {
        foreach (['oai_api_logs', 'oai_webhook_events', 'oai_ereports', 'oai_store_events', 'oai_cashiers', 'oai_receipts', 'oai_invoice_events', 'oai_invoices', 'oai_company_configurations', 'oai_settings'] as $table) {
            Schema::dropIfExists($table);
        }
    }
};
