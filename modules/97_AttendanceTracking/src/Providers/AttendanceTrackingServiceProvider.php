<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\AttendanceTracking\Domain\Contracts\ApprovedAbsencePort;
use Modules\AttendanceTracking\Domain\Services\HolidayCalendar;
use Modules\AttendanceTracking\Domain\Services\ItalianLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Services\LaborComplianceResolver;
use Modules\AttendanceTracking\Domain\Services\RetentionPolicyService;
use Modules\AttendanceTracking\Domain\Services\SwissLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Services\WeeklyRestCalculator;
use Modules\AttendanceTracking\Infrastructure\Adapters\HrApprovedAbsenceAdapter;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;
use Modules\AttendanceTracking\Models\AttendanceMonthlyClosure;
use Modules\AttendanceTracking\Models\AttendanceSetting;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use Modules\AttendanceTracking\Models\EmployeeTimeBankLedger;
use Modules\AttendanceTracking\Models\EmployeeTimeBankTransaction;
use Modules\AttendanceTracking\Models\TimeEntryAuditLog;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;
use Modules\AttendanceTracking\Policies\AttendancePolicy;

/**
 * Attendance and time tracking (Mod 072): punches from web, mobile, kiosk and hardware terminals with the geofence checked at the punch only, the
 * SECO regimes and the Italian rules, the daily timesheets, the time bank, correction requests, the monthly close for payroll (Mod 076 / 077) and the
 * SECO / LUL inspection audit.
 *
 * A collective agreement (CCNL, CCL) plugs in a stricter evaluator by tagging a subclass with 'attendance_tracking.evaluators' after this provider; the
 * resolver uses the last evaluator of a jurisdiction.
 */
final class AttendanceTrackingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(HolidayCalendar::class);
        $this->app->singleton(RetentionPolicyService::class);
        $this->app->singleton(WeeklyRestCalculator::class);
        $this->app->singleton(SwissLaborComplianceEvaluator::class);
        $this->app->singleton(ItalianLaborComplianceEvaluator::class);
        $this->app->tag([SwissLaborComplianceEvaluator::class, ItalianLaborComplianceEvaluator::class], 'attendance_tracking.evaluators');
        $this->app->singleton(LaborComplianceResolver::class, fn ($app): LaborComplianceResolver => new LaborComplianceResolver($app->tagged('attendance_tracking.evaluators')));

        $this->app->bind(ApprovedAbsencePort::class, HrApprovedAbsenceAdapter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'attendance');

        foreach ([
            AttendanceSetting::class, TimeEntryAuditLog::class, VirtualGeofenceSite::class, EmployeeAttendanceProfile::class, AttendanceClockEvent::class,
            DailyAttendanceTimesheet::class, EmployeeTimeBankLedger::class, EmployeeTimeBankTransaction::class, AttendanceCorrectionRequest::class,
            AttendanceMonthlyClosure::class,
        ] as $model) {
            Gate::policy($model, AttendancePolicy::class);
        }
    }
}
