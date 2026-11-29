<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Enterprise WMS (issue 154): physical limits and velocity class on bins, load units (LPN / SSCC-18) with nesting and
 * their content, carrier service levels with rate cards, outbound shipments built from load units and the end-of-day
 * carrier manifests. New tables and nullable/defaulted columns only; states live in the application, so the migration
 * runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('warehouse_bins', function (Blueprint $table): void {
            if (! Schema::hasColumn('warehouse_bins', 'storage_type')) {
                $table->string('storage_type', 30)->default('pallet_rack');
            }
            if (! Schema::hasColumn('warehouse_bins', 'min_temp_c')) {
                $table->decimal('min_temp_c', 5, 1)->nullable();
            }
            if (! Schema::hasColumn('warehouse_bins', 'max_temp_c')) {
                $table->decimal('max_temp_c', 5, 1)->nullable();
            }
            if (! Schema::hasColumn('warehouse_bins', 'is_hazmat_allowed')) {
                $table->boolean('is_hazmat_allowed')->default(false);
            }
            if (! Schema::hasColumn('warehouse_bins', 'abc_velocity_class')) {
                $table->string('abc_velocity_class', 1)->nullable();
            }
            if (! Schema::hasColumn('warehouse_bins', 'max_handling_units')) {
                $table->integer('max_handling_units')->nullable();
            }
        });

        Schema::create('wms_load_units', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->foreignUuid('bin_id')->nullable()->constrained('warehouse_bins')->nullOnDelete();
            $table->uuid('parent_load_unit_id')->nullable();
            $table->string('lpn', 40);
            $table->string('sscc', 18)->nullable();
            $table->string('container_type', 30)->default('euro_pallet');
            $table->string('status', 20)->default('created');
            $table->decimal('tare_weight_kg', 10, 3)->default(0);
            $table->decimal('max_weight_kg', 10, 3)->nullable();
            $table->decimal('length_cm', 8, 2)->nullable();
            $table->decimal('width_cm', 8, 2)->nullable();
            $table->decimal('height_cm', 8, 2)->nullable();
            $table->string('seal_number', 60)->nullable();
            $table->boolean('is_hazmat')->default(false);
            $table->text('notes')->nullable();
            $table->timestamp('sealed_at')->nullable();
            $table->timestamp('shipped_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'lpn']);
            $table->unique(['tenant_id', 'sscc']);
            $table->index(['tenant_id', 'warehouse_id', 'status']);
            $table->index(['tenant_id', 'bin_id']);
            $table->index(['tenant_id', 'parent_load_unit_id']);
        });

        Schema::create('wms_load_unit_items', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('load_unit_id')->constrained('wms_load_units')->cascadeOnDelete();
            $table->foreignUuid('stock_item_id')->constrained('stock_items')->cascadeOnDelete();
            $table->foreignUuid('lot_id')->nullable()->constrained('stock_lots')->nullOnDelete();
            $table->decimal('quantity', 18, 4);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'load_unit_id']);
            $table->index(['tenant_id', 'stock_item_id']);
        });

        Schema::create('wms_carrier_services', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('shipping_carrier_id')->constrained('shipping_carriers')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('name', 120);
            $table->time('cutoff_time')->nullable();
            $table->unsignedInteger('volumetric_divisor')->default(5000);
            $table->decimal('max_weight_kg', 10, 3)->nullable();
            $table->unsignedInteger('transit_days')->nullable();
            $table->string('tracking_url_template', 255)->nullable();
            $table->string('currency', 3)->default('CHF');
            $table->json('rate_card')->nullable();
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'shipping_carrier_id']);
        });

        Schema::create('wms_carrier_manifests', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->foreignUuid('shipping_carrier_id')->constrained('shipping_carriers')->cascadeOnDelete();
            $table->string('manifest_number', 40);
            $table->date('manifest_date');
            $table->string('status', 20)->default('open');
            $table->unsignedInteger('shipments_count')->default(0);
            $table->unsignedInteger('parcels_count')->default(0);
            $table->decimal('total_weight_kg', 12, 3)->default(0);
            $table->timestamp('closed_at')->nullable();
            $table->uuid('closed_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'manifest_number']);
            $table->index(['tenant_id', 'warehouse_id', 'shipping_carrier_id', 'manifest_date']);
        });

        Schema::create('wms_shipments', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->foreignUuid('carrier_service_id')->constrained('wms_carrier_services')->cascadeOnDelete();
            $table->foreignUuid('dock_door_id')->nullable()->constrained('wms_dock_doors')->nullOnDelete();
            $table->foreignUuid('manifest_id')->nullable()->constrained('wms_carrier_manifests')->nullOnDelete();
            $table->uuid('picking_wave_id')->nullable();
            $table->string('shipment_number', 40);
            $table->string('status', 20)->default('draft');
            $table->json('recipient')->nullable();
            $table->string('destination_country', 2)->nullable();
            $table->string('rate_zone', 40)->nullable();
            $table->string('tracking_number', 80)->nullable();
            $table->unsignedInteger('parcels_count')->default(0);
            $table->unsignedInteger('pallets_count')->default(0);
            $table->decimal('gross_weight_kg', 12, 3)->default(0);
            $table->decimal('volumetric_weight_kg', 12, 3)->default(0);
            $table->decimal('chargeable_weight_kg', 12, 3)->default(0);
            $table->decimal('estimated_cost', 12, 2)->nullable();
            $table->json('waybill_data')->nullable();
            $table->text('label_content')->nullable();
            $table->timestamp('planned_at')->nullable();
            $table->timestamp('dispatched_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'shipment_number']);
            $table->index(['tenant_id', 'warehouse_id', 'status']);
            $table->index(['tenant_id', 'manifest_id']);
        });

        Schema::create('wms_shipment_load_units', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('shipment_id')->constrained('wms_shipments')->cascadeOnDelete();
            $table->foreignUuid('load_unit_id')->constrained('wms_load_units')->cascadeOnDelete();
            $table->decimal('weight_kg', 12, 3)->default(0);
            $table->decimal('volumetric_weight_kg', 12, 3)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'shipment_id']);
            $table->index(['tenant_id', 'load_unit_id']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('wms_shipment_load_units');
        Schema::dropIfExists('wms_shipments');
        Schema::dropIfExists('wms_carrier_manifests');
        Schema::dropIfExists('wms_carrier_services');
        Schema::dropIfExists('wms_load_unit_items');
        Schema::dropIfExists('wms_load_units');

        Schema::table('warehouse_bins', function (Blueprint $table): void {
            $table->dropColumn(['storage_type', 'min_temp_c', 'max_temp_c', 'is_hazmat_allowed', 'abc_velocity_class', 'max_handling_units']);
        });
    }
};
