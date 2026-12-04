<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 050 — self-service supplier portal, on top of the order collaboration (confirmation, change proposals, ASN) and
 * qualification tables: scoped magic links, the supplier activity log, profile change requests, invoice submissions and
 * portal attachments.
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
            $table->uuid('asn_id')->nullable(); // sp_asns of the order collaboration module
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

        foreach (['sp_attachments', 'sp_invoice_submissions', 'sp_profile_changes', 'sp_activity_logs', 'sp_magic_links'] as $name) {
            Schema::dropIfExists($name);
        }
    }
};
