<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Epic #153 (Inventory & WMS):
 *  - inventory_period_closings / inventory_period_closing_lines: the monthly closing of a warehouse (valuation per item
 *    frozen at the period end, reconciled with the general ledger, backdated movements refused afterwards);
 *  - sales_order_auto_reservations: what the automatic reservation on sales order approval did, one row per order
 *    (idempotency key and shortfall record).
 * Plain uuid columns and indexes only, so the tables behave the same on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('inventory_period_closings')) {
            Schema::create('inventory_period_closings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('company_id')->nullable()->index();
                $table->uuid('warehouse_id');
                $table->string('period', 7); // YYYY-MM
                $table->date('period_start');
                $table->date('period_end');
                $table->string('status', 20)->default('closed'); // closed, reopened
                $table->string('accounting_standard', 20)->default('generic'); // kmu (CH), oic (IT), generic
                $table->integer('items_count')->default(0);
                $table->decimal('total_quantity', 18, 4)->default(0);
                $table->decimal('total_valuation', 16, 2)->default(0);
                $table->decimal('gl_inventory_balance', 16, 2)->nullable();
                $table->decimal('gl_adjustment', 16, 2)->default(0);
                $table->uuid('journal_entry_id')->nullable();
                $table->integer('version')->default(1);
                $table->uuid('closed_by')->nullable();
                $table->timestamp('closed_at')->nullable();
                $table->uuid('reopened_by')->nullable();
                $table->timestamp('reopened_at')->nullable();
                $table->text('reopen_reason')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'warehouse_id', 'period'], 'uq_inv_period_closing');
                $table->index(['tenant_id', 'warehouse_id', 'status', 'period_end'], 'idx_inv_period_closing_guard');
            });
        }

        if (! Schema::hasTable('inventory_period_closing_lines')) {
            Schema::create('inventory_period_closing_lines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('inventory_period_closing_id')->index();
                $table->uuid('stock_item_id');
                $table->uuid('snapshot_id')->nullable();
                $table->string('valuation_method', 30);
                $table->decimal('quantity_on_hand', 18, 4)->default(0);
                $table->decimal('unit_cost', 18, 4)->default(0);
                $table->decimal('total_valuation', 16, 2)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['inventory_period_closing_id', 'stock_item_id'], 'uq_inv_closing_line_item');
            });
        }

        if (! Schema::hasTable('sales_order_auto_reservations')) {
            Schema::create('sales_order_auto_reservations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('sales_order_id');
                $table->uuid('warehouse_id')->nullable();
                // pending, reserved, partial, none, not_required, no_warehouse, skipped, failed
                $table->string('status', 20)->default('pending');
                $table->integer('reserved_lines')->default(0);
                $table->integer('short_lines')->default(0);
                $table->decimal('short_quantity', 18, 4)->default(0);
                $table->json('lines')->nullable();
                $table->text('failure_reason')->nullable();
                $table->string('event_id', 64)->nullable();
                $table->integer('attempts')->default(0);
                $table->timestamp('processed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'sales_order_id'], 'uq_so_auto_reservation_order');
                $table->index(['tenant_id', 'status'], 'idx_so_auto_reservation_status');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('sales_order_auto_reservations');
        Schema::dropIfExists('inventory_period_closing_lines');
        Schema::dropIfExists('inventory_period_closings');
    }
};
