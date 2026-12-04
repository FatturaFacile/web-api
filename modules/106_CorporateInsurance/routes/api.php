<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\CorporateInsurance\Http\Controllers\ClaimController;
use Modules\CorporateInsurance\Http\Controllers\CoverageController;
use Modules\CorporateInsurance\Http\Controllers\DeferralController;
use Modules\CorporateInsurance\Http\Controllers\DictionaryController;
use Modules\CorporateInsurance\Http\Controllers\PolicyController;
use Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController;

/*
|--------------------------------------------------------------------------
| Corporate insurance and claims (Mod 225 / Issue #471)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/corporate-insurance')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:corporate_insurance'])
    ->name('corporate-insurance.')
    ->group(function (): void {
        Route::get('dictionaries', [DictionaryController::class, 'dictionaries'])->name('dictionaries');
        Route::get('dashboard', [PolicyController::class, 'dashboard'])->name('dashboard');

        // Policies. The fixed paths come before the {id} ones.
        Route::get('policies', [PolicyController::class, 'index'])->name('policies.index');
        Route::post('policies', [PolicyController::class, 'store'])->name('policies.store');
        Route::get('policies/expiring-alerts', [PolicyController::class, 'expiringAlerts'])->name('policies.expiring-alerts');
        Route::get('policies/uncovered-assets-gap', [CoverageController::class, 'gaps'])->name('policies.uncovered-assets-gap');
        Route::get('policies/{id}', [PolicyController::class, 'show'])->whereUuid('id')->name('policies.show');
        Route::put('policies/{id}', [PolicyController::class, 'update'])->whereUuid('id')->name('policies.update');
        Route::delete('policies/{id}', [PolicyController::class, 'destroy'])->whereUuid('id')->name('policies.destroy');

        // Insured assets.
        Route::get('policies/{id}/assets', [CoverageController::class, 'index'])->whereUuid('id')->name('policies.assets.index');
        Route::post('policies/{id}/assets', [CoverageController::class, 'attach'])->whereUuid('id')->name('policies.assets.attach');
        Route::delete('policies/{id}/assets/{linkId}', [CoverageController::class, 'detach'])->whereUuid(['id', 'linkId'])->name('policies.assets.detach');

        // Competence plan (risconti attivi).
        Route::get('policies/{id}/deferrals', [DeferralController::class, 'index'])->whereUuid('id')->name('policies.deferrals.index');
        Route::post('policies/{id}/generate-deferral-schedule', [DeferralController::class, 'generate'])->whereUuid('id')->name('policies.deferrals.generate');
        Route::post('deferrals/post-accounting-entries', [DeferralController::class, 'post'])->name('deferrals.post');

        // Year-end premium adjustments.
        Route::post('premium-adjustments/extract-certified-data', [PremiumAdjustmentController::class, 'extract'])->name('premium-adjustments.extract');
        Route::get('premium-adjustments', [PremiumAdjustmentController::class, 'index'])->name('premium-adjustments.index');
        Route::post('premium-adjustments', [PremiumAdjustmentController::class, 'store'])->name('premium-adjustments.store');
        Route::get('premium-adjustments/{id}', [PremiumAdjustmentController::class, 'show'])->whereUuid('id')->name('premium-adjustments.show');
        Route::put('premium-adjustments/{id}', [PremiumAdjustmentController::class, 'update'])->whereUuid('id')->name('premium-adjustments.update');
        Route::delete('premium-adjustments/{id}', [PremiumAdjustmentController::class, 'destroy'])->whereUuid('id')->name('premium-adjustments.destroy');
        Route::post('premium-adjustments/{id}/certify', [PremiumAdjustmentController::class, 'certify'])->whereUuid('id')->name('premium-adjustments.certify');
        Route::post('premium-adjustments/{id}/submit', [PremiumAdjustmentController::class, 'submit'])->whereUuid('id')->name('premium-adjustments.submit');
        Route::post('premium-adjustments/{id}/settle', [PremiumAdjustmentController::class, 'settle'])->whereUuid('id')->name('premium-adjustments.settle');
        Route::post('premium-adjustments/{id}/post-accrual', [PremiumAdjustmentController::class, 'postAccrual'])->whereUuid('id')->name('premium-adjustments.post-accrual');

        // Claim dossiers.
        Route::get('claims', [ClaimController::class, 'index'])->name('claims.index');
        Route::post('claims', [ClaimController::class, 'store'])->name('claims.store');
        Route::get('claims/{id}', [ClaimController::class, 'show'])->whereUuid('id')->name('claims.show');
        Route::put('claims/{id}', [ClaimController::class, 'update'])->whereUuid('id')->name('claims.update');
        Route::delete('claims/{id}', [ClaimController::class, 'destroy'])->whereUuid('id')->name('claims.destroy');
        Route::post('claims/{id}/appraisal', [ClaimController::class, 'appraise'])->whereUuid('id')->name('claims.appraisal');
        Route::get('claims/{id}/settlement-breakdown', [ClaimController::class, 'breakdown'])->whereUuid('id')->name('claims.breakdown');
        Route::post('claims/{id}/approve', [ClaimController::class, 'approve'])->whereUuid('id')->name('claims.approve');
        Route::post('claims/{id}/reject', [ClaimController::class, 'reject'])->whereUuid('id')->name('claims.reject');
        Route::post('claims/{id}/settle-indemnity', [ClaimController::class, 'settle'])->whereUuid('id')->name('claims.settle');
        Route::get('claims/{id}/costs', [ClaimController::class, 'costs'])->whereUuid('id')->name('claims.costs.index');
        Route::post('claims/{id}/costs', [ClaimController::class, 'addCost'])->whereUuid('id')->name('claims.costs.store');
        Route::delete('claims/{id}/costs/{costId}', [ClaimController::class, 'removeCost'])->whereUuid(['id', 'costId'])->name('claims.costs.destroy');
        Route::post('claims/{id}/attachments', [ClaimController::class, 'upload'])->whereUuid('id')->name('claims.attachments.store');
        Route::get('claims/{id}/attachments/{attachmentId}', [ClaimController::class, 'download'])->whereUuid(['id', 'attachmentId'])->name('claims.attachments.download');
        Route::delete('claims/{id}/attachments/{attachmentId}', [ClaimController::class, 'removeAttachment'])->whereUuid(['id', 'attachmentId'])->name('claims.attachments.destroy');
    });
