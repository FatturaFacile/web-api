<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #172 (Mod 072) — attendance and time tracking (Switzerland SECO / ArG / OLL 1, Italy D.Lgs. 66/2003): the geofence sites and kiosk
 * terminals, the labour regime profile of each employee, the immutable log of punches, the computed daily timesheets, the time bank ledger with its
 * transactions, the correction requests and the monthly payroll closures. Tenant isolation is the application level TenantScope (nullable tenant_id on
 * every row). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->sites();
        $this->profiles();
        $this->events();
        $this->timesheets();
        $this->timeBank();
        $this->corrections();
        $this->closures();
    }

    public function down(): void
    {
        foreach ([
            'attendance_monthly_closures', 'attendance_correction_requests', 'attendance_time_bank_transactions', 'attendance_time_bank_ledgers',
            'attendance_daily_timesheets', 'attendance_clock_events', 'attendance_employee_profiles', 'attendance_geofence_sites',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function sites(): void
    {
        if (Schema::hasTable('attendance_geofence_sites')) {
            return;
        }

        Schema::create('attendance_geofence_sites', function (Blueprint $table): void {
            $this->base($table);
            $table->string('name', 160);
            $table->string('code', 40);
            $table->string('address', 255)->nullable();
            $table->string('country_code', 2);
            $table->decimal('latitude', 10, 7);
            $table->decimal('longitude', 10, 7);
            $table->unsignedInteger('radius_meters')->default(150);
            $table->json('allowed_wifi_ssids')->nullable();
            // SHA-256 of the terminal secret: the secret itself is shown once when the token is issued and never stored.
            $table->string('kiosk_terminal_token', 64)->nullable();
            $table->dateTime('kiosk_token_issued_at')->nullable();
            $table->boolean('is_active')->default(true);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'attgeo_code_uq');
            $table->index(['tenant_id', 'is_active'], 'attgeo_active_idx');
        });
    }

    private function profiles(): void
    {
        if (Schema::hasTable('attendance_employee_profiles')) {
            return;
        }

        Schema::create('attendance_employee_profiles', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->string('jurisdiction', 2);
            $table->string('swiss_seco_regime', 30)->nullable();
            $table->boolean('individual_waiver_signed')->default(false);
            $table->decimal('annual_gross_salary_chf', 12, 2)->nullable();
            $table->unsignedInteger('weekly_contractual_minutes')->default(2400);
            $table->unsignedInteger('swiss_max_weekly_legal_minutes')->default(2700);
            $table->boolean('is_cross_border_commuter')->default(false);
            $table->decimal('telework_max_percentage', 5, 2)->default(25.00);
            $table->boolean('meal_voucher_eligible')->default(false);
            $table->unsignedInteger('meal_voucher_min_worked_minutes')->default(360);
            $table->boolean('geofencing_required_onsite')->default(false);
            $table->boolean('allow_remote_smart_working')->default(true);
            // Deduct the mandatory break that was not recorded from the worked time (the anomaly is still reported, as a warning).
            $table->boolean('auto_deduct_mandatory_break')->default(false);
            // The badge, NFC tag or QR code of the employee, read by the kiosks and the hardware terminals.
            $table->string('badge_identifier', 120)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'employee_id'], 'attprof_employee_uq');
            $table->unique(['tenant_id', 'badge_identifier'], 'attprof_badge_uq');
        });
    }

    private function events(): void
    {
        if (Schema::hasTable('attendance_clock_events')) {
            return;
        }

        Schema::create('attendance_clock_events', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            // The local day that owns the punch: a shift that crosses midnight belongs to the day of its clock in.
            $table->date('work_date');
            $table->dateTime('occurred_at');
            $table->string('timezone', 40);
            $table->smallInteger('utc_offset_minutes');
            $table->string('event_type', 30);
            $table->string('work_mode', 30);
            $table->string('channel', 30);
            $table->unsignedSmallInteger('duration_minutes')->nullable();
            // Position and network are captured at the punch only (no background tracking), and never for remote work.
            $table->decimal('geo_latitude', 10, 7)->nullable();
            $table->decimal('geo_longitude', 10, 7)->nullable();
            $table->unsignedInteger('geo_accuracy_meters')->nullable();
            $table->foreignUuid('virtual_geofence_site_id')->nullable()->constrained('attendance_geofence_sites')->nullOnDelete();
            $table->boolean('is_within_geofence')->nullable();
            $table->boolean('wifi_ssid_matched')->default(false);
            $table->string('badge_or_device_identifier', 120)->nullable();
            $table->boolean('is_manual_correction')->default(false);
            $table->uuid('correction_request_id')->nullable();
            $table->string('anomaly_reason', 60)->nullable();
            $table->string('raw_payload_hash', 64);
            $table->uuid('recorded_by_user_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'raw_payload_hash'], 'attevt_hash_uq');
            $table->index(['tenant_id', 'employee_id', 'work_date'], 'attevt_day_idx');
            $table->index(['tenant_id', 'employee_id', 'occurred_at'], 'attevt_time_idx');
        });
    }

    private function timesheets(): void
    {
        if (Schema::hasTable('attendance_daily_timesheets')) {
            return;
        }

        Schema::create('attendance_daily_timesheets', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->date('work_date');
            $table->string('jurisdiction', 2);
            $table->string('seco_regime', 30)->nullable();
            $table->string('work_mode', 30)->nullable();
            $table->dateTime('first_clock_in_at')->nullable();
            $table->dateTime('last_clock_out_at')->nullable();
            $table->unsignedInteger('scheduled_minutes')->default(0);
            $table->unsignedInteger('actual_worked_minutes')->default(0);
            $table->unsignedInteger('break_minutes')->default(0);
            $table->unsignedInteger('mandatory_unpaid_break_deducted_minutes')->default(0);
            $table->integer('delta_flextime_minutes')->default(0);
            $table->unsignedInteger('swiss_ueberstunden_minutes')->default(0);
            $table->unsignedInteger('swiss_ueberzeit_minutes')->default(0);
            $table->unsignedInteger('italian_overtime_minutes')->default(0);
            $table->unsignedInteger('approved_overtime_minutes')->default(0);
            $table->string('overtime_compensation_mode', 30)->nullable();
            $table->unsignedInteger('night_shift_minutes')->default(0);
            $table->unsignedInteger('sunday_holiday_minutes')->default(0);
            $table->boolean('meal_voucher_eligible')->default(false);
            $table->string('compliance_status', 20)->default('compliant');
            $table->json('compliance_anomalies')->nullable();
            $table->string('status', 30)->default('open');
            $table->dateTime('validated_at')->nullable();
            $table->uuid('validated_by_user_id')->nullable();
            $table->text('validation_note')->nullable();
            $table->dateTime('closed_at')->nullable();
            $table->uuid('closed_by_user_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'employee_id', 'work_date'], 'attday_employee_date_uq');
            $table->index(['tenant_id', 'work_date'], 'attday_date_idx');
            $table->index(['tenant_id', 'status'], 'attday_status_idx');
        });
    }

    private function timeBank(): void
    {
        if (! Schema::hasTable('attendance_time_bank_ledgers')) {
            Schema::create('attendance_time_bank_ledgers', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
                $table->integer('gleitzeit_balance_minutes')->default(0);
                $table->integer('ueberzeit_arg_balance_minutes')->default(0);
                $table->unsignedSmallInteger('ytd_year');
                $table->unsignedSmallInteger('telework_days_ytd')->default(0);
                $table->unsignedSmallInteger('total_working_days_ytd')->default(0);
                $table->decimal('telework_percentage_ytd', 5, 2)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'employee_id'], 'attbank_employee_uq');
            });
        }

        if (! Schema::hasTable('attendance_time_bank_transactions')) {
            Schema::create('attendance_time_bank_transactions', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('ledger_id')->constrained('attendance_time_bank_ledgers')->cascadeOnDelete();
                $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
                $table->foreignUuid('daily_attendance_timesheet_id')->nullable()->constrained('attendance_daily_timesheets')->nullOnDelete();
                $table->uuid('monthly_closure_id')->nullable();
                $table->string('bucket', 20);
                $table->string('type', 20);
                $table->integer('minutes');
                $table->integer('balance_after_minutes');
                $table->date('effective_date');
                $table->string('reason_code', 60)->nullable();
                $table->uuid('created_by_user_id')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'employee_id', 'effective_date'], 'atttx_employee_idx');
                $table->index(['daily_attendance_timesheet_id', 'bucket'], 'atttx_sheet_idx');
            });
        }
    }

    private function corrections(): void
    {
        if (Schema::hasTable('attendance_correction_requests')) {
            return;
        }

        Schema::create('attendance_correction_requests', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->date('work_date');
            $table->string('requested_event_type', 30);
            $table->dateTime('requested_timestamp')->nullable();
            $table->unsignedSmallInteger('requested_duration_minutes')->nullable();
            $table->string('requested_work_mode', 30);
            $table->string('reason_code', 40);
            $table->text('notes')->nullable();
            $table->string('status', 20)->default('pending');
            $table->uuid('requested_by_user_id')->nullable();
            $table->uuid('reviewed_by_user_id')->nullable();
            $table->dateTime('reviewed_at')->nullable();
            $table->text('rejection_reason')->nullable();
            $table->uuid('resulting_event_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status'], 'attcorr_status_idx');
            $table->index(['tenant_id', 'employee_id', 'work_date'], 'attcorr_day_idx');
        });
    }

    private function closures(): void
    {
        if (Schema::hasTable('attendance_monthly_closures')) {
            return;
        }

        Schema::create('attendance_monthly_closures', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->unsignedSmallInteger('year');
            $table->unsignedTinyInteger('month');
            $table->string('jurisdiction', 2);
            $table->json('totals');
            // The payroll-ready payload for Mod 076 / 077: worked, night, Sunday and holiday minutes, overtime split, meal vouchers.
            $table->json('payroll_payload');
            $table->uuid('closed_by_user_id')->nullable();
            $table->dateTime('closed_at');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'employee_id', 'year', 'month'], 'attclose_period_uq');
        });
    }
};
