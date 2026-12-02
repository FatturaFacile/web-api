<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\FxHedgingTreasury\Http\Controllers\CashPoolController;
use Modules\FxHedgingTreasury\Http\Controllers\ComplianceController;
use Modules\FxHedgingTreasury\Http\Controllers\FxContractController;
use Modules\FxHedgingTreasury\Http\Controllers\FxExposureController;
use Modules\FxHedgingTreasury\Http\Controllers\MarketDataController;
use Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController;

/*
|--------------------------------------------------------------------------
| Securities, FX hedging (OIC 32 / FER 27) and group treasury (Mod 166 / Issue #412)
|--------------------------------------------------------------------------
| Access follows the "treasury" module of config/permissions.php: reads for finance readers, writes for finance writers. A simulation that saves nothing
| (the sensitivity) is a GET: read access.
*/
Route::prefix('api/v1/fx-hedging')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:treasury'])
    ->group(function (): void {
        Route::get('options', [MarketDataController::class, 'options'])->name('fx-hedging.options');

        // Market data and ledger account mapping
        Route::get('market-rates', [MarketDataController::class, 'index'])->name('fx-hedging.market-rates.index');
        Route::post('market-rates', [MarketDataController::class, 'store'])->name('fx-hedging.market-rates.store');
        Route::post('market-rates/import', [MarketDataController::class, 'import'])->name('fx-hedging.market-rates.import');
        Route::delete('market-rates/{id}', [MarketDataController::class, 'destroy'])->whereUuid('id')->name('fx-hedging.market-rates.destroy');
        Route::get('account-mappings', [MarketDataController::class, 'mappings'])->name('fx-hedging.account-mappings.index');
        Route::put('account-mappings', [MarketDataController::class, 'saveMappings'])->name('fx-hedging.account-mappings.save');

        // ESTV safe harbour rates, audit trail and the OIC 32 / FER 27 report
        Route::get('safe-harbour-rates', [ComplianceController::class, 'rates'])->name('fx-hedging.safe-harbour-rates.index');
        Route::post('safe-harbour-rates', [ComplianceController::class, 'storeRate'])->name('fx-hedging.safe-harbour-rates.store');
        Route::get('compliance/findings', [ComplianceController::class, 'findings'])->name('fx-hedging.compliance.findings');
        Route::get('compliance/report', [ComplianceController::class, 'report'])->name('fx-hedging.compliance.report');

        // FX exposure, hedge ratio and sensitivity
        Route::get('exposure', [FxExposureController::class, 'exposure'])->name('fx-hedging.exposure');
        Route::get('sensitivity', [FxExposureController::class, 'sensitivity'])->name('fx-hedging.sensitivity');

        // FX derivative contracts
        Route::get('contracts', [FxContractController::class, 'index'])->name('fx-hedging.contracts.index');
        Route::post('contracts', [FxContractController::class, 'store'])->name('fx-hedging.contracts.store');
        Route::delete('allocations/{id}', [FxContractController::class, 'cancelAllocation'])->whereUuid('id')->name('fx-hedging.allocations.cancel');

        Route::prefix('contracts/{id}')->whereUuid('id')->group(function (): void {
            Route::get('/', [FxContractController::class, 'show'])->name('fx-hedging.contracts.show');
            Route::put('/', [FxContractController::class, 'update'])->name('fx-hedging.contracts.update');
            Route::post('activate', [FxContractController::class, 'activate'])->name('fx-hedging.contracts.activate');
            Route::post('cancel', [FxContractController::class, 'cancel'])->name('fx-hedging.contracts.cancel');
            Route::post('expire', [FxContractController::class, 'expire'])->name('fx-hedging.contracts.expire');
            Route::post('mtm', [FxContractController::class, 'mtm'])->name('fx-hedging.contracts.mtm');
            Route::post('settle', [FxContractController::class, 'settle'])->name('fx-hedging.contracts.settle');
            Route::get('valuations', [FxContractController::class, 'valuations'])->name('fx-hedging.contracts.valuations');
            Route::get('allocations', [FxContractController::class, 'allocations'])->name('fx-hedging.contracts.allocations');
            Route::post('allocations', [FxContractController::class, 'allocate'])->name('fx-hedging.contracts.allocate');
            Route::get('accounting-entries', [FxContractController::class, 'entries'])->name('fx-hedging.contracts.entries');
            Route::post('accounting-entries/{entryId}/post', [FxContractController::class, 'postEntry'])->whereUuid('entryId')->name('fx-hedging.contracts.entries.post');
        });

        // Securities portfolio
        Route::prefix('securities')->group(function (): void {
            Route::get('overview', [SecuritiesController::class, 'overview'])->name('fx-hedging.securities.overview');
            Route::post('revalue', [SecuritiesController::class, 'revalue'])->name('fx-hedging.securities.revalue');
            Route::get('holdings', [SecuritiesController::class, 'index'])->name('fx-hedging.securities.index');
            Route::post('holdings', [SecuritiesController::class, 'store'])->name('fx-hedging.securities.store');
            Route::get('holdings/{id}', [SecuritiesController::class, 'show'])->whereUuid('id')->name('fx-hedging.securities.show');
            Route::put('holdings/{id}', [SecuritiesController::class, 'update'])->whereUuid('id')->name('fx-hedging.securities.update');
            Route::get('holdings/{id}/transactions', [SecuritiesController::class, 'transactions'])->whereUuid('id')->name('fx-hedging.securities.transactions');
            Route::post('holdings/{id}/transactions', [SecuritiesController::class, 'record'])->whereUuid('id')->name('fx-hedging.securities.record');
        });

        // Group cash pooling
        Route::get('cash-pools', [CashPoolController::class, 'index'])->name('fx-hedging.cash-pools.index');
        Route::post('cash-pools', [CashPoolController::class, 'store'])->name('fx-hedging.cash-pools.store');

        Route::prefix('cash-pools/{id}')->whereUuid('id')->group(function (): void {
            Route::get('/', [CashPoolController::class, 'show'])->name('fx-hedging.cash-pools.show');
            Route::put('/', [CashPoolController::class, 'update'])->name('fx-hedging.cash-pools.update');
            Route::post('activate', [CashPoolController::class, 'activate'])->name('fx-hedging.cash-pools.activate');
            Route::post('suspend', [CashPoolController::class, 'suspend'])->name('fx-hedging.cash-pools.suspend');
            Route::post('close', [CashPoolController::class, 'close'])->name('fx-hedging.cash-pools.close');
            Route::post('participants', [CashPoolController::class, 'addParticipant'])->name('fx-hedging.cash-pools.participants.store');
            Route::put('participants/{participantId}', [CashPoolController::class, 'updateParticipant'])->whereUuid('participantId')->name('fx-hedging.cash-pools.participants.update');
            Route::delete('participants/{participantId}', [CashPoolController::class, 'removeParticipant'])->whereUuid('participantId')->name('fx-hedging.cash-pools.participants.destroy');
            Route::get('tree', [CashPoolController::class, 'tree'])->name('fx-hedging.cash-pools.tree');
            Route::get('sweeps', [CashPoolController::class, 'sweeps'])->name('fx-hedging.cash-pools.sweeps');
            Route::post('sweeps', [CashPoolController::class, 'sweep'])->name('fx-hedging.cash-pools.sweep');
            Route::get('scalar-statement', [CashPoolController::class, 'scalarStatement'])->name('fx-hedging.cash-pools.scalar-statement');
            Route::get('liquidations', [CashPoolController::class, 'liquidations'])->name('fx-hedging.cash-pools.liquidations');
            Route::post('liquidations', [CashPoolController::class, 'liquidate'])->name('fx-hedging.cash-pools.liquidate');
        });
    });
