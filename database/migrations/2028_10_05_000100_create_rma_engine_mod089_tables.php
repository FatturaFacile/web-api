<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #277 (Mod 089) — enterprise RMA, returns and replacements engine: the return authorization aggregate with its lines, the status
 * history, the warehouse inspection log, the documents generated along the lifecycle (credit note, replacement order, gift card, supplier
 * return, stock movements, commission and loyalty reversals) and the per legal entity return policy.
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row). Money and quantities are decimals, JSON columns
 * instead of JSONB, no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('rma_policies')) {
            Schema::create('rma_policies', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('legal_entity_id')->nullable();
                $table->string('fiscal_country', 2)->default('IT');
                $table->unsignedSmallInteger('return_window_days')->default(30);
                $table->unsignedSmallInteger('warranty_months')->default(24);
                $table->decimal('restocking_fee_percent', 5, 2)->default(0);
                $table->string('default_carrier_code', 20)->nullable();
                $table->boolean('require_lot_match')->default(true);
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'legal_entity_id'], 'rma_pol_tenant_le_uq');
            });
        }

        if (! Schema::hasTable('rma_authorizations')) {
            Schema::create('rma_authorizations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('legal_entity_id')->nullable();
                $table->string('rma_number', 40);
                $table->foreignUuid('customer_id')->constrained('contacts')->cascadeOnDelete();
                $table->uuid('original_sales_order_id')->nullable();
                $table->uuid('original_sales_invoice_id')->nullable();
                $table->uuid('original_pos_order_id')->nullable();
                $table->string('return_channel', 20);
                $table->string('status', 20)->default('requested');
                $table->string('fiscal_country', 2)->default('IT');
                $table->string('currency', 3)->default('EUR');
                $table->uuid('warehouse_id')->nullable();
                $table->string('carrier_code', 20)->nullable();
                $table->string('tracking_number', 80)->nullable();
                $table->string('return_label_url', 500)->nullable();
                $table->string('rma_barcode', 80)->nullable();
                $table->timestamp('requested_at')->nullable();
                $table->timestamp('approved_at')->nullable();
                $table->timestamp('in_transit_at')->nullable();
                $table->timestamp('received_at')->nullable();
                $table->timestamp('inspected_at')->nullable();
                $table->timestamp('settled_at')->nullable();
                $table->timestamp('rejected_at')->nullable();
                $table->text('notes')->nullable();
                $table->text('rejection_reason')->nullable();
                $table->boolean('window_overridden')->default(false);
                $table->decimal('total_refund_amount', 14, 2)->default(0);
                $table->json('settlement_summary')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'rma_number'], 'rma_auth_number_uq');
                $table->index(['tenant_id', 'status', 'requested_at'], 'rma_auth_status_ix');
                $table->index(['tenant_id', 'return_channel'], 'rma_auth_channel_ix');
                $table->index(['tenant_id', 'legal_entity_id'], 'rma_auth_le_ix');
                $table->index('original_sales_invoice_id', 'rma_auth_invoice_ix');
                $table->index('original_sales_order_id', 'rma_auth_order_ix');
                $table->index('original_pos_order_id', 'rma_auth_pos_ix');
            });
        }

        if (! Schema::hasTable('rma_authorization_lines')) {
            Schema::create('rma_authorization_lines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('rma_id')->constrained('rma_authorizations')->cascadeOnDelete();
                $table->uuid('original_order_line_id')->nullable();
                $table->uuid('original_invoice_line_id')->nullable();
                $table->uuid('original_pos_line_id')->nullable();
                $table->uuid('product_id');
                $table->string('description', 255)->nullable();
                $table->uuid('supplier_id')->nullable();
                $table->uuid('lot_or_serial_id')->nullable();
                $table->string('lot_number', 80)->nullable();
                $table->string('serial_number', 80)->nullable();
                $table->decimal('requested_qty', 14, 4);
                $table->decimal('received_qty', 14, 4)->default(0);
                $table->decimal('approved_qty', 14, 4)->default(0);
                $table->decimal('unit_price', 14, 4)->default(0);
                $table->uuid('tax_rate_id')->nullable();
                $table->decimal('tax_rate', 5, 2)->default(0);
                $table->string('return_reason_code', 30);
                $table->string('inspection_disposition', 30)->nullable();
                $table->string('financial_resolution', 30)->nullable();
                $table->decimal('restocking_fee_percent', 5, 2)->default(0);
                $table->decimal('restocking_fee_amount', 14, 2)->default(0);
                $table->decimal('net_refund_amount', 14, 2)->default(0);
                $table->uuid('replacement_product_id')->nullable();
                $table->uuid('disposition_warehouse_id')->nullable();
                $table->text('inspection_notes')->nullable();
                $table->json('photo_attachments')->nullable();
                $table->timestamp('settled_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['rma_id', 'product_id'], 'rma_line_product_ix');
                $table->index(['tenant_id', 'supplier_id'], 'rma_line_supplier_ix');
                $table->index(['tenant_id', 'return_reason_code'], 'rma_line_reason_ix');
                $table->index('original_invoice_line_id', 'rma_line_inv_line_ix');
                $table->index('original_order_line_id', 'rma_line_ord_line_ix');
                $table->index('original_pos_line_id', 'rma_line_pos_line_ix');
            });
        }

        if (! Schema::hasTable('rma_status_history')) {
            Schema::create('rma_status_history', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('rma_id')->constrained('rma_authorizations')->cascadeOnDelete();
                $table->string('from_status', 20)->nullable();
                $table->string('to_status', 20);
                $table->uuid('actor_id')->nullable();
                $table->text('note')->nullable();
                $table->json('metadata')->nullable();
                $table->timestamps();

                $table->index(['rma_id', 'created_at'], 'rma_hist_rma_ix');
            });
        }

        if (! Schema::hasTable('rma_inspection_logs')) {
            Schema::create('rma_inspection_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('rma_id')->constrained('rma_authorizations')->cascadeOnDelete();
                $table->foreignUuid('rma_line_id')->nullable()->constrained('rma_authorization_lines')->cascadeOnDelete();
                $table->string('action', 30);
                $table->string('source', 20)->default('web');
                $table->decimal('quantity', 14, 4)->default(0);
                $table->string('disposition', 30)->nullable();
                $table->json('photos')->nullable();
                $table->text('notes')->nullable();
                $table->uuid('stock_movement_id')->nullable();
                $table->uuid('supplier_return_id')->nullable();
                $table->uuid('operator_id')->nullable();
                $table->timestamps();

                $table->index(['rma_id', 'created_at'], 'rma_insp_rma_ix');
            });
        }

        if (! Schema::hasTable('rma_linked_documents')) {
            Schema::create('rma_linked_documents', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('rma_id')->constrained('rma_authorizations')->cascadeOnDelete();
                $table->foreignUuid('rma_line_id')->nullable()->constrained('rma_authorization_lines')->cascadeOnDelete();
                $table->string('document_type', 30);
                $table->uuid('document_id')->nullable();
                $table->string('reference', 120)->nullable();
                $table->decimal('amount', 14, 2)->nullable();
                $table->json('meta')->nullable();
                $table->timestamps();

                $table->index(['rma_id', 'document_type'], 'rma_doc_rma_type_ix');
                $table->index(['document_type', 'document_id'], 'rma_doc_target_ix');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('rma_linked_documents');
        Schema::dropIfExists('rma_inspection_logs');
        Schema::dropIfExists('rma_status_history');
        Schema::dropIfExists('rma_authorization_lines');
        Schema::dropIfExists('rma_authorizations');
        Schema::dropIfExists('rma_policies');
    }
};
