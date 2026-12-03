<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\LeaveManagement\Http\Controllers\DepartmentCalendarController;
use Modules\LeaveManagement\Http\Controllers\HolidayCalendarController;
use Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController;
use Modules\LeaveManagement\Http\Controllers\LeaveApprovalController;
use Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController;
use Modules\LeaveManagement\Http\Controllers\LeaveRequestController;

/*
|--------------------------------------------------------------------------
| Leave, Permits & Absences Management (Mod 074 / Issue #174)
|--------------------------------------------------------------------------
| CH (26 Cantons, Art. 329a/329b CO, IJM/KTG, LAINF/SUVA, IPG/EO) &
| IT (Ferie, ROL, Ex-Festività, INPS PUC, INAIL, Legge 104, Comporto).
*/
Route::prefix('api/v1/leave-management')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->group(function (): void {
        Route::middleware('module.access:leave_management,read')->group(function (): void {
            Route::get('holidays/catalog', [HolidayCalendarController::class, 'catalog'])->name('leave-management.holidays.catalog');
            Route::get('holiday-calendars', [HolidayCalendarController::class, 'index'])->name('leave-management.holiday-calendars.index');

            Route::get('policies', [LeaveEntitlementPolicyController::class, 'index'])->name('leave-management.policies.index');

            Route::get('ledgers', [LeaveAccrualLedgerController::class, 'index'])->name('leave-management.ledgers.index');
            Route::get('comporto-curtailment', [LeaveAccrualLedgerController::class, 'evaluateComportoOrCurtailment'])->name('leave-management.comporto-curtailment');
            Route::get('integrations/payroll-summary', [LeaveAccrualLedgerController::class, 'payrollSummary'])->name('leave-management.integrations.payroll-summary');

            Route::get('requests', [LeaveRequestController::class, 'index'])->name('leave-management.requests.index');
            Route::get('requests/{id}', [LeaveRequestController::class, 'show'])->whereUuid('id')->name('leave-management.requests.show');

            Route::get('approval-chains', [LeaveApprovalController::class, 'chains'])->name('leave-management.approval-chains.index');
            Route::get('requests/{id}/approval-steps', [LeaveApprovalController::class, 'steps'])->whereUuid('id')->name('leave-management.requests.approval-steps');
            Route::get('approvals/pending', [LeaveApprovalController::class, 'pending'])->name('leave-management.approvals.pending');
            Route::get('approval-delegations', [LeaveApprovalController::class, 'delegations'])->name('leave-management.approval-delegations.index');

            Route::get('department-calendar', [DepartmentCalendarController::class, 'gantt'])->name('leave-management.department-calendar');
            Route::get('staffing-thresholds', [DepartmentCalendarController::class, 'thresholds'])->name('leave-management.staffing-thresholds.index');
        });

        Route::middleware('module.access:leave_management')->group(function (): void {
            Route::post('holiday-calendars', [HolidayCalendarController::class, 'store'])->name('leave-management.holiday-calendars.store');
            Route::put('holiday-calendars/{id}', [HolidayCalendarController::class, 'update'])->whereUuid('id')->name('leave-management.holiday-calendars.update');
            Route::delete('holiday-calendars/{id}', [HolidayCalendarController::class, 'destroy'])->whereUuid('id')->name('leave-management.holiday-calendars.destroy');

            Route::post('policies', [LeaveEntitlementPolicyController::class, 'store'])->name('leave-management.policies.store');
            Route::put('policies/{id}', [LeaveEntitlementPolicyController::class, 'update'])->whereUuid('id')->name('leave-management.policies.update');
            Route::delete('policies/{id}', [LeaveEntitlementPolicyController::class, 'destroy'])->whereUuid('id')->name('leave-management.policies.destroy');

            Route::post('ledgers/calculate-monthly', [LeaveAccrualLedgerController::class, 'calculateMonthly'])->name('leave-management.ledgers.calculate-monthly');

            Route::post('requests', [LeaveRequestController::class, 'store'])->name('leave-management.requests.store');
            Route::post('requests/sick-inps', [LeaveRequestController::class, 'registerSickInps'])->name('leave-management.requests.sick-inps');
            Route::post('requests/{id}/approve', [LeaveRequestController::class, 'approve'])->whereUuid('id')->name('leave-management.requests.approve');
            Route::post('requests/{id}/reject', [LeaveRequestController::class, 'reject'])->whereUuid('id')->name('leave-management.requests.reject');
            Route::post('requests/{id}/cancel', [LeaveRequestController::class, 'cancel'])->whereUuid('id')->name('leave-management.requests.cancel');

            Route::post('approval-chains', [LeaveApprovalController::class, 'storeChain'])->name('leave-management.approval-chains.store');
            Route::put('approval-chains/{id}', [LeaveApprovalController::class, 'updateChain'])->whereUuid('id')->name('leave-management.approval-chains.update');
            Route::delete('approval-chains/{id}', [LeaveApprovalController::class, 'destroyChain'])->whereUuid('id')->name('leave-management.approval-chains.destroy');
            Route::post('requests/{id}/decisions', [LeaveApprovalController::class, 'decide'])->whereUuid('id')->name('leave-management.requests.decisions');
            Route::post('approval-delegations', [LeaveApprovalController::class, 'storeDelegation'])->name('leave-management.approval-delegations.store');
            Route::delete('approval-delegations/{id}', [LeaveApprovalController::class, 'revokeDelegation'])->whereUuid('id')->name('leave-management.approval-delegations.destroy');

            Route::put('staffing-thresholds/{departmentId}', [DepartmentCalendarController::class, 'upsertThreshold'])->whereUuid('departmentId')->name('leave-management.staffing-thresholds.upsert');
        });
    });
