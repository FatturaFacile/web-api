<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\EyewearManufacturing\Http\Controllers\BomController;
use Modules\EyewearManufacturing\Http\Controllers\ComplianceController;
use Modules\EyewearManufacturing\Http\Controllers\LotController;
use Modules\EyewearManufacturing\Http\Controllers\ModelController;
use Modules\EyewearManufacturing\Http\Controllers\OverviewController;
use Modules\EyewearManufacturing\Http\Controllers\SampleBagController;
use Modules\EyewearManufacturing\Http\Controllers\TradeFairController;
use Modules\EyewearManufacturing\Http\Controllers\VariantController;

/*
|--------------------------------------------------------------------------
| Eyewear manufacturing, subcontracting, sample bags and UDI (Mod 378 / Issue #624)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/eyewear')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:eyewear'])
    ->group(function (): void {
        Route::get('dashboard/stats', [OverviewController::class, 'stats'])->name('eyewear.dashboard.stats');
        Route::get('reference', [OverviewController::class, 'reference'])->name('eyewear.reference');
        Route::get('work-in-progress', [OverviewController::class, 'workInProgress'])->name('eyewear.wip');

        Route::get('models', [ModelController::class, 'index'])->name('eyewear.models.index');
        Route::post('models', [ModelController::class, 'store'])->name('eyewear.models.store');
        Route::get('models/{id}', [ModelController::class, 'show'])->whereUuid('id')->name('eyewear.models.show');
        Route::put('models/{id}', [ModelController::class, 'update'])->whereUuid('id')->name('eyewear.models.update');
        Route::delete('models/{id}', [ModelController::class, 'destroy'])->whereUuid('id')->name('eyewear.models.destroy');
        Route::post('models/{id}/calibers', [ModelController::class, 'addCaliber'])->whereUuid('id')->name('eyewear.calibers.store');
        Route::delete('calibers/{id}', [ModelController::class, 'destroyCaliber'])->whereUuid('id')->name('eyewear.calibers.destroy');
        Route::post('models/{id}/colorways', [ModelController::class, 'storeColorway'])->whereUuid('id')->name('eyewear.colorways.store');
        Route::put('colorways/{id}', [ModelController::class, 'updateColorway'])->whereUuid('id')->name('eyewear.colorways.update');
        Route::delete('colorways/{id}', [ModelController::class, 'destroyColorway'])->whereUuid('id')->name('eyewear.colorways.destroy');

        Route::get('variants', [VariantController::class, 'index'])->name('eyewear.variants.index');
        Route::post('models/{id}/variants/generate', [VariantController::class, 'generate'])->whereUuid('id')->name('eyewear.variants.generate');
        Route::post('models/{id}/laser-preview', [VariantController::class, 'laserPreview'])->whereUuid('id')->name('eyewear.laser-preview');
        Route::put('variants/{id}', [VariantController::class, 'update'])->whereUuid('id')->name('eyewear.variants.update');

        Route::get('models/{id}/bom-rules', [BomController::class, 'index'])->whereUuid('id')->name('eyewear.bom-rules.index');
        Route::get('models/{id}/bom-matrix', [BomController::class, 'matrix'])->whereUuid('id')->name('eyewear.bom-matrix');
        Route::post('models/{id}/bom-rules', [BomController::class, 'store'])->whereUuid('id')->name('eyewear.bom-rules.store');
        Route::put('bom-rules/{id}', [BomController::class, 'update'])->whereUuid('id')->name('eyewear.bom-rules.update');
        Route::delete('bom-rules/{id}', [BomController::class, 'destroy'])->whereUuid('id')->name('eyewear.bom-rules.destroy');

        Route::get('lots', [LotController::class, 'index'])->name('eyewear.lots.index');
        Route::post('lots/explode', [LotController::class, 'explode'])->name('eyewear.lots.explode');
        Route::post('lots', [LotController::class, 'store'])->name('eyewear.lots.store');
        Route::get('lots/{id}', [LotController::class, 'show'])->whereUuid('id')->name('eyewear.lots.show');
        Route::post('lots/{id}/transfer', [LotController::class, 'transfer'])->whereUuid('id')->name('eyewear.lots.transfer');
        Route::get('lots/{id}/laser-export', [LotController::class, 'laserExport'])->whereUuid('id')->name('eyewear.lots.laser-export');
        Route::get('transfers/{id}/ddt', [LotController::class, 'ddt'])->whereUuid('id')->name('eyewear.transfers.ddt');

        Route::get('sample-bags', [SampleBagController::class, 'index'])->name('eyewear.sample-bags.index');
        Route::post('sample-bags', [SampleBagController::class, 'store'])->name('eyewear.sample-bags.store');
        Route::get('sample-bags/{id}', [SampleBagController::class, 'show'])->whereUuid('id')->name('eyewear.sample-bags.show');
        Route::post('sample-bags/{id}/reconcile', [SampleBagController::class, 'reconcile'])->whereUuid('id')->name('eyewear.sample-bags.reconcile');

        Route::get('trade-fair/catalog', [TradeFairController::class, 'catalog'])->name('eyewear.trade-fair.catalog');
        Route::get('trade-fair/lookup', [TradeFairController::class, 'lookup'])->name('eyewear.trade-fair.lookup');
        Route::post('trade-fair/preview', [TradeFairController::class, 'preview'])->name('eyewear.trade-fair.preview');
        Route::get('trade-fair/orders', [TradeFairController::class, 'orders'])->name('eyewear.trade-fair.orders.index');
        Route::post('trade-fair/orders', [TradeFairController::class, 'submit'])->name('eyewear.trade-fair.orders.store');
        Route::get('trade-fair/orders/{id}', [TradeFairController::class, 'showOrder'])->whereUuid('id')->name('eyewear.trade-fair.orders.show');
        Route::get('pop-rules', [TradeFairController::class, 'popRules'])->name('eyewear.pop-rules.index');
        Route::post('pop-rules', [TradeFairController::class, 'storePopRule'])->name('eyewear.pop-rules.store');
        Route::put('pop-rules/{id}', [TradeFairController::class, 'updatePopRule'])->whereUuid('id')->name('eyewear.pop-rules.update');
        Route::delete('pop-rules/{id}', [TradeFairController::class, 'destroyPopRule'])->whereUuid('id')->name('eyewear.pop-rules.destroy');

        Route::get('compliance', [ComplianceController::class, 'index'])->name('eyewear.compliance.index');
        Route::post('compliance/generate', [ComplianceController::class, 'generate'])->name('eyewear.compliance.generate');
        Route::get('compliance/{id}', [ComplianceController::class, 'show'])->whereUuid('id')->name('eyewear.compliance.show');
        Route::get('compliance/{id}/declaration', [ComplianceController::class, 'declaration'])->whereUuid('id')->name('eyewear.compliance.declaration');
        Route::get('compliance/{id}/udi-labels', [ComplianceController::class, 'labels'])->whereUuid('id')->name('eyewear.compliance.labels');
        Route::get('compliance/{id}/leaflet', [ComplianceController::class, 'leaflet'])->whereUuid('id')->name('eyewear.compliance.leaflet');
    });
