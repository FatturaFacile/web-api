<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Epic 153 (Inventory and WMS): automatic cartonization and multi-order pallet consolidation. The carton-type master of the
 * packing workbench, the logistic profile of a stock item (dimensions and stackability, which the catalogue does not carry),
 * and the pallets built from the closed parcels of several orders with the parcels they hold. New tables only; states and
 * limits are validated by the application, so the migration runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('wms_carton_types')) {
            Schema::create('wms_carton_types', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('code', 30);
                $table->string('name', 120);
                $table->decimal('length_cm', 8, 2);
                $table->decimal('width_cm', 8, 2);
                $table->decimal('height_cm', 8, 2);
                $table->decimal('tare_weight_kg', 10, 3)->default(0);
                $table->decimal('max_weight_kg', 10, 3)->nullable();
                $table->decimal('unit_cost', 12, 4)->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'code']);
                $table->index(['tenant_id', 'is_active']);
            });
        }

        if (! Schema::hasTable('wms_item_logistics_profiles')) {
            Schema::create('wms_item_logistics_profiles', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('stock_item_id')->constrained('stock_items')->cascadeOnDelete();
                $table->decimal('length_cm', 8, 2)->nullable();
                $table->decimal('width_cm', 8, 2)->nullable();
                $table->decimal('height_cm', 8, 2)->nullable();
                $table->boolean('is_stackable')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'stock_item_id']);
            });
        }

        if (! Schema::hasTable('wms_pallet_builds')) {
            Schema::create('wms_pallet_builds', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
                $table->uuid('load_unit_id');
                $table->string('destination_key', 190);
                $table->string('destination_country', 2)->nullable();
                $table->string('destination_postal_code', 20)->nullable();
                $table->string('carrier', 120)->nullable();
                $table->integer('parcels_count')->default(0);
                $table->integer('orders_count')->default(0);
                $table->decimal('parcels_weight_kg', 12, 3)->default(0);
                $table->decimal('gross_weight_kg', 12, 3)->default(0);
                $table->decimal('volume_m3', 12, 5)->default(0);
                $table->decimal('stack_height_cm', 8, 2)->default(0);
                $table->string('status', 20)->default('built');
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'warehouse_id', 'status']);
                $table->index(['tenant_id', 'load_unit_id']);
                $table->index(['tenant_id', 'destination_key']);
            });
        }

        if (! Schema::hasTable('wms_pallet_build_parcels')) {
            Schema::create('wms_pallet_build_parcels', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('pallet_build_id')->constrained('wms_pallet_builds')->cascadeOnDelete();
                $table->foreignUuid('shipment_parcel_id')->constrained('shipment_parcels')->cascadeOnDelete();
                $table->uuid('sales_order_id');
                $table->integer('layer_number')->default(1);
                $table->integer('position')->default(1);
                $table->decimal('weight_kg', 10, 3)->default(0);
                $table->decimal('volume_m3', 12, 5)->default(0);
                $table->boolean('is_stackable')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'pallet_build_id']);
                $table->index(['tenant_id', 'shipment_parcel_id']);
                $table->index(['tenant_id', 'sales_order_id']);
            });
        }
    }

    public function down(): void
    {
        foreach (['wms_pallet_build_parcels', 'wms_pallet_builds', 'wms_item_logistics_profiles', 'wms_carton_types'] as $table) {
            Schema::dropIfExists($table);
        }
    }
};
