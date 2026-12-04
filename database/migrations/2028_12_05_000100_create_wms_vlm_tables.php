<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Epic 153 (Inventory and WMS) - vertical lift modules (Modula, Kardex, Haenel): the registered lifts with their gateway endpoint
 * and the tray requests (pick, put-away, inventory) sent to them, linked to the pick task lines they serve. Tenant isolation is
 * enforced by the BelongsToTenant global scope. Dialect-agnostic: runs identically on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('wms_vlm_devices')) {
            Schema::create('wms_vlm_devices', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
                $table->foreignUuid('warehouse_zone_id')->nullable()->constrained('warehouse_zones')->nullOnDelete();
                $table->string('code', 40);
                $table->string('name', 120);
                $table->string('vendor', 20);
                $table->string('endpoint_url', 255)->nullable();
                $table->text('auth_token')->nullable();
                $table->text('callback_secret')->nullable();
                $table->string('status', 20)->default('offline');
                $table->boolean('is_active')->default(true);
                $table->json('settings')->nullable();
                $table->dateTime('last_seen_at')->nullable();
                $table->text('last_error')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'warehouse_id', 'code']);
                $table->index(['tenant_id', 'warehouse_zone_id', 'is_active']);
            });
        }

        if (! Schema::hasTable('wms_vlm_requests')) {
            Schema::create('wms_vlm_requests', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('vlm_device_id')->constrained('wms_vlm_devices')->cascadeOnDelete();
                $table->string('correlation_id', 36);
                $table->string('request_type', 20);
                $table->string('status', 20)->default('queued');
                $table->string('tray_code', 60);
                $table->unsignedSmallInteger('bay')->default(1);
                $table->string('position_code', 60)->nullable();
                $table->uuid('stock_item_id')->nullable();
                $table->uuid('lot_id')->nullable();
                $table->decimal('quantity', 14, 4)->nullable();
                $table->decimal('quantity_confirmed', 14, 4)->nullable();
                $table->uuid('picking_task_id')->nullable();
                $table->uuid('picking_task_line_id')->nullable();
                $table->string('external_reference', 120)->nullable();
                $table->json('payload')->nullable();
                $table->json('response')->nullable();
                $table->unsignedSmallInteger('attempts')->default(0);
                $table->text('error_message')->nullable();
                $table->uuid('requested_by')->nullable();
                $table->dateTime('dispatched_at')->nullable();
                $table->dateTime('completed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique('correlation_id');
                $table->index(['tenant_id', 'vlm_device_id', 'status']);
                $table->index(['tenant_id', 'picking_task_id']);
                $table->index(['tenant_id', 'picking_task_line_id', 'status']);
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('wms_vlm_requests');
        Schema::dropIfExists('wms_vlm_devices');
    }
};
