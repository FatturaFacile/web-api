<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\AttendanceTracking\Http\Controllers\ApprovalController;
use Modules\AttendanceTracking\Http\Controllers\AttendanceSettingController;
use Modules\AttendanceTracking\Http\Controllers\AuditExportController;
use Modules\AttendanceTracking\Http\Controllers\AuditLogController;
use Modules\AttendanceTracking\Http\Controllers\ClockController;
use Modules\AttendanceTracking\Http\Controllers\CorrectionController;
use Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController;
use Modules\AttendanceTracking\Http\Controllers\ManualEntryController;
use Modules\AttendanceTracking\Http\Controllers\PresenceController;
use Modules\AttendanceTracking\Http\Controllers\ProfileController;
use Modules\AttendanceTracking\Http\Controllers\TerminalController;
use Modules\AttendanceTracking\Http\Controllers\TimesheetController;

/*
|--------------------------------------------------------------------------
| Attendance and time tracking (Mod 072 / Issue #172 & Issue #10)
|--------------------------------------------------------------------------
| attendance_self: every employee clocks, reads the own timesheet and time bank and files corrections. The personnel office (attendance) reads
| the time of any employee through the same endpoints (employee_id), decides corrections, closes the month, manages sites, profiles and
| exports the audit. Kiosk and hardware terminals carry no user: the token of their site authenticates them.
*/

Route::prefix('api/v1/attendance')->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])->group(function (): void {
    Route::middleware('module.access:attendance_self')->group(function (): void {
        Route::get('status', [ClockController::class, 'status'])->name('attendance.status');
        Route::get('sites', [ClockController::class, 'sites'])->name('attendance.sites');
        Route::get('settings', [AttendanceSettingController::class, 'show'])->name('attendance.settings.show');
        Route::post('clock', [ClockController::class, 'clock'])->name('attendance.clock');
        Route::post('clock-in', [ClockController::class, 'clockIn'])->name('attendance.clock-in');
        Route::post('clock-out', [ClockController::class, 'clockOut'])->name('attendance.clock-out');
        Route::post('break-start', [ClockController::class, 'breakStart'])->name('attendance.break-start');
        Route::post('break-end', [ClockController::class, 'breakEnd'])->name('attendance.break-end');
        Route::post('gps-consent', [ClockController::class, 'acceptGpsConsent'])->name('attendance.gps-consent');
        Route::post('simplified-daily', [ClockController::class, 'simplifiedDaily'])->name('attendance.simplified-daily');
        Route::get('timesheets/monthly', [TimesheetController::class, 'monthly'])->name('attendance.timesheets.monthly');
        Route::get('timesheets/daily/{workDate}', [TimesheetController::class, 'daily'])->where('workDate', '\d{4}-\d{2}-\d{2}')->name('attendance.timesheets.daily');
        Route::get('time-bank/{employeeId}', [TimesheetController::class, 'timeBank'])->where('employeeId', 'me|[0-9a-fA-F-]{36}')->name('attendance.time-bank');
        Route::get('time-bank/{employeeId}/ledger', [TimesheetController::class, 'timeBankLedger'])->where('employeeId', 'me|[0-9a-fA-F-]{36}')->name('attendance.time-bank.ledger');
        Route::get('corrections', [CorrectionController::class, 'index'])->name('attendance.corrections.index');
        Route::post('corrections', [CorrectionController::class, 'store'])->name('attendance.corrections.store');
        Route::get('audit-logs', [AuditLogController::class, 'index'])->name('attendance.audit-logs.index');
    });

    Route::middleware('module.access:attendance')->group(function (): void {
        Route::put('settings', [AttendanceSettingController::class, 'update'])->name('attendance.settings.update');
        Route::get('approvals', [ApprovalController::class, 'index'])->name('attendance.approvals');
        Route::get('presence', [PresenceController::class, 'index'])->name('attendance.presence');
        Route::post('manual-entry', [ManualEntryController::class, 'store'])->name('attendance.manual-entry');
        Route::post('corrections/{id}/approve', [CorrectionController::class, 'approve'])->whereUuid('id')->name('attendance.corrections.approve');
        Route::post('corrections/{id}/reject', [CorrectionController::class, 'reject'])->whereUuid('id')->name('attendance.corrections.reject');
        Route::post('timesheets/monthly-close', [TimesheetController::class, 'monthlyClose'])->name('attendance.timesheets.monthly-close');
        Route::post('timesheets/{id}/validate', [TimesheetController::class, 'validateDay'])->whereUuid('id')->name('attendance.timesheets.validate');
        Route::post('time-bank/{employeeId}/adjustments', [TimesheetController::class, 'adjustTimeBank'])->whereUuid('employeeId')->name('attendance.time-bank.adjustments');
        Route::get('audit-export', [AuditExportController::class, 'export'])->name('attendance.audit-export');
        Route::get('exports/lul', [AuditExportController::class, 'exportLul'])->name('attendance.exports.lul');
        Route::get('exports/seco', [AuditExportController::class, 'exportSeco'])->name('attendance.exports.seco');

        Route::get('geofence-sites', [GeofenceSiteController::class, 'index'])->name('attendance.geofence-sites.index');
        Route::post('geofence-sites', [GeofenceSiteController::class, 'store'])->name('attendance.geofence-sites.store');
        Route::get('geofence-sites/{id}', [GeofenceSiteController::class, 'show'])->whereUuid('id')->name('attendance.geofence-sites.show');
        Route::put('geofence-sites/{id}', [GeofenceSiteController::class, 'update'])->whereUuid('id')->name('attendance.geofence-sites.update');
        Route::delete('geofence-sites/{id}', [GeofenceSiteController::class, 'destroy'])->whereUuid('id')->name('attendance.geofence-sites.destroy');
        Route::post('geofence-sites/{id}/kiosk-token', [GeofenceSiteController::class, 'issueKioskToken'])->whereUuid('id')->name('attendance.geofence-sites.kiosk-token.issue');
        Route::delete('geofence-sites/{id}/kiosk-token', [GeofenceSiteController::class, 'revokeKioskToken'])->whereUuid('id')->name('attendance.geofence-sites.kiosk-token.revoke');

        Route::get('profiles', [ProfileController::class, 'index'])->name('attendance.profiles.index');
        Route::get('profiles/{employeeId}', [ProfileController::class, 'show'])->whereUuid('employeeId')->name('attendance.profiles.show');
        Route::put('profiles/{employeeId}', [ProfileController::class, 'save'])->whereUuid('employeeId')->name('attendance.profiles.save');
    });
});

// Kiosk tablets and hardware badge terminals: no user, the token of the site authenticates the request and fixes the company.
Route::prefix('api/v1/attendance')->middleware(['api', 'throttle:240,1', 'locale'])->group(function (): void {
    Route::post('terminals/events', [TerminalController::class, 'events'])->name('attendance.terminals.events');
    Route::post('kiosk/clock', [TerminalController::class, 'kioskClock'])->name('attendance.kiosk.clock');
});
