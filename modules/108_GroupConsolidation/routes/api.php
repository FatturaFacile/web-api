<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\GroupConsolidation\Http\Controllers\DictionaryController;
use Modules\GroupConsolidation\Http\Controllers\InputController;
use Modules\GroupConsolidation\Http\Controllers\LotController;
use Modules\GroupConsolidation\Http\Controllers\NodeController;
use Modules\GroupConsolidation\Http\Controllers\PackageController;
use Modules\GroupConsolidation\Http\Controllers\PerimeterController;
use Modules\GroupConsolidation\Http\Controllers\ReportController;

/*
|--------------------------------------------------------------------------
| Multi-company and multi-currency group consolidation (Mod 383 / Issue #629)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/group-consolidation')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:group_consolidation'])
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('group-consolidation.dictionary');
        Route::get('coa-presets', [DictionaryController::class, 'chartPresets'])->name('group-consolidation.coa-presets');

        Route::get('perimeters', [PerimeterController::class, 'index'])->name('group-consolidation.perimeters.index');
        Route::post('perimeters', [PerimeterController::class, 'store'])->name('group-consolidation.perimeters.store');
        Route::get('perimeters/{id}', [PerimeterController::class, 'show'])->whereUuid('id')->name('group-consolidation.perimeters.show');
        Route::put('perimeters/{id}', [PerimeterController::class, 'update'])->whereUuid('id')->name('group-consolidation.perimeters.update');
        Route::delete('perimeters/{id}', [PerimeterController::class, 'destroy'])->whereUuid('id')->name('group-consolidation.perimeters.destroy');
        Route::get('perimeters/{id}/validation', [PerimeterController::class, 'validation'])->whereUuid('id')->name('group-consolidation.perimeters.validation');
        Route::post('perimeters/{id}/execute', [PerimeterController::class, 'execute'])->whereUuid('id')->name('group-consolidation.perimeters.execute');
        Route::post('perimeters/{id}/finalize', [PerimeterController::class, 'finalize'])->whereUuid('id')->name('group-consolidation.perimeters.finalize');
        Route::post('perimeters/{id}/reopen', [PerimeterController::class, 'reopen'])->whereUuid('id')->name('group-consolidation.perimeters.reopen');
        Route::get('perimeters/{id}/audit-trail', [PerimeterController::class, 'auditTrail'])->whereUuid('id')->name('group-consolidation.perimeters.audit-trail');

        Route::get('perimeters/{id}/nodes', [NodeController::class, 'index'])->whereUuid('id')->name('group-consolidation.nodes.index');
        Route::get('perimeters/{id}/ownership-tree', [NodeController::class, 'tree'])->whereUuid('id')->name('group-consolidation.nodes.tree');
        Route::post('perimeters/{id}/nodes', [NodeController::class, 'store'])->whereUuid('id')->name('group-consolidation.nodes.store');
        Route::put('nodes/{nodeId}', [NodeController::class, 'update'])->whereUuid('nodeId')->name('group-consolidation.nodes.update');
        Route::delete('nodes/{nodeId}', [NodeController::class, 'destroy'])->whereUuid('nodeId')->name('group-consolidation.nodes.destroy');

        Route::get('perimeters/{id}/fx-rates', [InputController::class, 'rates'])->whereUuid('id')->name('group-consolidation.rates.index');
        Route::put('perimeters/{id}/fx-rates', [InputController::class, 'replaceRates'])->whereUuid('id')->name('group-consolidation.rates.replace');
        Route::get('perimeters/{id}/account-mappings', [InputController::class, 'mappings'])->whereUuid('id')->name('group-consolidation.mappings.index');
        Route::put('perimeters/{id}/account-mappings', [InputController::class, 'replaceMappings'])->whereUuid('id')->name('group-consolidation.mappings.replace');

        Route::get('nodes/{nodeId}/package', [PackageController::class, 'show'])->whereUuid('nodeId')->name('group-consolidation.package.show');
        Route::post('nodes/{nodeId}/package/import', [PackageController::class, 'import'])->whereUuid('nodeId')->name('group-consolidation.package.import');
        Route::post('nodes/{nodeId}/package/extract', [PackageController::class, 'extract'])->whereUuid('nodeId')->name('group-consolidation.package.extract');
        Route::delete('nodes/{nodeId}/package', [PackageController::class, 'destroy'])->whereUuid('nodeId')->name('group-consolidation.package.destroy');

        Route::get('perimeters/{id}/inventory-eliminations', [LotController::class, 'index'])->whereUuid('id')->name('group-consolidation.lots.index');
        Route::post('perimeters/{id}/inventory-eliminations', [LotController::class, 'store'])->whereUuid('id')->name('group-consolidation.lots.store');
        Route::post('perimeters/{id}/inventory-eliminations/calculate', [LotController::class, 'calculate'])->whereUuid('id')->name('group-consolidation.lots.calculate');
        Route::post('perimeters/{id}/inventory-eliminations/import-sources', [LotController::class, 'importSources'])->whereUuid('id')->name('group-consolidation.lots.import-sources');
        Route::put('inventory-eliminations/{lotId}', [LotController::class, 'update'])->whereUuid('lotId')->name('group-consolidation.lots.update');
        Route::delete('inventory-eliminations/{lotId}', [LotController::class, 'destroy'])->whereUuid('lotId')->name('group-consolidation.lots.destroy');

        Route::get('perimeters/{id}/translation', [ReportController::class, 'translation'])->whereUuid('id')->name('group-consolidation.translation');
        Route::get('perimeters/{id}/journals', [ReportController::class, 'journals'])->whereUuid('id')->name('group-consolidation.journals.index');
        Route::post('perimeters/{id}/journals', [ReportController::class, 'storeJournal'])->whereUuid('id')->name('group-consolidation.journals.store');
        Route::get('journals/{journalId}', [ReportController::class, 'showJournal'])->whereUuid('journalId')->name('group-consolidation.journals.show');
        Route::delete('journals/{journalId}', [ReportController::class, 'destroyJournal'])->whereUuid('journalId')->name('group-consolidation.journals.destroy');
        Route::get('perimeters/{id}/reconciliation', [ReportController::class, 'reconciliation'])->whereUuid('id')->name('group-consolidation.reconciliation');
        Route::get('perimeters/{id}/goodwill', [ReportController::class, 'goodwill'])->whereUuid('id')->name('group-consolidation.goodwill');
        Route::post('perimeters/{id}/goodwill/{nodeId}/impairments', [ReportController::class, 'impairment'])->whereUuid(['id', 'nodeId'])->name('group-consolidation.goodwill.impairment');
        Route::get('perimeters/{id}/matrix', [ReportController::class, 'matrix'])->whereUuid('id')->name('group-consolidation.matrix');
        Route::get('perimeters/{id}/matrix/cell', [ReportController::class, 'cell'])->whereUuid('id')->name('group-consolidation.matrix.cell');
        Route::get('perimeters/{id}/statements', [ReportController::class, 'statements'])->whereUuid('id')->name('group-consolidation.statements');
        Route::get('perimeters/{id}/export/xlsx', [ReportController::class, 'exportXlsx'])->whereUuid('id')->name('group-consolidation.export.xlsx');
        Route::get('perimeters/{id}/export/xbrl', [ReportController::class, 'exportXbrl'])->whereUuid('id')->name('group-consolidation.export.xbrl');
    });
