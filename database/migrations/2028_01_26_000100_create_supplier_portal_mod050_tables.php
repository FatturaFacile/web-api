<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 050 — self-service supplier portal: scoped magic links, the supplier activity log, purchase order amendment
 * proposals, advance shipping notices (ASN), profile change requests, invoice submissions and portal attachments.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('sp_magic_links', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->uuid('portal_access_token_id')->nullable();
            $table->string('purpose', 30);
            $table->string('subject_type', 40)->nullable();
            $table->uuid('subject_id')->nullable();
            $table->string('sent_to', 190)->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamp('expires_at');
            $table->timestamp('redeemed_at')->nullable();
            $table->string('redeemed_ip', 45)->nullable();
            $table->timestamp('revoked_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'supplier_id']);
            $table->index('portal_access_token_id');
        });

        Schema::create('sp_activity_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id')->nullable();
            $table->uuid('portal_access_token_id')->nullable();
            $table->string('actor_type', 10)->default('supplier');
            $table->uuid('actor_id')->nullable();
            $table->string('action', 60);
            $table->string('subject_type', 40)->nullable();
            $table->uuid('subject_id')->nullable();
            $table->string('ip_address', 45)->nullable();
            $table->text('user_agent')->nullable();
            $table->json('payload_before')->nullable();
            $table->json('payload_after')->nullable();
            $table->json('diff')->nullable();
            $table->timestamp('created_at');

            $table->index(['tenant_id', 'supplier_id', 'created_at']);
            $table->index(['tenant_id', 'action']);
            $table->index(['subject_type', 'subject_id']);
        });

        Schema::create('sp_po_amendments', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->uuid('purchase_order_id');
            $table->string('status', 20)->default('pending');
            $table->string('reason', 60);
            $table->text('supplier_note')->nullable();
            $table->date('proposed_delivery_date')->nullable();
            $table->text('price_adjustment_note')->nullable();
            $table->timestamp('requested_at');
            $table->uuid('decided_by')->nullable();
            $table->timestamp('decided_at')->nullable();
            $table->text('decision_note')->nullable();
            $table->uuid('confirmation_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'supplier_id']);
            $table->index('purchase_order_id');
        });

        Schema::create('sp_po_amendment_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('amendment_id')->constrained('sp_po_amendments')->cascadeOnDelete();
            $table->uuid('purchase_order_line_id');
            $table->decimal('proposed_quantity', 18, 4)->nullable();
            $table->decimal('proposed_unit_price', 18, 4)->nullable();
            $table->date('proposed_delivery_date')->nullable();
            $table->text('note')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index('amendment_id');
        });

        Schema::create('sp_asns', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->string('asn_number', 40);
            $table->string('status', 20)->default('draft');
            $table->string('carrier_name', 150)->nullable();
            $table->string('tracking_number', 100)->nullable();
            $table->string('waybill_number', 100)->nullable();
            $table->date('shipped_at')->nullable();
            $table->date('estimated_arrival_date')->nullable();
            $table->unsignedInteger('package_count')->nullable();
            $table->decimal('gross_weight_kg', 12, 3)->nullable();
            $table->decimal('net_weight_kg', 12, 3)->nullable();
            $table->decimal('volume_m3', 12, 4)->nullable();
            $table->decimal('length_cm', 10, 2)->nullable();
            $table->decimal('width_cm', 10, 2)->nullable();
            $table->decimal('height_cm', 10, 2)->nullable();
            $table->text('notes')->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->timestamp('received_at')->nullable();
            $table->uuid('received_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'asn_number']);
            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'supplier_id']);
        });

        Schema::create('sp_asn_orders', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('asn_id')->constrained('sp_asns')->cascadeOnDelete();
            $table->uuid('purchase_order_id');
            $table->uuid('purchase_receipt_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index('asn_id');
            $table->index('purchase_order_id');
        });

        Schema::create('sp_asn_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('asn_id')->constrained('sp_asns')->cascadeOnDelete();
            $table->uuid('purchase_order_id');
            $table->uuid('purchase_order_line_id');
            $table->decimal('quantity_shipped', 18, 4);
            $table->string('batch_number', 100)->nullable();
            $table->date('expiry_date')->nullable();
            $table->string('package_reference', 100)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index('asn_id');
            $table->index('purchase_order_line_id');
        });

        Schema::create('sp_profile_changes', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->json('current_values');
            $table->json('requested_values');
            $table->text('reason')->nullable();
            $table->string('status', 20)->default('pending');
            $table->uuid('decided_by')->nullable();
            $table->timestamp('decided_at')->nullable();
            $table->text('decision_note')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'supplier_id']);
        });

        Schema::create('sp_invoice_submissions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->uuid('passive_invoice_id');
            $table->uuid('purchase_order_id')->nullable();
            $table->uuid('asn_id')->nullable();
            $table->string('format', 10);
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique('passive_invoice_id');
            $table->index(['tenant_id', 'supplier_id']);
        });

        Schema::create('sp_attachments', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->string('owner_type', 30);
            $table->uuid('owner_id');
            $table->string('file_name', 255);
            $table->string('mime_type', 120);
            $table->unsignedBigInteger('size_bytes');
            $table->string('disk', 50)->default('local');
            $table->string('path', 500);
            $table->string('sha256', 64);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['owner_type', 'owner_id']);
            $table->index(['tenant_id', 'supplier_id']);
        });

        if (Schema::hasTable('procurement_supplier_quote_lines') && ! Schema::hasColumn('procurement_supplier_quote_lines', 'minimum_order_quantity')) {
            Schema::table('procurement_supplier_quote_lines', function (Blueprint $table): void {
                $table->decimal('minimum_order_quantity', 18, 4)->nullable();
            });
        }
    }

    public function down(): void
    {
        if (Schema::hasColumn('procurement_supplier_quote_lines', 'minimum_order_quantity')) {
            Schema::table('procurement_supplier_quote_lines', function (Blueprint $table): void {
                $table->dropColumn('minimum_order_quantity');
            });
        }

        foreach (['sp_attachments', 'sp_invoice_submissions', 'sp_profile_changes', 'sp_asn_lines', 'sp_asn_orders', 'sp_asns', 'sp_po_amendment_lines', 'sp_po_amendments', 'sp_activity_logs', 'sp_magic_links'] as $name) {
            Schema::dropIfExists($name);
        }
    }
};
