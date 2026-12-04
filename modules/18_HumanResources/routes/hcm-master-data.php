<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\HumanResources\Http\Controllers\EmployeeDocumentVersionController;
use Modules\HumanResources\Http\Controllers\EmployeeMasterDataController;
use Modules\HumanResources\Http\Controllers\TimeBankController;

// HCM master data (issue #170). Time bank: employees read their own balance, TimeTrackingPolicy decides the rest, so no
// module access middleware (as the working time routes).
Route::prefix('api/v1/hr/time-bank')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->name('api.v1.hr.time-bank.')
    ->group(function (): void {
        Route::get('/balance', [TimeBankController::class, 'balance'])->name('balance');
        Route::get('/ledger', [TimeBankController::class, 'ledger'])->name('ledger');
        Route::post('/adjustments', [TimeBankController::class, 'adjust'])->name('adjust');
        Route::post('/opening-balance', [TimeBankController::class, 'opening'])->name('opening');
        Route::post('/conversions', [TimeBankController::class, 'convert'])->name('convert');
        Route::post('/time-off', [TimeBankController::class, 'timeOff'])->name('time-off');
        Route::put('/settings/{employeeId}', [TimeBankController::class, 'settings'])->whereUuid('employeeId')->name('settings');
    });

// Employee master data: emergency contacts, residence permits, status periods and document versions (HR module access).
Route::prefix('api/v1/hr')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:hr'])
    ->name('api.v1.hr.')
    ->whereUuid(['id', 'contactId', 'permitId'])
    ->group(function (): void {
        Route::get('/employees/{id}/emergency-contacts', [EmployeeMasterDataController::class, 'contacts'])->name('employees.emergency-contacts.index');
        Route::post('/employees/{id}/emergency-contacts', [EmployeeMasterDataController::class, 'storeContact'])->name('employees.emergency-contacts.store');
        Route::put('/employees/{id}/emergency-contacts/{contactId}', [EmployeeMasterDataController::class, 'updateContact'])->name('employees.emergency-contacts.update');
        Route::delete('/employees/{id}/emergency-contacts/{contactId}', [EmployeeMasterDataController::class, 'destroyContact'])->name('employees.emergency-contacts.destroy');

        Route::get('/employees/{id}/residence-permits', [EmployeeMasterDataController::class, 'permits'])->name('employees.residence-permits.index');
        Route::post('/employees/{id}/residence-permits', [EmployeeMasterDataController::class, 'storePermit'])->name('employees.residence-permits.store');
        Route::put('/employees/{id}/residence-permits/{permitId}', [EmployeeMasterDataController::class, 'updatePermit'])->name('employees.residence-permits.update');
        Route::delete('/employees/{id}/residence-permits/{permitId}', [EmployeeMasterDataController::class, 'destroyPermit'])->name('employees.residence-permits.destroy');

        Route::post('/employees/{id}/suspend', [EmployeeMasterDataController::class, 'suspend'])->name('employees.suspend');
        Route::post('/employees/{id}/reinstate', [EmployeeMasterDataController::class, 'reinstate'])->name('employees.reinstate');
        Route::post('/employees/{id}/parental-leave/start', [EmployeeMasterDataController::class, 'startParentalLeave'])->name('employees.parental-leave.start');
        Route::post('/employees/{id}/parental-leave/end', [EmployeeMasterDataController::class, 'endParentalLeave'])->name('employees.parental-leave.end');

        Route::get('/employee-documents/{id}/versions', [EmployeeDocumentVersionController::class, 'index'])->name('employee-documents.versions.index');
        Route::post('/employee-documents/{id}/versions', [EmployeeDocumentVersionController::class, 'store'])->name('employee-documents.versions.store');
    });
