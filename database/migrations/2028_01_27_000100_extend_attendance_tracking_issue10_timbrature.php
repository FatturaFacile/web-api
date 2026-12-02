<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #10 (Timbrature — Parent #172 / Mod 072): extends attendance tracking with company attendance settings,
 * strictly immutable time entry audit logs, GPS consent & waiver timestamps on employee profiles, punch metadata
 * (IP, device info, notes, status) on clock events, and reference/notes metadata on time bank transactions.
 * SQLite and PostgreSQL compatible (JSON columns, nullable tenant_id with leading indexes, no engine-specific SQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->createAttendanceSettings();
        $this->createTimeEntryAuditLogs();
        $this->extendEmployeeProfiles();
        $this->extendClockEvents();
        $this->extendTimeBankTransactions();
    }

    public function down(): void
    {
        if (Schema::hasTable('attendance_time_bank_transactions')) {
            Schema::table('attendance_time_bank_transactions', function (Blueprint $table): void {
                foreach (['reference_type', 'reference_id', 'notes'] as $column) {
                    if (Schema::hasColumn('attendance_time_bank_transactions', $column)) {
                        $table->dropColumn($column);
                    }
                }
            });
        }

        if (Schema::hasTable('attendance_clock_events')) {
            Schema::table('attendance_clock_events', function (Blueprint $table): void {
                foreach (['ip_address', 'device_info', 'notes', 'status'] as $column) {
                    if (Schema::hasColumn('attendance_clock_events', $column)) {
                        $table->dropColumn($column);
                    }
                }
            });
        }

        if (Schema::hasTable('attendance_employee_profiles')) {
            Schema::table('attendance_employee_profiles', function (Blueprint $table): void {
                foreach (['waiver_signed_at', 'contractual_daily_minutes', 'gps_consent_accepted_at'] as $column) {
                    if (Schema::hasColumn('attendance_employee_profiles', $column)) {
                        $table->dropColumn($column);
                    }
                }
            });
        }

        Schema::dropIfExists('time_entry_audit_logs');
        Schema::dropIfExists('attendance_settings');
    }

    private function createAttendanceSettings(): void
    {
        if (Schema::hasTable('attendance_settings')) {
            return;
        }

        Schema::create('attendance_settings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('default_country_regime', 2)->default('CH');
            $table->unsignedInteger('standard_daily_minutes')->default(480);
            $table->unsignedInteger('standard_weekly_minutes')->default(2400);
            $table->unsignedInteger('annual_overtime_cap_minutes')->default(15000);
            $table->string('geofence_enforcement_mode', 20)->default('warn_only');
            $table->string('gps_privacy_disclosure_key', 120)->default('TIMBRATURE.PRIVACY.GPS_DISCLOSURE');
            $table->unsignedTinyInteger('retention_lock_years')->default(5);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id'], 'attset_tenant_uq');
        });
    }

    private function createTimeEntryAuditLogs(): void
    {
        if (Schema::hasTable('time_entry_audit_logs')) {
            return;
        }

        Schema::create('time_entry_audit_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('time_entry_id')->nullable();
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->string('action', 30);
            $table->json('old_values')->nullable();
            $table->json('new_values')->nullable();
            $table->text('reason')->nullable();
            $table->uuid('performed_by_user_id')->nullable();
            $table->dateTime('performed_at');
            $table->string('ip_address', 45)->nullable();
            $table->string('user_agent', 512)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'employee_id', 'performed_at'], 'attaud_emp_at_idx');
            $table->index(['tenant_id', 'time_entry_id'], 'attaud_entry_idx');
            $table->index(['tenant_id', 'action'], 'attaud_action_idx');
        });
    }

    private function extendEmployeeProfiles(): void
    {
        if (! Schema::hasTable('attendance_employee_profiles')) {
            return;
        }

        Schema::table('attendance_employee_profiles', function (Blueprint $table): void {
            if (! Schema::hasColumn('attendance_employee_profiles', 'waiver_signed_at')) {
                $table->dateTime('waiver_signed_at')->nullable();
            }

            if (! Schema::hasColumn('attendance_employee_profiles', 'contractual_daily_minutes')) {
                $table->unsignedInteger('contractual_daily_minutes')->nullable();
            }

            if (! Schema::hasColumn('attendance_employee_profiles', 'gps_consent_accepted_at')) {
                $table->dateTime('gps_consent_accepted_at')->nullable();
            }
        });
    }

    private function extendClockEvents(): void
    {
        if (! Schema::hasTable('attendance_clock_events')) {
            return;
        }

        Schema::table('attendance_clock_events', function (Blueprint $table): void {
            if (! Schema::hasColumn('attendance_clock_events', 'ip_address')) {
                $table->string('ip_address', 45)->nullable();
            }

            if (! Schema::hasColumn('attendance_clock_events', 'device_info')) {
                $table->string('device_info', 255)->nullable();
            }

            if (! Schema::hasColumn('attendance_clock_events', 'notes')) {
                $table->text('notes')->nullable();
            }

            if (! Schema::hasColumn('attendance_clock_events', 'status')) {
                $table->string('status', 30)->default('valid');
            }
        });
    }

    private function extendTimeBankTransactions(): void
    {
        if (! Schema::hasTable('attendance_time_bank_transactions')) {
            return;
        }

        Schema::table('attendance_time_bank_transactions', function (Blueprint $table): void {
            if (! Schema::hasColumn('attendance_time_bank_transactions', 'reference_type')) {
                $table->string('reference_type', 60)->nullable();
            }

            if (! Schema::hasColumn('attendance_time_bank_transactions', 'reference_id')) {
                $table->uuid('reference_id')->nullable();
            }

            if (! Schema::hasColumn('attendance_time_bank_transactions', 'notes')) {
                $table->text('notes')->nullable();
            }
        });
    }
};
