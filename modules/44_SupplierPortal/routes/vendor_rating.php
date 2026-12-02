<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierPortal\Http\Controllers\SupplierPortalVendorRatingController;
use Modules\SupplierPortal\Http\Controllers\VendorRatingController;
use Modules\SupplierPortal\Http\Controllers\VendorRatingProfileController;
use Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Internal side of the automated vendor rating (ISO 9001): dashboard, scorecards, snapshot history, recalculation and the
| weight and threshold profile. module.access:supplier_portal decides who reads and writes; the policy reserves changing
| the profile.
*/
Route::prefix('api/v1/supplier-portal/vendor-rating')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:supplier_portal'])
    ->name('api.v1.supplier-portal.vendor-rating.')
    ->where(['supplierId' => $uuid])
    ->group(function (): void {
        Route::get('/dashboard', [VendorRatingController::class, 'index'])->name('dashboard');
        Route::post('/recalculate', [VendorRatingController::class, 'recalculateAll'])->name('recalculate-all');
        Route::get('/profile', [VendorRatingProfileController::class, 'show'])->name('profile.show');
        Route::put('/profile', [VendorRatingProfileController::class, 'update'])->name('profile.update');
        Route::get('/suppliers/{supplierId}', [VendorRatingController::class, 'show'])->name('suppliers.show');
        Route::get('/suppliers/{supplierId}/snapshots', [VendorRatingController::class, 'snapshots'])->name('suppliers.snapshots');
        Route::post('/suppliers/{supplierId}/recalculate', [VendorRatingController::class, 'recalculate'])->name('suppliers.recalculate');
    });

/*
| Supplier side: the supplier reads only its own rating; the token identifies it, nothing in the request can select another.
*/
Route::prefix('api/v1/supplier-self-service')
    ->middleware(['api', 'locale', 'throttle:60,1', AuthenticateSupplierPortal::class])
    ->name('api.v1.supplier-self-service.')
    ->group(function (): void {
        Route::get('/vendor-rating', [SupplierPortalVendorRatingController::class, 'show'])->name('vendor-rating');
    });
