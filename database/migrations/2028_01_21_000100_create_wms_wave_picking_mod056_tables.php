<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Module 056: wave and batch picking optimization. Walk geometry on bins, wave consolidation rules, picking waves with
 * their orders, carts and compartments, pick tasks with routed lines and allocations, packing stations and sessions,
 * parcels and their items. New tables and nullable/defaulted columns only; business rules (states, quantities) live in
 * the application, so the migration runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('warehouse_bins', function (Blueprint $table): void {
            if (! Schema::hasColumn('warehouse_bins', 'aisle_code')) {
                $table->string('aisle_code', 30)->nullable();
            }
            if (! Schema::hasColumn('warehouse_bins', 'bay_number')) {
                $table->integer('bay_number')->nullable();
            }
            if (! Schema::hasColumn('warehouse_bins', 'level_number')) {
                $table->integer('level_number')->nullable();
            }
            if (! Schema::hasColumn('warehouse_bins', 'walk_sequence')) {
                $table->integer('walk_sequence')->nullable();
            }
            if (! Schema::hasColumn('warehouse_bins', 'is_pickable')) {
                $table->boolean('is_pickable')->default(true);
            }
        });

        Schema::create('picking_wave_rules', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->string('name', 120);
            $table->string('code', 40);
            $table->boolean('is_active')->default(true);
            $table->integer('priority')->default(100);
            $table->json('carrier_ids')->nullable();
            $table->time('cutoff_time')->nullable();
            $table->string('delivery_priority', 20)->default('all');
            $table->string('shipping_zone', 60)->nullable();
            $table->json('country_codes')->nullable();
            $table->json('postal_code_prefixes')->nullable();
            $table->boolean('single_line_only')->default(false);
            $table->integer('max_orders_per_wave')->nullable();
            $table->integer('max_lines_per_wave')->nullable();
            $table->decimal('max_total_weight_kg', 12, 3)->nullable();
            $table->string('default_picking_strategy', 20)->default('wave');
            $table->boolean('auto_release')->default(false);
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'warehouse_id', 'is_active']);
            $table->index(['tenant_id', 'code']);
        });

        Schema::create('picking_carts', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('barcode', 80);
            $table->integer('slot_count');
            $table->string('status', 20)->default('available');
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'warehouse_id', 'status']);
            $table->index(['tenant_id', 'barcode']);
        });

        Schema::create('picking_waves', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->string('wave_number', 40);
            $table->foreignUuid('rule_id')->nullable()->constrained('picking_wave_rules')->nullOnDelete();
            $table->string('strategy', 20)->default('wave');
            $table->string('status', 30)->default('draft');
            $table->uuid('carrier_id')->nullable();
            $table->foreignUuid('cart_id')->nullable()->constrained('picking_carts')->nullOnDelete();
            $table->uuid('staging_bin_id')->nullable();
            $table->dateTime('cutoff_at')->nullable();
            $table->dateTime('planned_start_at')->nullable();
            $table->dateTime('released_at')->nullable();
            $table->dateTime('started_at')->nullable();
            $table->dateTime('completed_at')->nullable();
            $table->integer('total_orders')->default(0);
            $table->integer('total_lines')->default(0);
            $table->decimal('total_units', 14, 4)->default(0);
            $table->decimal('total_weight_kg', 14, 3)->default(0);
            $table->decimal('estimated_walk_distance_meters', 12, 2)->default(0);
            $table->decimal('baseline_walk_distance_meters', 12, 2)->default(0);
            $table->decimal('distance_saved_percent', 6, 2)->default(0);
            $table->uuid('assigned_user_id')->nullable();
            $table->uuid('created_by')->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'warehouse_id', 'status']);
            $table->index(['tenant_id', 'wave_number']);
            $table->index(['tenant_id', 'assigned_user_id', 'status']);
        });

        Schema::create('picking_cart_slots', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('picking_cart_id')->constrained('picking_carts')->cascadeOnDelete();
            $table->integer('slot_number');
            $table->string('slot_code', 60);
            $table->string('barcode', 100);
            $table->uuid('current_wave_order_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['picking_cart_id', 'slot_number']);
            $table->index(['tenant_id', 'barcode']);
        });

        Schema::create('picking_wave_orders', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('picking_wave_id')->constrained('picking_waves')->cascadeOnDelete();
            $table->foreignUuid('sales_order_id')->constrained('sales_orders')->cascadeOnDelete();
            $table->integer('sequence_no')->default(1);
            $table->string('tote_barcode', 100)->nullable();
            $table->string('cart_slot_code', 60)->nullable();
            $table->foreignUuid('picking_cart_slot_id')->nullable()->constrained('picking_cart_slots')->nullOnDelete();
            $table->string('status', 20)->default('pending');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['picking_wave_id', 'sales_order_id']);
            $table->index(['tenant_id', 'sales_order_id', 'status']);
            $table->index(['tenant_id', 'tote_barcode']);
        });

        Schema::create('picking_tasks', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('picking_wave_id')->constrained('picking_waves')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->uuid('zone_id')->nullable();
            $table->integer('handoff_sequence')->default(1);
            $table->uuid('assigned_user_id')->nullable();
            $table->string('status', 20)->default('pending');
            $table->integer('total_lines')->default(0);
            $table->decimal('estimated_walk_distance_meters', 12, 2)->default(0);
            $table->dateTime('started_at')->nullable();
            $table->dateTime('completed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'picking_wave_id', 'handoff_sequence']);
            $table->index(['tenant_id', 'assigned_user_id', 'status']);
        });

        Schema::create('picking_task_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('picking_task_id')->constrained('picking_tasks')->cascadeOnDelete();
            $table->foreignUuid('picking_wave_id')->constrained('picking_waves')->cascadeOnDelete();
            $table->uuid('sales_order_id')->nullable();
            $table->uuid('sales_order_item_id')->nullable();
            $table->uuid('product_id')->nullable();
            $table->uuid('stock_item_id')->nullable();
            $table->uuid('variant_id')->nullable();
            $table->uuid('lot_id')->nullable();
            $table->string('serial_number', 120)->nullable();
            $table->uuid('source_location_id')->nullable();
            $table->uuid('target_cart_slot_id')->nullable();
            $table->integer('route_sequence')->default(0);
            $table->decimal('step_distance_meters', 12, 2)->default(0);
            $table->decimal('quantity_requested', 14, 4);
            $table->decimal('quantity_picked', 14, 4)->default(0);
            $table->decimal('quantity_short', 14, 4)->default(0);
            $table->string('short_reason', 30)->nullable();
            $table->string('status', 20)->default('pending');
            $table->uuid('picked_by_user_id')->nullable();
            $table->dateTime('picked_at')->nullable();
            $table->string('adjustment_reference', 60)->nullable();
            $table->string('stock_movement_id', 64)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'picking_task_id', 'route_sequence']);
            $table->index(['tenant_id', 'picking_wave_id', 'status']);
            $table->index(['tenant_id', 'sales_order_id']);
        });

        Schema::create('picking_task_line_allocations', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('picking_task_line_id')->constrained('picking_task_lines')->cascadeOnDelete();
            $table->uuid('sales_order_id');
            $table->uuid('sales_order_line_id');
            $table->uuid('picking_wave_order_id')->nullable();
            $table->uuid('target_cart_slot_id')->nullable();
            $table->decimal('quantity', 14, 4);
            $table->decimal('quantity_picked', 14, 4)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'picking_task_line_id']);
            $table->index(['tenant_id', 'sales_order_id']);
        });

        Schema::create('packing_stations', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('name', 120);
            $table->string('scale_mode', 20)->default('manual');
            $table->string('scale_endpoint', 255)->nullable();
            $table->decimal('last_scale_weight_kg', 10, 3)->nullable();
            $table->dateTime('last_scale_at')->nullable();
            $table->string('label_printer_name', 120)->nullable();
            $table->string('doc_printer_name', 120)->nullable();
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'warehouse_id', 'is_active']);
            $table->index(['tenant_id', 'code']);
        });

        Schema::create('packing_sessions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('picking_wave_id')->nullable()->constrained('picking_waves')->nullOnDelete();
            $table->foreignUuid('sales_order_id')->constrained('sales_orders')->cascadeOnDelete();
            $table->foreignUuid('packing_station_id')->constrained('packing_stations')->cascadeOnDelete();
            $table->uuid('operator_user_id')->nullable();
            $table->string('status', 20)->default('open');
            $table->uuid('delivery_note_id')->nullable();
            $table->string('delivery_note_number', 60)->nullable();
            $table->longText('packing_list_payload')->nullable();
            $table->dateTime('started_at')->nullable();
            $table->dateTime('closed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'sales_order_id', 'status']);
            $table->index(['tenant_id', 'picking_wave_id']);
        });

        Schema::create('shipment_parcels', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('packing_session_id')->constrained('packing_sessions')->cascadeOnDelete();
            $table->uuid('sales_order_id');
            $table->uuid('delivery_note_id')->nullable();
            $table->integer('parcel_number');
            $table->string('sscc_code', 40)->nullable();
            $table->string('tracking_number', 80)->nullable();
            $table->string('packaging_type_code', 30)->nullable();
            $table->decimal('length_cm', 8, 2)->nullable();
            $table->decimal('width_cm', 8, 2)->nullable();
            $table->decimal('height_cm', 8, 2)->nullable();
            $table->decimal('theoretical_weight_kg', 10, 3)->default(0);
            $table->decimal('actual_weight_kg', 10, 3)->nullable();
            $table->string('weight_source', 20)->default('theoretical');
            $table->string('carrier_label_format', 10)->nullable();
            $table->longText('carrier_label_payload')->nullable();
            $table->string('status', 20)->default('open');
            $table->dateTime('packed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['packing_session_id', 'parcel_number']);
            $table->index(['tenant_id', 'sales_order_id']);
            $table->index(['tenant_id', 'sscc_code']);
        });

        Schema::create('shipment_parcel_items', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('shipment_parcel_id')->constrained('shipment_parcels')->cascadeOnDelete();
            $table->uuid('sales_order_line_id');
            $table->uuid('product_id')->nullable();
            $table->uuid('lot_id')->nullable();
            $table->decimal('quantity', 14, 4);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'shipment_parcel_id']);
            $table->index(['tenant_id', 'sales_order_line_id']);
        });
    }

    public function down(): void
    {
        foreach ([
            'shipment_parcel_items', 'shipment_parcels', 'packing_sessions', 'packing_stations',
            'picking_task_line_allocations', 'picking_task_lines', 'picking_tasks', 'picking_wave_orders',
            'picking_cart_slots', 'picking_waves', 'picking_carts', 'picking_wave_rules',
        ] as $table) {
            Schema::dropIfExists($table);
        }

        Schema::table('warehouse_bins', function (Blueprint $table): void {
            $table->dropColumn(['aisle_code', 'bay_number', 'level_number', 'walk_sequence', 'is_pickable']);
        });
    }
};
