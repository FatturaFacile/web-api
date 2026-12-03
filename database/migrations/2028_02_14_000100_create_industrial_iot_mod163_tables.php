<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #409 (Mod 163) — industrial IoT connector: the machine gateways (OPC-UA, MQTT Sparkplug B, Modbus TCP, MTConnect) with their node mapping and
 * the running state used to compute deltas, the telemetry time series, the stop events (micro-stops and prolonged stops), the real time OEE snapshots
 * and the audit log of the downlink dispatches (recipe / part program sent to the machine). Tenant isolation is the application level TenantScope
 * (nullable tenant_id). Work centres, production orders, operations, shifts and fixed assets are referenced by plain uuid columns (no engine specific
 * SQL, SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->gateways();
        $this->telemetry();
        $this->stopEvents();
        $this->snapshots();
        $this->dispatches();
    }

    public function down(): void
    {
        foreach (['machine_downlink_dispatches', 'realtime_oee_snapshots', 'machine_stop_events', 'machine_telemetry_timeseries', 'industrial_machine_iot_gateways'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function gateways(): void
    {
        Schema::create('industrial_machine_iot_gateways', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('work_center_id')->nullable()->index();
            $table->uuid('asset_id')->nullable();
            $table->string('name');
            $table->string('code', 60);
            $table->string('protocol_type', 30);
            $table->string('endpoint_url_or_topic', 500);
            $table->text('auth_config_encrypted')->nullable();
            $table->json('node_mappings')->nullable();
            $table->unsignedInteger('micro_stop_threshold_seconds')->default(180);
            $table->decimal('nominal_cycle_time_seconds', 12, 4)->default(0);
            $table->decimal('kwh_unit_cost_rate', 12, 6)->default(0);
            $table->string('heartbeat_status', 20)->default('OFFLINE');
            $table->timestamp('last_heartbeat_at')->nullable();
            $table->boolean('is_active')->default(true);
            // Running state of the machine, kept to derive deltas from the cumulative counters sent by the controller.
            $table->string('last_machine_status', 30)->nullable();
            $table->timestamp('last_sample_at')->nullable();
            $table->decimal('last_good_counter', 18, 4)->nullable();
            $table->decimal('last_scrap_counter', 18, 4)->nullable();
            $table->decimal('last_energy_kwh', 18, 4)->nullable();
            $table->uuid('current_work_order_id')->nullable();
            $table->string('current_part_program_code', 120)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code']);
        });
    }

    private function telemetry(): void
    {
        Schema::create('machine_telemetry_timeseries', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('gateway_id')->constrained('industrial_machine_iot_gateways')->cascadeOnDelete();
            $table->uuid('work_center_id')->nullable();
            $table->uuid('work_order_id')->nullable()->index();
            $table->uuid('shift_id')->nullable();
            $table->string('sample_key', 120)->nullable();
            $table->timestamp('recorded_at')->index();
            $table->string('machine_status', 30);
            $table->decimal('good_parts_delta', 18, 4)->default(0);
            $table->decimal('scrap_parts_delta', 18, 4)->default(0);
            $table->decimal('instant_power_kw', 14, 4)->nullable();
            $table->decimal('cumulative_energy_kwh', 18, 4)->nullable();
            $table->decimal('energy_delta_kwh', 18, 4)->default(0);
            $table->string('alarm_code', 60)->nullable();
            $table->json('raw_payload')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['gateway_id', 'sample_key']);
            $table->index(['tenant_id', 'recorded_at']);
            $table->index(['gateway_id', 'recorded_at']);
        });
    }

    private function stopEvents(): void
    {
        Schema::create('machine_stop_events', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('gateway_id')->constrained('industrial_machine_iot_gateways')->cascadeOnDelete();
            $table->uuid('work_center_id')->nullable();
            $table->uuid('work_order_id')->nullable();
            $table->uuid('shift_id')->nullable();
            $table->timestamp('started_at')->index();
            $table->timestamp('ended_at')->nullable();
            $table->unsignedInteger('duration_seconds')->default(0);
            $table->boolean('is_micro_stop')->default(false);
            $table->string('stop_category', 30);
            $table->string('operator_reason_code', 40)->nullable();
            $table->text('operator_notes')->nullable();
            $table->boolean('requires_operator_reason')->default(false);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'started_at']);
            $table->index(['gateway_id', 'ended_at']);
        });
    }

    private function snapshots(): void
    {
        Schema::create('realtime_oee_snapshots', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('gateway_id')->constrained('industrial_machine_iot_gateways')->cascadeOnDelete();
            $table->uuid('work_center_id')->nullable();
            $table->uuid('work_order_id')->nullable();
            $table->uuid('shift_id')->nullable();
            $table->timestamp('period_start');
            $table->timestamp('period_end');
            $table->unsignedInteger('planned_production_seconds')->default(0);
            $table->unsignedInteger('actual_run_seconds')->default(0);
            $table->unsignedInteger('downtime_seconds')->default(0);
            $table->unsignedInteger('micro_stop_seconds')->default(0);
            $table->unsignedInteger('good_parts_count')->default(0);
            $table->unsignedInteger('scrap_parts_count')->default(0);
            $table->decimal('availability_pct', 7, 2)->default(0);
            $table->decimal('performance_pct', 7, 2)->default(0);
            $table->decimal('quality_pct', 7, 2)->default(0);
            $table->decimal('total_oee_pct', 7, 2)->default(0);
            $table->decimal('total_energy_kwh', 18, 4)->default(0);
            $table->decimal('energy_kwh_per_produced_unit', 18, 6)->default(0);
            $table->decimal('allocated_energy_cost', 18, 4)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'period_start']);
            $table->index(['gateway_id', 'period_start']);
        });
    }

    private function dispatches(): void
    {
        Schema::create('machine_downlink_dispatches', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('gateway_id')->constrained('industrial_machine_iot_gateways')->cascadeOnDelete();
            $table->uuid('work_order_id')->nullable()->index();
            $table->uuid('work_order_phase_id')->nullable();
            $table->uuid('dispatched_by_user_id')->nullable();
            $table->string('part_program_code', 120);
            $table->json('recipe_parameters')->nullable();
            $table->decimal('target_quantity', 18, 4)->default(0);
            $table->string('protocol_used', 30);
            $table->json('command_payload')->nullable();
            $table->string('dispatch_status', 20)->default('QUEUED');
            $table->json('machine_ack_payload')->nullable();
            $table->timestamp('dispatched_at');
            $table->timestamp('acknowledged_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'dispatched_at']);
            $table->index(['gateway_id', 'dispatch_status']);
        });
    }
};
