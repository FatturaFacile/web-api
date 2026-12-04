<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\MasterDataManagement\Http\Controllers\MasterDataController;

/*
|--------------------------------------------------------------------------
| Master Data Management (Mod 145 / Issue #391)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/mdm')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:mdm'])
    ->group(function (): void {
        Route::get('registry-lookup', [MasterDataController::class, 'registryLookup'])->name('mdm.registry-lookup');
        Route::post('detect-duplicates', [MasterDataController::class, 'detectDuplicates'])->name('mdm.detect-duplicates');
        Route::get('merge-preview', [MasterDataController::class, 'mergePreview'])->name('mdm.merge-preview');
        Route::post('merge', [MasterDataController::class, 'merge'])->name('mdm.merge');
        Route::get('duplicates', [MasterDataController::class, 'duplicates'])->name('mdm.duplicates.index');
        Route::post('duplicates/{id}/resolve', [MasterDataController::class, 'resolve'])->whereUuid('id')->name('mdm.duplicates.resolve');
        Route::post('batch-enrich', [MasterDataController::class, 'batchEnrich'])->name('mdm.batch-enrich');
        Route::get('merge-audits', [MasterDataController::class, 'mergeAudits'])->name('mdm.merge-audits');
    });
