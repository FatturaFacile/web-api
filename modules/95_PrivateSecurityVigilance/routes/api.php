<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController;
use Modules\PrivateSecurityVigilance\Http\Controllers\AlertController;
use Modules\PrivateSecurityVigilance\Http\Controllers\BillingController;
use Modules\PrivateSecurityVigilance\Http\Controllers\ContractController;
use Modules\PrivateSecurityVigilance\Http\Controllers\DashboardController;
use Modules\PrivateSecurityVigilance\Http\Controllers\GuardController;
use Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController;
use Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController;

/*
|--------------------------------------------------------------------------
| Private security and vigilance (Mod 282 / Issue #528)
|--------------------------------------------------------------------------
| Reads sit behind the module "private_security_vigilance". Every write sits behind the granular module of its area (guards, licenses, shifts, dispatch,
| field operations, billing), so a role can be granted one area without the others (config/permissions.php).
*/
Route::prefix('api/v1/private-security')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->group(function (): void {
        Route::middleware('module.access:private_security_vigilance')->group(function (): void {
            Route::get('dashboard', [DashboardController::class, 'dashboard'])->name('private-security.dashboard');
            Route::get('compliance-matrix', [DashboardController::class, 'matrix'])->name('private-security.compliance-matrix');

            Route::get('security-guards', [GuardController::class, 'index'])->name('private-security.guards.index');
            Route::get('security-guards/{id}', [GuardController::class, 'show'])->whereUuid('id')->name('private-security.guards.show');
            Route::get('security-guards/{id}/eligibility', [GuardController::class, 'eligibility'])->whereUuid('id')->name('private-security.guards.eligibility');

            Route::get('guard-shifts', [ShiftController::class, 'index'])->name('private-security.shifts.index');
            Route::get('guard-shifts/{id}', [ShiftController::class, 'show'])->whereUuid('id')->name('private-security.shifts.show');
            Route::get('guard-shifts/{id}/patrol-progress', [ShiftController::class, 'patrolProgress'])->whereUuid('id')->name('private-security.shifts.patrol-progress');

            Route::get('patrol-tours', [PatrolController::class, 'index'])->name('private-security.tours.index');
            Route::get('patrol-tours/{id}', [PatrolController::class, 'show'])->whereUuid('id')->name('private-security.tours.show');
            Route::get('patrol-scans', [PatrolController::class, 'scans'])->name('private-security.scans.index');

            Route::get('alarm-interventions', [AlarmController::class, 'index'])->name('private-security.alarms.index');
            Route::get('alarm-interventions/{id}', [AlarmController::class, 'show'])->whereUuid('id')->name('private-security.alarms.show');

            Route::get('vigilance-contracts', [ContractController::class, 'index'])->name('private-security.contracts.index');
            Route::get('vigilance-contracts/{id}', [ContractController::class, 'show'])->whereUuid('id')->name('private-security.contracts.show');
            Route::get('sites', [ContractController::class, 'sites'])->name('private-security.sites.index');

            Route::get('alerts', [AlertController::class, 'index'])->name('private-security.alerts.index');
        });

        // Roster management.
        Route::middleware('module.access:private_security_guards')->group(function (): void {
            Route::post('security-guards', [GuardController::class, 'store'])->name('private-security.guards.store');
            Route::put('security-guards/{id}', [GuardController::class, 'update'])->whereUuid('id')->name('private-security.guards.update');
            Route::delete('security-guards/{id}', [GuardController::class, 'destroy'])->whereUuid('id')->name('private-security.guards.destroy');
            Route::post('sites', [ContractController::class, 'storeSite'])->name('private-security.sites.store');
            Route::put('sites/{id}', [ContractController::class, 'updateSite'])->whereUuid('id')->name('private-security.sites.update');
        });

        // Regulatory documents (decree, carry licence, medical certificate, shooting range qualification).
        Route::middleware('module.access:private_security_licenses')->group(function (): void {
            Route::post('security-guards/{id}/firearm-licenses', [GuardController::class, 'storeLicense'])->whereUuid('id')->name('private-security.licenses.store');
            Route::put('security-guards/{id}/firearm-licenses/{licenseId}', [GuardController::class, 'updateLicense'])->whereUuid(['id', 'licenseId'])->name('private-security.licenses.update');
            Route::delete('security-guards/{id}/firearm-licenses/{licenseId}', [GuardController::class, 'destroyLicense'])->whereUuid(['id', 'licenseId'])->name('private-security.licenses.destroy');
        });

        // Shift planning and the patrol tour definitions.
        Route::middleware('module.access:private_security_shifts')->group(function (): void {
            Route::post('guard-shifts', [ShiftController::class, 'store'])->name('private-security.shifts.store');
            Route::put('guard-shifts/{id}', [ShiftController::class, 'update'])->whereUuid('id')->name('private-security.shifts.update');
            Route::delete('guard-shifts/{id}', [ShiftController::class, 'destroy'])->whereUuid('id')->name('private-security.shifts.destroy');
            Route::post('patrol-tours', [PatrolController::class, 'store'])->name('private-security.tours.store');
            Route::put('patrol-tours/{id}', [PatrolController::class, 'update'])->whereUuid('id')->name('private-security.tours.update');
            Route::delete('patrol-tours/{id}', [PatrolController::class, 'destroy'])->whereUuid('id')->name('private-security.tours.destroy');
        });

        // Field operations: the guard terminal (scans, man-down, shift start / end) and the intervention steps on site.
        Route::middleware('module.access:private_security_field')->group(function (): void {
            Route::post('patrol-scans', [PatrolController::class, 'recordScans'])->name('private-security.scans.store');
            Route::post('guard-shifts/{id}/status', [ShiftController::class, 'status'])->whereUuid('id')->name('private-security.shifts.status');
            Route::post('guard-shifts/{id}/man-down', [ShiftController::class, 'manDown'])->whereUuid('id')->name('private-security.shifts.man-down');
            Route::post('alarm-interventions/{id}/arrive', [AlarmController::class, 'arrive'])->whereUuid('id')->name('private-security.alarms.arrive');
            Route::post('alarm-interventions/{id}/close', [AlarmController::class, 'close'])->whereUuid('id')->name('private-security.alarms.close');
            Route::post('alarm-interventions/{id}/sign', [AlarmController::class, 'sign'])->whereUuid('id')->name('private-security.alarms.sign');
        });

        // Central operations room: alarm reception and dispatch, alert and man-down acknowledgement, missed checkpoint evaluation.
        Route::middleware('module.access:private_security_dispatch')->group(function (): void {
            Route::post('alarm-interventions', [AlarmController::class, 'store'])->name('private-security.alarms.store');
            Route::put('alarm-interventions/{id}', [AlarmController::class, 'update'])->whereUuid('id')->name('private-security.alarms.update');
            Route::post('alarm-interventions/{id}/dispatch', [AlarmController::class, 'dispatch'])->whereUuid('id')->name('private-security.alarms.dispatch');
            Route::post('guard-shifts/{id}/man-down/acknowledge', [ShiftController::class, 'acknowledgeManDown'])->whereUuid('id')->name('private-security.shifts.man-down.acknowledge');
            Route::post('alerts/{id}/acknowledge', [AlertController::class, 'acknowledge'])->whereUuid('id')->name('private-security.alerts.acknowledge');
            Route::post('patrol-tours/evaluate-missed', [PatrolController::class, 'evaluateMissed'])->name('private-security.tours.evaluate-missed');
        });

        // Contracts and period billing.
        Route::middleware('module.access:private_security_billing')->group(function (): void {
            Route::post('vigilance-contracts', [ContractController::class, 'store'])->name('private-security.contracts.store');
            Route::put('vigilance-contracts/{id}', [ContractController::class, 'update'])->whereUuid('id')->name('private-security.contracts.update');
            Route::delete('vigilance-contracts/{id}', [ContractController::class, 'destroy'])->whereUuid('id')->name('private-security.contracts.destroy');
            Route::post('billing/generate', [BillingController::class, 'generate'])->name('private-security.billing.generate');
        });

        // The dry run changes nothing: read access of the billing module is enough.
        Route::post('billing/preview', [BillingController::class, 'preview'])->middleware('module.access:private_security_billing,read')->name('private-security.billing.preview');
    });
