<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierMaster\Http\Controllers\CertificationController;
use Modules\SupplierMaster\Http\Controllers\ExportController;
use Modules\SupplierMaster\Http\Controllers\LookupController;
use Modules\SupplierMaster\Http\Controllers\OnboardingController;
use Modules\SupplierMaster\Http\Controllers\RatingController;
use Modules\SupplierMaster\Http\Controllers\SettingsController;
use Modules\SupplierMaster\Http\Controllers\SupplierMasterController;

/*
|--------------------------------------------------------------------------
| Supplier master, qualification and vendor rating (Mod 043 / Issue #339)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/procurement/supplier-master')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:procurement'])
    ->group(function (): void {
        Route::get('settings', [SettingsController::class, 'show'])->name('supplier-master.settings.show');
        Route::put('settings', [SettingsController::class, 'update'])->name('supplier-master.settings.update');

        Route::get('export', [ExportController::class, 'export'])->name('supplier-master.export');
        Route::get('certification-types', [CertificationController::class, 'catalog'])->name('supplier-master.certification-types');
        Route::post('validate-identifier', [SupplierMasterController::class, 'validateIdentifier'])->name('supplier-master.validate-identifier');
        Route::post('lookups/zefix', [LookupController::class, 'zefix'])->name('supplier-master.lookups.zefix');
        Route::post('lookups/vies', [LookupController::class, 'vies'])->name('supplier-master.lookups.vies');
        Route::post('ratings/recalculate', [RatingController::class, 'recalculateAll'])->name('supplier-master.ratings.recalculate-all');

        Route::get('suppliers', [SupplierMasterController::class, 'index'])->name('supplier-master.suppliers.index');
        Route::get('suppliers/{id}/profile', [SupplierMasterController::class, 'show'])->whereUuid('id')->name('supplier-master.suppliers.profile');
        Route::put('suppliers/{id}/profile', [SupplierMasterController::class, 'update'])->whereUuid('id')->name('supplier-master.suppliers.profile.update');

        Route::get('suppliers/{id}/certifications', [CertificationController::class, 'index'])->whereUuid('id')->name('supplier-master.certifications.index');
        Route::post('suppliers/{id}/certifications', [CertificationController::class, 'store'])->whereUuid('id')->name('supplier-master.certifications.store');
        Route::put('certifications/{id}', [CertificationController::class, 'update'])->whereUuid('id')->name('supplier-master.certifications.update');
        Route::post('certifications/{id}/verify', [CertificationController::class, 'verify'])->whereUuid('id')->name('supplier-master.certifications.verify');
        Route::delete('certifications/{id}', [CertificationController::class, 'destroy'])->whereUuid('id')->name('supplier-master.certifications.destroy');

        Route::get('suppliers/{id}/onboarding', [OnboardingController::class, 'show'])->whereUuid('id')->name('supplier-master.onboarding.show');
        Route::post('suppliers/{id}/onboarding', [OnboardingController::class, 'start'])->whereUuid('id')->name('supplier-master.onboarding.start');
        Route::put('onboardings/{id}/answers', [OnboardingController::class, 'saveAnswers'])->whereUuid('id')->name('supplier-master.onboarding.answers');
        Route::post('onboardings/{id}/submit', [OnboardingController::class, 'submit'])->whereUuid('id')->name('supplier-master.onboarding.submit');
        Route::post('onboardings/{id}/decision', [OnboardingController::class, 'decide'])->whereUuid('id')->name('supplier-master.onboarding.decide');

        Route::get('suppliers/{id}/rating', [RatingController::class, 'show'])->whereUuid('id')->name('supplier-master.rating.show');
        Route::get('suppliers/{id}/rating/history', [RatingController::class, 'history'])->whereUuid('id')->name('supplier-master.rating.history');
        Route::post('suppliers/{id}/rating/recalculate', [RatingController::class, 'recalculate'])->whereUuid('id')->name('supplier-master.rating.recalculate');
        Route::get('suppliers/{id}/po-eligibility', [RatingController::class, 'eligibility'])->whereUuid('id')->name('supplier-master.eligibility');
        Route::get('suppliers/{id}/overrides', [RatingController::class, 'overrides'])->whereUuid('id')->name('supplier-master.overrides.index');
        Route::post('suppliers/{id}/overrides', [RatingController::class, 'grantOverride'])->whereUuid('id')->name('supplier-master.overrides.store');
        Route::post('overrides/{id}/revoke', [RatingController::class, 'revokeOverride'])->whereUuid('id')->name('supplier-master.overrides.revoke');
    });
