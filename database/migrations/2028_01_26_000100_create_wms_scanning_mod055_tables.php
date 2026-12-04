<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 055 / issue 342: mobile and handheld scanning. Hardware profiles (Zebra DataWedge, Honeywell, Datalogic, UHF RFID,
 * camera), the registry of devices, the log of every scan with its feedback, and the log of the events a device sends from its
 * offline queue (idempotent by client event uuid, conflicts kept for a supervisor). New tables only, states live in the
 * application, so the migration runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('wms_scanner_profiles', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('name', 120);
            $table->string('vendor_driver', 30);
            $table->text('description')->nullable();
            $table->json('config')->nullable();
            $table->json('symbologies')->nullable();
            $table->json('feedback_rules')->nullable();
            $table->json('wedge')->nullable();
            $table->boolean('is_default')->default(false);
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'vendor_driver']);
        });

        Schema::create('wms_scanner_devices', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->nullable()->constrained('warehouses')->nullOnDelete();
            $table->uuid('warehouse_zone_id')->nullable();
            $table->foreignUuid('profile_id')->nullable()->constrained('wms_scanner_profiles')->nullOnDelete();
            $table->uuid('assigned_user_id')->nullable();
            $table->string('device_uid', 80);
            $table->string('name', 120);
            $table->string('vendor_driver', 30);
            $table->string('model', 80)->nullable();
            $table->string('os_version', 40)->nullable();
            $table->string('app_version', 40)->nullable();
            $table->string('status', 20)->default('active');
            $table->unsignedTinyInteger('battery_level')->nullable();
            $table->boolean('is_charging')->default(false);
            $table->string('connectivity', 20)->nullable();
            $table->string('last_ip', 45)->nullable();
            $table->timestamp('registered_at')->nullable();
            $table->timestamp('last_heartbeat_at')->nullable();
            $table->json('telemetry')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'device_uid']);
            $table->index(['tenant_id', 'warehouse_id', 'status']);
            $table->index(['tenant_id', 'assigned_user_id']);
        });

        Schema::create('wms_scan_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('device_id')->nullable()->constrained('wms_scanner_devices')->nullOnDelete();
            $table->foreignUuid('warehouse_id')->nullable()->constrained('warehouses')->nullOnDelete();
            $table->uuid('user_id')->nullable();
            $table->string('workflow', 30);
            $table->string('step', 30)->nullable();
            $table->string('operation', 20);
            $table->string('raw_scan', 1000)->nullable();
            $table->string('symbology', 30)->nullable();
            $table->string('scan_kind', 30)->nullable();
            $table->string('resolved_type', 30)->nullable();
            $table->json('parsed')->nullable();
            $table->string('signal', 10);
            $table->string('error_code', 60)->nullable();
            $table->text('message')->nullable();
            $table->unsignedInteger('latency_ms')->nullable();
            $table->string('client_event_uuid', 64)->nullable();
            $table->timestamp('scanned_at');
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'scanned_at']);
            $table->index(['tenant_id', 'device_id', 'scanned_at']);
            $table->index(['tenant_id', 'workflow', 'signal']);
        });

        Schema::create('wms_scan_sync_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('device_id')->nullable()->constrained('wms_scanner_devices')->nullOnDelete();
            $table->string('device_uid', 80);
            $table->uuid('user_id')->nullable();
            $table->string('client_event_uuid', 64);
            $table->unsignedBigInteger('sequence_number');
            $table->string('workflow', 30);
            $table->string('operation', 20);
            $table->json('payload');
            $table->json('result')->nullable();
            $table->string('status', 20);
            $table->string('conflict_code', 60)->nullable();
            $table->text('conflict_message')->nullable();
            $table->timestamp('scanned_at');
            $table->timestamp('processed_at')->nullable();
            $table->uuid('resolved_by')->nullable();
            $table->timestamp('resolved_at')->nullable();
            $table->string('resolution', 20)->nullable();
            $table->text('resolution_note')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'client_event_uuid']);
            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'device_uid', 'sequence_number']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('wms_scan_sync_logs');
        Schema::dropIfExists('wms_scan_events');
        Schema::dropIfExists('wms_scanner_devices');
        Schema::dropIfExists('wms_scanner_profiles');
    }
};
