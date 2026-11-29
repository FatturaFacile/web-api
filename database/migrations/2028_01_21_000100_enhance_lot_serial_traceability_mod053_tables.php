<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasTable('stock_lots')) {
            Schema::table('stock_lots', function (Blueprint $table): void {
                if (! Schema::hasColumn('stock_lots', 'product_id')) {
                    $table->uuid('product_id')->nullable()->after('stock_item_id');
                    $table->index('product_id', 'stock_lots_product_id_idx');
                }
                if (! Schema::hasColumn('stock_lots', 'production_date')) {
                    $table->date('production_date')->nullable()->after('manufacturing_date');
                }
                if (! Schema::hasColumn('stock_lots', 'coa_document_path')) {
                    $table->string('coa_document_path', 500)->nullable()->after('certification_date');
                }
                if (! Schema::hasColumn('stock_lots', 'coa_reference')) {
                    $table->string('coa_reference', 150)->nullable()->after('coa_document_path');
                }
                if (! Schema::hasColumn('stock_lots', 'coa_original_name')) {
                    $table->string('coa_original_name', 255)->nullable()->after('coa_reference');
                }
                if (! Schema::hasColumn('stock_lots', 'coa_mime_type')) {
                    $table->string('coa_mime_type', 100)->nullable()->after('coa_original_name');
                }
                if (! Schema::hasColumn('stock_lots', 'coa_size')) {
                    $table->unsignedBigInteger('coa_size')->nullable()->after('coa_mime_type');
                }
                if (! Schema::hasColumn('stock_lots', 'coa_disk')) {
                    $table->string('coa_disk', 50)->nullable()->after('coa_size');
                }
                if (! Schema::hasColumn('stock_lots', 'compliance_status')) {
                    $table->string('compliance_status', 30)->default('released')->after('is_quarantined');
                    $table->index(['tenant_id', 'compliance_status'], 'stock_lots_tenant_compliance_idx');
                }
                if (! Schema::hasColumn('stock_lots', 'block_reason')) {
                    $table->text('block_reason')->nullable()->after('compliance_status');
                }
                if (! Schema::hasColumn('stock_lots', 'blocked_at')) {
                    $table->timestamp('blocked_at')->nullable()->after('block_reason');
                }
                if (! Schema::hasColumn('stock_lots', 'blocked_by')) {
                    $table->uuid('blocked_by')->nullable()->after('blocked_at');
                }
                if (! Schema::hasColumn('stock_lots', 'notes')) {
                    $table->text('notes')->nullable()->after('blocked_by');
                }
            });
        }

        if (Schema::hasTable('stock_serial_numbers')) {
            Schema::table('stock_serial_numbers', function (Blueprint $table): void {
                if (! Schema::hasColumn('stock_serial_numbers', 'product_id')) {
                    $table->uuid('product_id')->nullable()->after('stock_item_id');
                    $table->index('product_id', 'stock_serials_product_id_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'stock_lot_id')) {
                    $table->uuid('stock_lot_id')->nullable()->after('lot_id');
                    $table->index('stock_lot_id', 'stock_serials_stock_lot_id_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'compliance_status')) {
                    $table->string('compliance_status', 30)->default('released')->after('status');
                    $table->index(['tenant_id', 'compliance_status'], 'stock_serials_tenant_compliance_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'block_reason')) {
                    $table->text('block_reason')->nullable()->after('compliance_status');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'blocked_at')) {
                    $table->timestamp('blocked_at')->nullable()->after('block_reason');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'blocked_by')) {
                    $table->uuid('blocked_by')->nullable()->after('blocked_at');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'current_warehouse_id')) {
                    $table->uuid('current_warehouse_id')->nullable()->after('current_warehouse_bin_id');
                    $table->index('current_warehouse_id', 'stock_serials_warehouse_id_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'current_location_id')) {
                    $table->uuid('current_location_id')->nullable()->after('current_warehouse_id');
                    $table->index('current_location_id', 'stock_serials_location_id_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'warranty_months')) {
                    $table->unsignedSmallInteger('warranty_months')->nullable()->default(24)->after('warranty_terms');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'sales_ddt_id')) {
                    $table->uuid('sales_ddt_id')->nullable()->after('contact_id');
                    $table->index('sales_ddt_id', 'stock_serials_sales_ddt_id_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'invoice_id')) {
                    $table->uuid('invoice_id')->nullable()->after('sales_ddt_id');
                    $table->index('invoice_id', 'stock_serials_invoice_id_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'customer_id')) {
                    $table->uuid('customer_id')->nullable()->after('invoice_id');
                    $table->index('customer_id', 'stock_serials_customer_id_idx');
                }
                if (! Schema::hasColumn('stock_serial_numbers', 'notes')) {
                    $table->text('notes')->nullable()->after('customer_id');
                }
            });
        }

        if (! Schema::hasTable('stock_traceability_links')) {
            Schema::create('stock_traceability_links', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('company_id')->nullable()->index();
                $table->string('event_type', 30)->index();
                $table->uuid('parent_lot_id')->nullable()->index();
                $table->uuid('child_lot_id')->nullable()->index();
                $table->uuid('parent_serial_id')->nullable()->index();
                $table->uuid('child_serial_id')->nullable()->index();
                $table->uuid('stock_item_id')->nullable()->index();
                $table->decimal('quantity', 14, 4)->default(0);
                $table->string('uom', 20)->default('PCE');
                $table->uuid('source_warehouse_id')->nullable();
                $table->uuid('source_bin_id')->nullable();
                $table->uuid('destination_warehouse_id')->nullable();
                $table->uuid('destination_bin_id')->nullable();
                $table->string('reference_type', 100)->nullable();
                $table->uuid('reference_id')->nullable();
                $table->string('document_number', 100)->nullable();
                $table->uuid('purchase_order_id')->nullable()->index();
                $table->uuid('goods_receipt_id')->nullable()->index();
                $table->uuid('production_order_id')->nullable()->index();
                $table->uuid('delivery_note_id')->nullable()->index();
                $table->uuid('invoice_id')->nullable()->index();
                $table->uuid('rma_id')->nullable()->index();
                $table->uuid('supplier_id')->nullable()->index();
                $table->uuid('customer_id')->nullable()->index();
                $table->uuid('stock_movement_id')->nullable()->index();
                $table->timestamp('occurred_at')->nullable()->index();
                $table->uuid('actor_user_id')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'parent_lot_id', 'child_lot_id'], 'stl_tenant_parent_child_lot_idx');
                $table->index(['tenant_id', 'parent_serial_id', 'child_serial_id'], 'stl_tenant_parent_child_ser_idx');
                $table->index(['tenant_id', 'event_type'], 'stl_tenant_event_idx');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('stock_traceability_links');
    }
};
