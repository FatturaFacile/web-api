<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\QualityInspection\Http\Controllers\AnalyticsController;
use Modules\QualityInspection\Http\Controllers\ControlPlanController;
use Modules\QualityInspection\Http\Controllers\EightDController;
use Modules\QualityInspection\Http\Controllers\InspectionController;
use Modules\QualityInspection\Http\Controllers\NcrController;

/*
|--------------------------------------------------------------------------
| Quality inspection, NCR and 8D / CAPA (Mod 066 / Issue #200)
|--------------------------------------------------------------------------
| Same module access as the quality management system (module "quality"): every member reads, the roles with write access change. The
| sign-off decisions (concession, disposition, 8D verification) are reserved by the policy to owners, administrators and quality.approve.
*/
Route::prefix('api/v1/quality')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:quality'])
    ->group(function (): void {
        Route::get('inspection-lookups', [ControlPlanController::class, 'lookups'])->name('qi.lookups');

        Route::get('control-plans-aql', [ControlPlanController::class, 'aql'])->name('qi.plans.aql');
        Route::get('control-plans', [ControlPlanController::class, 'index'])->name('qi.plans.index');
        Route::post('control-plans', [ControlPlanController::class, 'store'])->name('qi.plans.store');
        Route::get('control-plans/{id}', [ControlPlanController::class, 'show'])->whereUuid('id')->name('qi.plans.show');
        Route::put('control-plans/{id}', [ControlPlanController::class, 'update'])->whereUuid('id')->name('qi.plans.update');
        Route::delete('control-plans/{id}', [ControlPlanController::class, 'destroy'])->whereUuid('id')->name('qi.plans.destroy');
        Route::post('control-plans/{id}/new-version', [ControlPlanController::class, 'newVersion'])->whereUuid('id')->name('qi.plans.version');

        Route::get('release-check', [InspectionController::class, 'releaseCheck'])->name('qi.release-check');
        Route::get('inspections', [InspectionController::class, 'index'])->name('qi.inspections.index');
        Route::post('inspections', [InspectionController::class, 'store'])->name('qi.inspections.store');
        Route::get('inspections/{id}', [InspectionController::class, 'show'])->whereUuid('id')->name('qi.inspections.show');
        Route::post('inspections/{id}/measurements', [InspectionController::class, 'measurements'])->whereUuid('id')->name('qi.inspections.measurements');
        Route::post('inspections/{id}/evidence', [InspectionController::class, 'evidence'])->whereUuid('id')->name('qi.inspections.evidence');
        Route::post('inspections/{id}/concede', [InspectionController::class, 'concede'])->whereUuid('id')->name('qi.inspections.concede');
        Route::post('inspections/{id}/cancel', [InspectionController::class, 'cancel'])->whereUuid('id')->name('qi.inspections.cancel');
        Route::get('inspections/{id}/certificates', [InspectionController::class, 'certificates'])->whereUuid('id')->name('qi.certificates.index');
        Route::post('inspections/{id}/certificates', [InspectionController::class, 'generateCertificate'])->whereUuid('id')->name('qi.certificates.store');
        Route::get('certificates/{id}/download', [InspectionController::class, 'downloadCertificate'])->whereUuid('id')->name('qi.certificates.download');

        Route::get('ncrs', [NcrController::class, 'index'])->name('qi.ncrs.index');
        Route::post('ncrs', [NcrController::class, 'store'])->name('qi.ncrs.store');
        Route::get('ncrs/{id}', [NcrController::class, 'show'])->whereUuid('id')->name('qi.ncrs.show');
        Route::put('ncrs/{id}', [NcrController::class, 'update'])->whereUuid('id')->name('qi.ncrs.update');
        Route::post('ncrs/{id}/disposition', [NcrController::class, 'disposition'])->whereUuid('id')->name('qi.ncrs.disposition');
        Route::post('ncrs/{id}/close', [NcrController::class, 'close'])->whereUuid('id')->name('qi.ncrs.close');

        Route::get('eight-d', [EightDController::class, 'index'])->name('qi.eight-d.index');
        Route::post('eight-d', [EightDController::class, 'store'])->name('qi.eight-d.store');
        Route::get('eight-d/{id}', [EightDController::class, 'show'])->whereUuid('id')->name('qi.eight-d.show');
        Route::put('eight-d/{id}', [EightDController::class, 'update'])->whereUuid('id')->name('qi.eight-d.update');
        Route::post('eight-d/{id}/ncrs', [EightDController::class, 'linkNcr'])->whereUuid('id')->name('qi.eight-d.ncrs');
        Route::post('eight-d/{id}/actions', [EightDController::class, 'addAction'])->whereUuid('id')->name('qi.eight-d.actions.store');
        Route::put('eight-d/{id}/actions/{actionId}', [EightDController::class, 'updateAction'])->whereUuid(['id', 'actionId'])->name('qi.eight-d.actions.update');
        Route::delete('eight-d/{id}/actions/{actionId}', [EightDController::class, 'removeAction'])->whereUuid(['id', 'actionId'])->name('qi.eight-d.actions.destroy');
        Route::post('eight-d/{id}/advance', [EightDController::class, 'advance'])->whereUuid('id')->name('qi.eight-d.advance');
        Route::post('eight-d/{id}/verify', [EightDController::class, 'verify'])->whereUuid('id')->name('qi.eight-d.verify');

        Route::get('spc-charts', [AnalyticsController::class, 'spc'])->name('qi.spc');
        Route::get('copq-analytics', [AnalyticsController::class, 'copq'])->name('qi.copq');
    });
