<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #528 (Mod 282) — private security and vigilance vertical: the guards (GPG) with their regulatory credentials ledger (prefectural decree,
 * firearm carry licence, medical fitness, shooting range qualification), the protected client sites, the vigilance service contracts (recurring fee,
 * callout allowance, SLA), the H24 shift schedule with the man-down alert, the NFC / GPS patrol tours with their ordered checkpoints and the append-only
 * scan log, the alarm intervention reports with the SLA measurement, the central operations room alert feed and the invoices issued per contract period.
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row, as in every module); PostgreSQL row level security, where the
 * deployment enables it, is applied by the platform policies on the tenant_id column. Dialect-agnostic: no engine specific column type or statement.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->sites();
        $this->guards();
        $this->contracts();
        $this->patrols();
        $this->shifts();
        $this->scans();
        $this->alarms();
        $this->alerts();
        $this->billing();
    }

    public function down(): void
    {
        foreach ([
            'psv_contract_invoices', 'psv_operational_alerts', 'psv_alarm_interventions', 'psv_nfc_checkpoint_scans', 'psv_guard_shift_schedules', 'psv_patrol_tour_checkpoints',
            'psv_patrol_tours', 'psv_vigilance_contracts', 'psv_firearm_licenses', 'psv_security_guards', 'psv_sites',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    /**
     * The user stamps of the audit columns (created_by, updated_by, deleted_by), filled by the model stamper.
     */
    private function actors(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
    }

    private function sites(): void
    {
        if (Schema::hasTable('psv_sites')) {
            return;
        }

        Schema::create('psv_sites', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('customer_id')->nullable();
            $table->string('site_code', 40);
            $table->string('name', 160);
            $table->string('address', 200)->nullable();
            $table->string('city', 100)->nullable();
            $table->string('postal_code', 20)->nullable();
            $table->string('country', 2)->default('IT');
            $table->decimal('latitude', 10, 7)->nullable();
            $table->decimal('longitude', 10, 7)->nullable();
            $table->text('access_instructions')->nullable();
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();
            $this->actors($table);

            $table->unique(['tenant_id', 'site_code'], 'psv_site_code_uq');
            $table->index(['tenant_id', 'customer_id'], 'psv_site_customer_idx');
        });
    }

    private function guards(): void
    {
        if (! Schema::hasTable('psv_security_guards')) {
            Schema::create('psv_security_guards', function (Blueprint $table): void {
                $this->base($table);
                $table->uuid('user_id')->nullable();
                $table->uuid('employee_id')->nullable();
                $table->string('badge_number', 40);
                $table->string('full_name', 160);
                $table->string('qualification', 30);
                $table->string('jurisdiction_profile', 20);
                $table->string('weapon_serial', 60)->nullable();
                $table->string('weapon_caliber', 20)->nullable();
                $table->string('radio_terminal_id', 40)->nullable();
                $table->string('availability_status', 20)->default('available');
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();
                $this->actors($table);

                $table->unique(['tenant_id', 'badge_number'], 'psv_guard_badge_uq');
                $table->index(['tenant_id', 'is_active', 'availability_status'], 'psv_guard_state_idx');
            });
        }

        if (! Schema::hasTable('psv_firearm_licenses')) {
            Schema::create('psv_firearm_licenses', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('security_guard_id')->constrained('psv_security_guards')->cascadeOnDelete();
                $table->string('document_type', 40);
                $table->string('document_number', 80)->nullable();
                $table->string('issuing_authority', 160)->nullable();
                $table->date('issue_date')->nullable();
                $table->date('expiry_date');
                $table->unsignedSmallInteger('grace_days')->default(0);
                $table->string('verification_status', 20)->default('valid');
                $table->string('attachment_path', 255)->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();
                $this->actors($table);

                $table->index(['tenant_id', 'security_guard_id', 'document_type'], 'psv_lic_guard_idx');
                $table->index(['tenant_id', 'expiry_date'], 'psv_lic_expiry_idx');
            });
        }
    }

    private function contracts(): void
    {
        if (Schema::hasTable('psv_vigilance_contracts')) {
            return;
        }

        Schema::create('psv_vigilance_contracts', function (Blueprint $table): void {
            $this->base($table);
            $table->string('contract_code', 40);
            $table->uuid('customer_id');
            $table->foreignUuid('site_id')->nullable()->constrained('psv_sites')->nullOnDelete();
            $table->string('service_category', 30);
            $table->date('start_date');
            $table->date('end_date')->nullable();
            $table->string('billing_cycle', 15)->default('monthly');
            $table->decimal('recurring_fee_amount', 14, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->decimal('vat_rate', 5, 2)->default(22);
            $table->unsignedSmallInteger('included_free_callouts_per_period')->default(0);
            $table->decimal('extra_callout_unit_price', 14, 2)->default(0);
            $table->decimal('false_alarm_surcharge_amount', 14, 2)->default(0);
            $table->unsignedSmallInteger('sla_target_minutes')->default(15);
            $table->string('status', 15)->default('draft');
            $table->timestamps();
            $table->softDeletes();
            $this->actors($table);

            $table->unique(['tenant_id', 'contract_code'], 'psv_contract_code_uq');
            $table->index(['tenant_id', 'status', 'customer_id'], 'psv_contract_state_idx');
        });
    }

    private function patrols(): void
    {
        if (! Schema::hasTable('psv_patrol_tours')) {
            Schema::create('psv_patrol_tours', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('site_id')->nullable()->constrained('psv_sites')->nullOnDelete();
                $table->string('tour_code', 40);
                $table->string('name', 160);
                $table->text('route_description')->nullable();
                $table->string('scheduled_start_time', 5);
                $table->unsignedSmallInteger('expected_duration_minutes')->default(60);
                $table->string('recurrence', 20)->default('daily');
                $table->unsignedSmallInteger('tolerance_minutes')->default(10);
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();
                $this->actors($table);

                $table->unique(['tenant_id', 'tour_code'], 'psv_tour_code_uq');
            });
        }

        if (! Schema::hasTable('psv_patrol_tour_checkpoints')) {
            Schema::create('psv_patrol_tour_checkpoints', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('patrol_tour_id')->constrained('psv_patrol_tours')->cascadeOnDelete();
                $table->unsignedSmallInteger('sequence_order');
                $table->string('checkpoint_name', 160);
                $table->string('nfc_tag_uid', 60);
                $table->string('qr_fallback_code', 60)->nullable();
                $table->decimal('latitude', 10, 7)->nullable();
                $table->decimal('longitude', 10, 7)->nullable();
                $table->unsignedInteger('geofence_radius_meters')->default(30);
                $table->unsignedSmallInteger('expected_offset_minutes')->default(0);
                $table->boolean('mandatory_photo')->default(false);
                $table->text('instructions')->nullable();
                $table->timestamps();
                $table->softDeletes();
                $this->actors($table);

                $table->index(['tenant_id', 'patrol_tour_id', 'sequence_order'], 'psv_cp_order_idx');
                $table->index(['tenant_id', 'nfc_tag_uid'], 'psv_cp_nfc_idx');
            });
        }
    }

    private function shifts(): void
    {
        if (Schema::hasTable('psv_guard_shift_schedules')) {
            return;
        }

        Schema::create('psv_guard_shift_schedules', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('customer_id')->nullable();
            $table->foreignUuid('site_id')->nullable()->constrained('psv_sites')->nullOnDelete();
            $table->foreignUuid('security_guard_id')->constrained('psv_security_guards')->cascadeOnDelete();
            $table->string('vehicle_code', 40)->nullable();
            $table->foreignUuid('patrol_tour_id')->nullable()->constrained('psv_patrol_tours')->nullOnDelete();
            $table->string('service_type', 25);
            $table->dateTime('scheduled_start_at');
            $table->dateTime('scheduled_end_at');
            $table->dateTime('actual_start_at')->nullable();
            $table->dateTime('actual_end_at')->nullable();
            $table->boolean('requires_armed_guard')->default(false);
            $table->string('shift_status', 15)->default('planned');
            $table->boolean('man_down_alert_active')->default(false);
            $table->dateTime('man_down_triggered_at')->nullable();
            $table->uuid('man_down_acknowledged_by')->nullable();
            $table->dateTime('man_down_acknowledged_at')->nullable();
            $table->text('handover_notes')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $this->actors($table);

            $table->index(['tenant_id', 'security_guard_id', 'scheduled_start_at'], 'psv_shift_guard_idx');
            $table->index(['tenant_id', 'shift_status', 'scheduled_start_at'], 'psv_shift_state_idx');
            $table->index(['tenant_id', 'site_id', 'scheduled_start_at'], 'psv_shift_site_idx');
        });
    }

    private function scans(): void
    {
        if (Schema::hasTable('psv_nfc_checkpoint_scans')) {
            return;
        }

        Schema::create('psv_nfc_checkpoint_scans', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('patrol_tour_id')->constrained('psv_patrol_tours')->cascadeOnDelete();
            $table->foreignUuid('guard_shift_schedule_id')->constrained('psv_guard_shift_schedules')->cascadeOnDelete();
            $table->foreignUuid('patrol_tour_checkpoint_id')->constrained('psv_patrol_tour_checkpoints')->cascadeOnDelete();
            $table->foreignUuid('security_guard_id')->constrained('psv_security_guards')->cascadeOnDelete();
            $table->string('client_reference', 80)->nullable();
            $table->string('scanned_nfc_uid', 60)->nullable();
            $table->dateTime('scanned_at')->nullable();
            $table->dateTime('synced_at')->nullable();
            $table->decimal('latitude', 10, 7)->nullable();
            $table->decimal('longitude', 10, 7)->nullable();
            $table->decimal('gps_distance_meters', 10, 2)->nullable();
            $table->boolean('sequence_valid')->default(true);
            $table->boolean('within_time_window')->default(false);
            $table->string('scan_status', 20);
            $table->text('anomaly_notes')->nullable();
            $table->string('photo_evidence_path', 255)->nullable();
            $table->timestamps();
            $table->softDeletes();
            $this->actors($table);

            $table->unique(['tenant_id', 'client_reference'], 'psv_scan_ref_uq');
            $table->index(['tenant_id', 'guard_shift_schedule_id', 'patrol_tour_checkpoint_id'], 'psv_scan_shift_idx');
            $table->index(['tenant_id', 'scan_status', 'scanned_at'], 'psv_scan_state_idx');
        });
    }

    private function alarms(): void
    {
        if (Schema::hasTable('psv_alarm_interventions')) {
            return;
        }

        Schema::create('psv_alarm_interventions', function (Blueprint $table): void {
            $this->base($table);
            $table->string('report_number', 30);
            $table->uuid('customer_id');
            $table->foreignUuid('site_id')->nullable()->constrained('psv_sites')->nullOnDelete();
            $table->foreignUuid('vigilance_contract_id')->nullable()->constrained('psv_vigilance_contracts')->nullOnDelete();
            $table->foreignUuid('guard_shift_schedule_id')->nullable()->constrained('psv_guard_shift_schedules')->nullOnDelete();
            $table->foreignUuid('assigned_guard_id')->nullable()->constrained('psv_security_guards')->nullOnDelete();
            $table->uuid('dispatched_by_operator_id')->nullable();
            $table->string('alarm_zone', 80)->nullable();
            $table->string('alarm_type', 25);
            $table->dateTime('alarm_received_at');
            $table->dateTime('guard_dispatched_at')->nullable();
            $table->dateTime('guard_arrived_at')->nullable();
            $table->dateTime('intervention_closed_at')->nullable();
            $table->unsignedInteger('dispatch_reaction_seconds')->nullable();
            $table->unsignedInteger('travel_seconds')->nullable();
            $table->decimal('total_response_minutes', 8, 2)->nullable();
            $table->unsignedSmallInteger('sla_target_minutes')->nullable();
            $table->boolean('sla_met')->nullable();
            $table->string('outcome', 30)->nullable();
            $table->boolean('police_notified')->default(false);
            $table->string('police_case_number', 60)->nullable();
            $table->text('findings_summary')->nullable();
            $table->json('photo_attachments')->nullable();
            $table->longText('customer_signature_data')->nullable();
            $table->string('customer_signer_name', 160)->nullable();
            $table->dateTime('signed_at')->nullable();
            $table->boolean('billable_extra_callout')->default(false);
            $table->uuid('billed_invoice_id')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $this->actors($table);

            $table->unique(['tenant_id', 'report_number'], 'psv_alarm_number_uq');
            $table->index(['tenant_id', 'vigilance_contract_id', 'intervention_closed_at'], 'psv_alarm_contract_idx');
            $table->index(['tenant_id', 'alarm_received_at'], 'psv_alarm_received_idx');
        });
    }

    private function alerts(): void
    {
        if (Schema::hasTable('psv_operational_alerts')) {
            return;
        }

        Schema::create('psv_operational_alerts', function (Blueprint $table): void {
            $this->base($table);
            $table->string('alert_type', 40);
            $table->string('severity', 10);
            $table->string('title_key', 120);
            $table->text('message')->nullable();
            $table->json('context')->nullable();
            $table->string('reference_type', 40)->nullable();
            $table->uuid('reference_id')->nullable();
            $table->string('dedupe_key', 120)->nullable();
            $table->uuid('acknowledged_by')->nullable();
            $table->dateTime('acknowledged_at')->nullable();
            $table->text('resolution_notes')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $this->actors($table);

            $table->unique(['tenant_id', 'dedupe_key'], 'psv_alert_dedupe_uq');
            $table->index(['tenant_id', 'acknowledged_at', 'severity'], 'psv_alert_open_idx');
        });
    }

    private function billing(): void
    {
        if (Schema::hasTable('psv_contract_invoices')) {
            return;
        }

        Schema::create('psv_contract_invoices', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('vigilance_contract_id')->constrained('psv_vigilance_contracts')->cascadeOnDelete();
            $table->date('period_start');
            $table->date('period_end');
            $table->uuid('invoice_id');
            $table->boolean('recurring_fee_billed')->default(true);
            $table->unsignedSmallInteger('extra_callouts_count')->default(0);
            $table->decimal('recurring_net', 14, 2)->default(0);
            $table->decimal('extra_net', 14, 2)->default(0);
            $table->decimal('total_net', 14, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->timestamps();
            $table->softDeletes();
            $this->actors($table);

            $table->index(['tenant_id', 'vigilance_contract_id', 'period_start'], 'psv_cinv_period_idx');
        });
    }
};
