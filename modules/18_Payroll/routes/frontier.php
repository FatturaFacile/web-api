<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Payroll\Http\Controllers\FrontierCrossBorderController;
use Modules\Payroll\Models\PayrollRun;

// Cross-border (IT-CH) frontier workers, issue #289. Read access to the payroll is checked before validation, as in the
// other payroll routes; the controller then asks for the ability of each action.
Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:payroll', 'can:viewAny,'.PayrollRun::class])
    ->name('api.v1.frontier.')
    ->where(['employeeId' => '[0-9a-fA-F-]{36}', 'payslipId' => '[0-9a-fA-F-]{36}'])
    ->group(function (): void {
        Route::get('/employees/{employeeId}/frontier-profile', [FrontierCrossBorderController::class, 'showProfile'])->name('profile.show');
        Route::put('/employees/{employeeId}/frontier-profile', [FrontierCrossBorderController::class, 'saveProfile'])->name('profile.save');

        Route::prefix('frontier-workers')->group(function (): void {
            Route::get('/border-municipalities', [FrontierCrossBorderController::class, 'municipalities'])->name('municipalities.index');
            Route::post('/border-municipalities', [FrontierCrossBorderController::class, 'saveMunicipality'])->name('municipalities.save');
            Route::get('/telework-dashboard', [FrontierCrossBorderController::class, 'dashboard'])->name('telework.dashboard');
            Route::get('/municipal-compensation', [FrontierCrossBorderController::class, 'municipalCompensation'])->name('municipal-compensation.show');
            Route::get('/municipal-compensation-export', [FrontierCrossBorderController::class, 'municipalCompensationExport'])->name('municipal-compensation.export');
            Route::post('/tax-simulations/art165', [FrontierCrossBorderController::class, 'simulate'])->name('tax-simulations.art165');

            Route::get('/{employeeId}/telework-logs', [FrontierCrossBorderController::class, 'logs'])->name('telework.logs.index');
            Route::put('/{employeeId}/telework-logs', [FrontierCrossBorderController::class, 'saveLogs'])->name('telework.logs.save');
            Route::post('/{employeeId}/telework-logs/import-attendance', [FrontierCrossBorderController::class, 'importAttendance'])->name('telework.logs.import-attendance');
            Route::post('/{employeeId}/telework-requests/validate', [FrontierCrossBorderController::class, 'validateRequest'])->name('telework.requests.validate');
            Route::post('/{employeeId}/telework-notices', [FrontierCrossBorderController::class, 'sendNotice'])->name('telework.notices.store');
            Route::get('/{employeeId}/payslips/{payslipId}/cross-border-breakdown', [FrontierCrossBorderController::class, 'payslipBreakdown'])->name('payslips.breakdown');
            Route::get('/{employeeId}/tax-statement-art165', [FrontierCrossBorderController::class, 'statement'])->name('statement.show');
            Route::post('/{employeeId}/tax-statement-art165', [FrontierCrossBorderController::class, 'freezeStatement'])->name('statement.freeze');
            Route::get('/{employeeId}/tax-statement-art165/pdf', [FrontierCrossBorderController::class, 'statementPdf'])->name('statement.pdf');
            Route::get('/{employeeId}/salary-certificate', [FrontierCrossBorderController::class, 'certificate'])->name('certificate.show');
            Route::get('/{employeeId}/salary-certificate/pdf', [FrontierCrossBorderController::class, 'certificatePdf'])->name('certificate.pdf');
            Route::get('/{employeeId}/attendance-attestation', [FrontierCrossBorderController::class, 'attestation'])->name('attestation.show');
            Route::get('/{employeeId}/attendance-attestation/pdf', [FrontierCrossBorderController::class, 'attestationPdf'])->name('attestation.pdf');
        });
    });
