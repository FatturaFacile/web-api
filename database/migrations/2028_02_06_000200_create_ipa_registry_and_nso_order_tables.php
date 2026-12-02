<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #285 — the local cache of the IPA registry (Indice della Pubblica Amministrazione: billing offices and their Codice Univoco Ufficio) and the NSO
 * (Nodo Smistamento Ordini) orders of the healthcare entities of the SSN with their lines and audit events. Tenant isolation is the application level
 * TenantScope (nullable tenant_id; null rows are global read-only reference data: the IPA registry is public). JSON columns instead of JSONB and no engine
 * specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('ipa_offices')) {
            Schema::create('ipa_offices', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('office_code', 6);
                $table->string('office_name')->nullable();
                $table->string('administration_code', 40)->nullable();
                $table->string('administration_name')->nullable();
                $table->string('fiscal_code', 16)->nullable();
                $table->string('city', 120)->nullable();
                $table->string('province', 2)->nullable();
                $table->string('pec')->nullable();
                $table->boolean('is_healthcare')->default(false);
                $table->boolean('e_invoicing_active')->default(true);
                $table->boolean('split_payment_applicable')->nullable();
                $table->string('status', 20)->default('active');
                $table->string('source', 20)->default('import');
                $table->timestamp('synced_at')->nullable();
                $table->json('raw')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'office_code']);
                $table->index('office_code');
                $table->index('fiscal_code');
            });
        }

        if (! Schema::hasTable('nso_orders')) {
            Schema::create('nso_orders', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->uuid('sales_order_id')->nullable()->index();
                $table->uuid('invoice_id')->nullable()->index();
                $table->uuid('related_order_id')->nullable()->index();
                $table->string('document_kind', 30)->default('order');
                $table->string('cycle', 20)->default('simple');
                $table->string('status', 20)->default('received')->index();
                $table->string('match_status', 20)->default('unmatched');
                $table->string('order_id', 60);
                $table->date('issue_date');
                $table->string('buyer_endpoint_id', 60)->nullable();
                $table->string('supplier_endpoint_id', 60)->nullable();
                $table->string('agreement_code', 100)->nullable();
                $table->string('triplet', 200)->nullable();
                $table->string('cig', 15)->nullable();
                $table->string('cup', 15)->nullable();
                $table->string('buyer_name')->nullable();
                $table->string('buyer_vat', 30)->nullable();
                $table->string('buyer_fiscal_code', 16)->nullable();
                $table->string('buyer_ipa_code', 6)->nullable();
                $table->string('delivery_name')->nullable();
                $table->string('delivery_street')->nullable();
                $table->string('delivery_postal_code', 20)->nullable();
                $table->string('delivery_city', 120)->nullable();
                $table->string('delivery_country', 2)->nullable();
                $table->date('requested_delivery_date')->nullable();
                $table->string('currency', 3)->default('EUR');
                $table->decimal('total_net', 15, 2)->default(0);
                $table->decimal('total_gross', 15, 2)->default(0);
                $table->text('note')->nullable();
                $table->string('received_via', 20)->default('manual_import');
                $table->string('response_code', 30)->nullable();
                $table->text('response_note')->nullable();
                $table->timestamp('responded_at')->nullable();
                $table->longText('xml_content')->nullable();
                $table->longText('response_xml')->nullable();
                $table->json('unmatched_reasons')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'order_id', 'buyer_endpoint_id', 'document_kind'], 'nso_orders_identity_unique');
                $table->index(['tenant_id', 'status']);
            });
        }

        if (! Schema::hasTable('nso_order_lines')) {
            Schema::create('nso_order_lines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('nso_order_id')->constrained('nso_orders')->cascadeOnDelete();
                $table->string('line_id', 20);
                $table->unsignedInteger('position')->default(0);
                $table->string('description', 1000)->nullable();
                $table->string('item_name')->nullable();
                $table->decimal('quantity', 14, 4)->default(1);
                $table->string('unit_code', 10)->nullable();
                $table->decimal('unit_price', 15, 4)->default(0);
                $table->decimal('line_total', 15, 2)->default(0);
                $table->decimal('vat_rate', 5, 2)->default(0);
                $table->string('aic_code', 20)->nullable();
                $table->string('dm_code', 30)->nullable();
                $table->string('cpv_code', 20)->nullable();
                $table->string('gtin', 20)->nullable();
                $table->string('supplier_item_code', 60)->nullable();
                $table->string('buyer_item_code', 60)->nullable();
                $table->string('cig', 15)->nullable();
                $table->string('cup', 15)->nullable();
                $table->uuid('product_id')->nullable()->index();
                $table->string('match_status', 20)->default('unmatched');
                $table->string('matched_by', 20)->nullable();
                $table->uuid('sales_order_item_id')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['nso_order_id', 'position']);
            });
        }

        if (! Schema::hasTable('nso_order_events')) {
            Schema::create('nso_order_events', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('nso_order_id')->constrained('nso_orders')->cascadeOnDelete();
                $table->string('type', 40);
                $table->string('from_status', 20)->nullable();
                $table->string('to_status', 20)->nullable();
                $table->uuid('user_id')->nullable();
                $table->json('payload')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['nso_order_id', 'created_at']);
            });
        }
    }

    public function down(): void
    {
        foreach (['nso_order_events', 'nso_order_lines', 'nso_orders', 'ipa_offices'] as $table) {
            Schema::dropIfExists($table);
        }
    }
};
