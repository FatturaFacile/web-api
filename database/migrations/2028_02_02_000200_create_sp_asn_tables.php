<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Advance shipping notices (ASN) of the supplier portal: the header with the supplier delivery note, the lines against
     * the purchase order lines (lot, production and expiry dates), and the logistic units (pallets, boxes) identified by
     * their GS1 SSCC, with the quantity of each line packed in them. Orders and order lines are referenced by id. The
     * statuses are validated by the application so the schema runs on SQLite and PostgreSQL alike.
     */
    public function up(): void
    {
        Schema::create('sp_asns', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->uuid('purchase_order_id');
            $table->string('asn_number', 40);
            $table->string('supplier_ddt_number', 60);
            $table->date('supplier_ddt_date')->nullable();
            $table->date('ship_date');
            $table->date('expected_arrival_date')->nullable();
            $table->string('carrier_name', 150)->nullable();
            $table->string('tracking_number', 100)->nullable();
            $table->unsignedInteger('packages_count')->nullable();
            $table->decimal('gross_weight_kg', 12, 3)->nullable();
            $table->string('status', 20)->default('DRAFT');
            $table->text('notes')->nullable();
            $table->uuid('created_by_user_id')->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->timestamp('receiving_started_at')->nullable();
            $table->timestamp('received_at')->nullable();
            $table->timestamp('cancelled_at')->nullable();
            $table->text('cancel_reason')->nullable();
            $table->uuid('last_purchase_receipt_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'asn_number']);
            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'supplier_id', 'status']);
            $table->index(['tenant_id', 'purchase_order_id']);
            $table->index(['tenant_id', 'supplier_ddt_number']);
        });

        Schema::create('sp_asn_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('asn_id')->constrained('sp_asns')->cascadeOnDelete();
            $table->unsignedInteger('line_number');
            $table->uuid('purchase_order_line_id');
            $table->uuid('stock_item_id')->nullable();
            $table->string('item_sku', 80)->nullable();
            $table->string('description', 500)->nullable();
            $table->string('uom', 20)->nullable();
            $table->decimal('quantity_shipped', 18, 4);
            $table->decimal('quantity_received', 18, 4)->default(0);
            $table->string('supplier_lot_number', 100)->nullable();
            $table->date('production_date')->nullable();
            $table->date('lot_expiry_date')->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'asn_id']);
            $table->index(['tenant_id', 'purchase_order_line_id']);
        });

        Schema::create('sp_asn_logistic_units', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('asn_id')->constrained('sp_asns')->cascadeOnDelete();
            $table->string('sscc', 18);
            $table->string('unit_type', 20)->default('pallet');
            $table->decimal('gross_weight_kg', 12, 3)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'sscc']);
            $table->index(['tenant_id', 'asn_id']);
        });

        Schema::create('sp_asn_logistic_unit_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('logistic_unit_id')->constrained('sp_asn_logistic_units')->cascadeOnDelete();
            $table->foreignUuid('asn_line_id')->constrained('sp_asn_lines')->cascadeOnDelete();
            $table->decimal('quantity', 18, 4);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'logistic_unit_id']);
            $table->index(['tenant_id', 'asn_line_id']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('sp_asn_logistic_unit_lines');
        Schema::dropIfExists('sp_asn_logistic_units');
        Schema::dropIfExists('sp_asn_lines');
        Schema::dropIfExists('sp_asns');
    }
};
