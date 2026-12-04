<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 237 — Dock scheduling and yard management (issue #483): loading docks, carrier appointments (self-booking link + gate QR pass), yard movements (kiosk
 * check-in, waiting bay, call to dock), append-only hash-chained dwell time milestones and the demurrage compliance record. Tenant isolation is enforced by the
 * BelongsToTenant global scope (every table has a nullable tenant_id). Dialect-agnostic: runs identically on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    /**
     * @var list<string>
     */
    private const array TABLES = [
        'dwell_time_milestones', 'dwell_time_logs', 'yard_movements', 'dock_appointments', 'loading_docks', 'dock_scheduling_settings',
    ];

    public function up(): void
    {
        $this->settings();
        $this->docks();
        $this->appointments();
        $this->yardMovements();
        $this->dwellLogs();
        $this->milestones();
    }

    public function down(): void
    {
        foreach (self::TABLES as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function settings(): void
    {
        if (Schema::hasTable('dock_scheduling_settings')) {
            return;
        }

        Schema::create('dock_scheduling_settings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->unsignedSmallInteger('grace_period_minutes')->default(90);
            $table->unsignedSmallInteger('late_arrival_tolerance_minutes')->default(15);
            $table->unsignedSmallInteger('booking_link_ttl_hours')->default(72);
            $this->audit($table);

            $table->unique('tenant_id', 'dss_tenant_uq');
        });
    }

    private function docks(): void
    {
        if (Schema::hasTable('loading_docks')) {
            return;
        }

        Schema::create('loading_docks', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->string('code', 30);
            $table->string('name', 120);
            $table->string('dock_type', 30);
            $table->unsignedSmallInteger('hourly_capacity_pallets')->default(30);
            $table->decimal('max_vehicle_length_m', 5, 2)->nullable();
            $table->json('required_equipment')->nullable();
            $table->json('operating_hours')->nullable();
            $table->json('slot_calculation_rules')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'warehouse_id', 'code'], 'ld_code_uq');
            $table->index(['tenant_id', 'warehouse_id', 'is_active'], 'ld_wh_active_ix');
        });
    }

    private function appointments(): void
    {
        if (Schema::hasTable('dock_appointments')) {
            return;
        }

        Schema::create('dock_appointments', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->foreignUuid('loading_dock_id')->nullable()->constrained('loading_docks')->nullOnDelete();
            $table->string('booking_reference', 20)->unique('da_reference_uq');
            $table->string('direction', 10)->default('inbound');
            $table->date('appointment_date')->nullable();
            $table->dateTime('scheduled_start_at')->nullable();
            $table->dateTime('scheduled_end_at')->nullable();
            $table->unsignedSmallInteger('calculated_duration_minutes')->default(0);
            $table->string('reference_type', 20)->default('manual');
            $table->uuid('reference_id')->nullable();
            $table->string('reference_number', 80)->nullable();
            $table->unsignedInteger('pallet_count')->default(0);
            $table->unsignedInteger('parcel_count')->default(0);
            $table->text('cargo_notes')->nullable();
            $table->boolean('requires_cold_chain')->default(false);
            $table->json('special_equipment_needed')->nullable();
            $table->string('carrier_company_name', 160)->nullable();
            $table->string('tractor_plate', 20)->nullable();
            $table->string('trailer_plate', 20)->nullable();
            $table->string('driver_name', 120)->nullable();
            $table->string('driver_phone', 40)->nullable();
            $table->string('driver_email', 160)->nullable();
            $table->string('driver_language', 2)->default('en');
            // SHA-256 of the unguessable token of the carrier link: the clear token is shown only when the link is created.
            $table->string('booking_token', 64)->nullable()->unique('da_token_uq');
            $table->dateTime('token_expires_at')->nullable();
            $table->string('qr_access_code', 80)->nullable()->unique('da_qr_uq');
            $table->string('status', 24)->default('pending_carrier');
            $table->text('cancellation_reason')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'appointment_date', 'status'], 'da_day_status_ix');
            $table->index(['loading_dock_id', 'scheduled_start_at'], 'da_dock_start_ix');
            $table->index(['reference_type', 'reference_id'], 'da_reference_ix');
        });
    }

    private function yardMovements(): void
    {
        if (Schema::hasTable('yard_movements')) {
            return;
        }

        Schema::create('yard_movements', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('dock_appointment_id')->constrained('dock_appointments')->cascadeOnDelete();
            $table->string('assigned_waiting_bay', 20)->nullable();
            $table->foreignUuid('assigned_dock_id')->nullable()->constrained('loading_docks')->nullOnDelete();
            $table->dateTime('safety_rules_accepted_at')->nullable();
            $table->json('safety_signature_data')->nullable();
            $table->json('ppe_verified')->nullable();
            $table->string('kiosk_locale', 5)->nullable();
            $table->dateTime('gate_check_in_at')->nullable();
            $table->dateTime('called_to_dock_at')->nullable();
            $table->dateTime('dock_arrived_at')->nullable();
            $table->dateTime('gate_exit_at')->nullable();
            $table->json('notification_log')->nullable();
            $this->audit($table);

            $table->unique('dock_appointment_id', 'ym_appointment_uq');
            $table->index(['tenant_id', 'gate_check_in_at'], 'ym_checkin_ix');
        });
    }

    private function dwellLogs(): void
    {
        if (Schema::hasTable('dwell_time_logs')) {
            return;
        }

        Schema::create('dwell_time_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('dock_appointment_id')->constrained('dock_appointments')->cascadeOnDelete();
            $table->string('certificate_number', 30)->nullable();
            $table->dateTime('scheduled_window_start')->nullable();
            $table->dateTime('scheduled_window_end')->nullable();
            $table->dateTime('actual_arrival_at')->nullable();
            $table->integer('carrier_delay_minutes')->default(0);
            $table->boolean('is_carrier_out_of_window')->default(false);
            $table->unsignedInteger('total_yard_dwell_minutes')->default(0);
            $table->unsignedInteger('waiting_before_dock_minutes')->default(0);
            $table->unsignedInteger('active_operation_minutes')->default(0);
            $table->unsignedSmallInteger('grace_period_minutes')->default(90);
            $table->unsignedInteger('excess_dwell_minutes')->default(0);
            $table->string('liability_classification', 40)->default('within_grace_period');
            $table->text('force_majeure_reason')->nullable();
            $table->boolean('is_closed')->default(false);
            $this->audit($table);

            $table->unique('dock_appointment_id', 'dtl_appointment_uq');
            $table->index(['tenant_id', 'liability_classification'], 'dtl_liability_ix');
            $table->index(['tenant_id', 'actual_arrival_at'], 'dtl_arrival_ix');
        });
    }

    private function milestones(): void
    {
        if (Schema::hasTable('dwell_time_milestones')) {
            return;
        }

        Schema::create('dwell_time_milestones', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('dock_appointment_id')->constrained('dock_appointments')->cascadeOnDelete();
            $table->unsignedSmallInteger('sequence');
            $table->string('milestone', 30);
            $table->dateTime('occurred_at');
            $table->string('previous_hash', 64)->nullable();
            $table->string('hash', 64);
            $table->json('context')->nullable();
            $table->uuid('recorded_by')->nullable();
            $this->audit($table);

            $table->unique(['dock_appointment_id', 'sequence'], 'dtm_sequence_uq');
            $table->unique(['dock_appointment_id', 'milestone'], 'dtm_milestone_uq');
            $table->index('tenant_id', 'dtm_tenant_ix');
        });
    }
};
