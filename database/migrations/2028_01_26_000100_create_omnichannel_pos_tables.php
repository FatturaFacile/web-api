<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Omnichannel POS (Mod 085): till configuration (warehouse, price list, fiscal printer, payment terminal), idempotent
 * offline sales (client_uuid), gift cards / vouchers / store credit, stock reservations shared by the till and the
 * web shops, and the feed of channel events.
 *
 * Portable on SQLite and PostgreSQL: no engine specific SQL, no foreign keys added to existing tables.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('pos_terminals', function (Blueprint $table): void {
            $table->string('channel', 20)->default('physical');
            $table->string('branch_name', 120)->nullable();
            $table->uuid('warehouse_id')->nullable()->index();
            $table->uuid('price_list_id')->nullable()->index();
            $table->string('fiscal_printer_model', 80)->nullable();
            $table->string('payment_terminal_provider', 60)->nullable();
            $table->json('payment_methods')->nullable();
            $table->boolean('offline_enabled')->default(true);
            $table->string('receipt_prefix', 10)->nullable();
        });

        Schema::table('pos_sales', function (Blueprint $table): void {
            $table->uuid('client_uuid')->nullable();
            $table->string('offline_receipt_number', 50)->nullable();
            $table->timestamp('offline_created_at')->nullable();
            $table->timestamp('synced_at')->nullable();
            $table->string('channel', 20)->default('pos');
            $table->uuid('invoice_id')->nullable()->index();

            $table->unique(['tenant_id', 'client_uuid'], 'pos_sales_tenant_client_uuid_unique');
        });

        Schema::table('retail_returns', function (Blueprint $table): void {
            $table->string('store_credit_code', 40)->nullable();
        });

        Schema::create('retail_gift_cards', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('type', 20); // gift_card, voucher, store_credit
            $table->decimal('initial_amount', 12, 2);
            $table->decimal('balance', 12, 2);
            $table->string('currency', 3)->default('EUR');
            $table->string('status', 20)->default('active'); // active, redeemed, expired, cancelled
            $table->uuid('contact_id')->nullable()->index();
            $table->timestamp('expires_at')->nullable();
            $table->uuid('issued_pos_sale_id')->nullable();
            $table->uuid('source_return_id')->nullable();
            $table->timestamps();

            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'status']);
        });

        Schema::create('retail_gift_card_transactions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('gift_card_id')->constrained('retail_gift_cards')->cascadeOnDelete();
            $table->string('type', 20); // issue, redeem, refund, adjust
            $table->decimal('amount', 12, 2);
            $table->decimal('balance_after', 12, 2);
            $table->uuid('pos_sale_id')->nullable()->index();
            $table->uuid('user_id')->nullable();
            $table->string('note', 190)->nullable();
            $table->timestamps();

            $table->index(['tenant_id', 'gift_card_id']);
        });

        Schema::create('retail_stock_reservations', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('product_id')->index();
            $table->uuid('warehouse_id')->nullable()->index();
            $table->string('channel', 30); // pos, ecommerce, marketplace, ...
            $table->decimal('quantity', 12, 4);
            $table->string('status', 20)->default('active'); // active, committed, released, expired
            $table->string('reference', 120)->nullable();
            $table->timestamp('expires_at')->nullable();
            $table->timestamps();

            $table->index(['tenant_id', 'product_id', 'status']);
            $table->index(['tenant_id', 'reference']);
        });

        Schema::create('retail_channel_events', function (Blueprint $table): void {
            $table->id(); // sequential: the feed is read with a cursor, so the order must be exact
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('type', 40); // pos_sale_completed, session_closed, stock_updated, order_placed
            $table->string('channel', 30);
            $table->json('payload');
            $table->timestamp('occurred_at');
            $table->timestamps();

            $table->index(['tenant_id', 'type']);
            $table->index(['tenant_id', 'occurred_at']);
        });

        Schema::create('retail_sync_conflicts', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('client_uuid');
            $table->uuid('pos_terminal_id')->nullable();
            $table->string('reason', 40); // session_closed, session_not_found, invalid_payload
            $table->string('message', 255)->nullable();
            $table->json('payload');
            $table->string('resolution', 190)->nullable();
            $table->timestamp('resolved_at')->nullable();
            $table->uuid('resolved_by')->nullable();
            $table->timestamps();

            $table->unique(['tenant_id', 'client_uuid']);
            $table->index(['tenant_id', 'resolved_at']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('retail_sync_conflicts');
        Schema::dropIfExists('retail_channel_events');
        Schema::dropIfExists('retail_stock_reservations');
        Schema::dropIfExists('retail_gift_card_transactions');
        Schema::dropIfExists('retail_gift_cards');

        Schema::table('retail_returns', function (Blueprint $table): void {
            $table->dropColumn('store_credit_code');
        });

        Schema::table('pos_sales', function (Blueprint $table): void {
            $table->dropUnique('pos_sales_tenant_client_uuid_unique');
            $table->dropIndex(['invoice_id']);
            $table->dropColumn(['client_uuid', 'offline_receipt_number', 'offline_created_at', 'synced_at', 'channel', 'invoice_id']);
        });

        Schema::table('pos_terminals', function (Blueprint $table): void {
            $table->dropIndex(['warehouse_id']);
            $table->dropIndex(['price_list_id']);
            $table->dropColumn(['channel', 'branch_name', 'warehouse_id', 'price_list_id', 'fiscal_printer_model', 'payment_terminal_provider', 'payment_methods', 'offline_enabled', 'receipt_prefix']);
        });
    }
};
