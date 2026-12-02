<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController;

Route::prefix('api/v1/tax-engine')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->group(function (): void {
        // Reading the reference data and running a simulation, a VAT check or a preview saves nothing: read access is enough.
        Route::middleware('module.access:tax_engine,read')->group(function (): void {
            Route::get('/jurisdictions', [TaxEngineController::class, 'jurisdictions']);
            Route::get('/rules-matrix', [TaxEngineController::class, 'rulesMatrix']);
            Route::post('/resolve', [TaxEngineController::class, 'resolve']);
            Route::post('/validate-vat', [TaxEngineController::class, 'validateVat']);
            Route::post('/peppol-xml', [TaxEngineController::class, 'generatePeppolXml']);
            Route::get('/periodic-summary', [TaxEngineController::class, 'periodicSummary']);
        });

        Route::middleware('module.access:tax_engine')->group(function (): void {
            Route::post('/rate-versions', [TaxEngineController::class, 'storeRateVersion']);
            Route::post('/rules-matrix', [TaxEngineController::class, 'storeRuleMatrix']);
            Route::post('/vida-drr', [TaxEngineController::class, 'submitVidaDrr']);
        });
    });
