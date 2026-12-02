<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\MultiCountryTaxEngine\Http\Controllers\TaxEngineController;

Route::prefix('api/v1/tax-engine')
    ->middleware(['api', 'auth:sanctum'])
    ->group(function (): void {
        Route::get('/jurisdictions', [TaxEngineController::class, 'jurisdictions']);
        Route::post('/rate-versions', [TaxEngineController::class, 'storeRateVersion']);
        Route::get('/rules-matrix', [TaxEngineController::class, 'rulesMatrix']);
        Route::post('/rules-matrix', [TaxEngineController::class, 'storeRuleMatrix']);
        Route::post('/resolve', [TaxEngineController::class, 'resolve']);
        Route::post('/validate-vat', [TaxEngineController::class, 'validateVat']);
        Route::post('/peppol-xml', [TaxEngineController::class, 'generatePeppolXml']);
        Route::post('/vida-drr', [TaxEngineController::class, 'submitVidaDrr']);
        Route::get('/periodic-summary', [TaxEngineController::class, 'periodicSummary']);
    });
