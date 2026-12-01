<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ConsignmentStock\Http\Controllers\AgreementController;
use Modules\ConsignmentStock\Http\Controllers\ConsumptionController;
use Modules\ConsignmentStock\Http\Controllers\LotPositionController;
use Modules\ConsignmentStock\Http\Controllers\ReportController;

/*
|--------------------------------------------------------------------------
| Consignment stock, goods on approval and call-off stock (Mod 186 / Issue #432)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/consignment-stock')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:consignment_stock'])
    ->group(function (): void {
        Route::get('dashboard', [ReportController::class, 'dashboard'])->name('consignment-stock.dashboard');
        Route::get('valuation', [ReportController::class, 'valuation'])->name('consignment-stock.valuation');
        Route::get('replenishment-suggestions', [ReportController::class, 'replenishment'])->name('consignment-stock.replenishment');
        Route::get('register', [ReportController::class, 'register'])->name('consignment-stock.register');
        Route::get('register/export', [ReportController::class, 'export'])->name('consignment-stock.register.export');

        Route::get('agreements', [AgreementController::class, 'index'])->name('consignment-stock.agreements.index');
        Route::post('agreements', [AgreementController::class, 'store'])->name('consignment-stock.agreements.store');
        Route::get('agreements/{id}', [AgreementController::class, 'show'])->whereUuid('id')->name('consignment-stock.agreements.show');
        Route::put('agreements/{id}', [AgreementController::class, 'update'])->whereUuid('id')->name('consignment-stock.agreements.update');
        Route::delete('agreements/{id}', [AgreementController::class, 'destroy'])->whereUuid('id')->name('consignment-stock.agreements.destroy');
        Route::post('agreements/{id}/dispatch', [AgreementController::class, 'dispatch'])->whereUuid('id')->name('consignment-stock.agreements.dispatch');
        Route::post('agreements/{id}/returns', [AgreementController::class, 'returns'])->whereUuid('id')->name('consignment-stock.agreements.returns');
        Route::post('agreements/{id}/replenish', [AgreementController::class, 'replenish'])->whereUuid('id')->name('consignment-stock.agreements.replenish');
        Route::post('agreements/{id}/consumption/preview', [ConsumptionController::class, 'preview'])->whereUuid('id')->name('consignment-stock.consumption.preview');
        Route::post('agreements/{id}/consumption', [ConsumptionController::class, 'store'])->whereUuid('id')->name('consignment-stock.consumption.store');

        Route::get('lots', [LotPositionController::class, 'index'])->name('consignment-stock.lots.index');
        Route::post('lots/{id}/force-invoice', [LotPositionController::class, 'forceInvoice'])->whereUuid('id')->name('consignment-stock.lots.force-invoice');

        Route::get('declarations', [ConsumptionController::class, 'index'])->name('consignment-stock.declarations.index');
    });
