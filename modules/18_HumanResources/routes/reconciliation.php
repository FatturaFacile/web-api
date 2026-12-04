<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\HumanResources\Http\Controllers\HcmDashboardController;
use Modules\HumanResources\Http\Controllers\PayrollReconciliationController;

// Monthly payroll reconciliation (quadratura) and the HCM dashboard: module access `hr` like the time closing endpoints.
Route::prefix('api/v1/hr')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:hr'])
    ->name('api.v1.hr.')
    ->group(function (): void {
        Route::get('/payroll-reconciliation/{year}/{month}', [PayrollReconciliationController::class, 'show'])
            ->whereNumber(['year', 'month'])->name('payroll-reconciliation.show');
        Route::post('/payroll-reconciliation/{year}/{month}/lock', [PayrollReconciliationController::class, 'lock'])
            ->whereNumber(['year', 'month'])->name('payroll-reconciliation.lock');
        Route::get('/payroll-reconciliation/{year}/{month}/export', [PayrollReconciliationController::class, 'export'])
            ->whereNumber(['year', 'month'])->name('payroll-reconciliation.export');
        Route::get('/hcm-dashboard', [HcmDashboardController::class, 'show'])->name('hcm-dashboard.show');
    });
