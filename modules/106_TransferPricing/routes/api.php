<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\TransferPricing\Http\Controllers\AgreementController;
use Modules\TransferPricing\Http\Controllers\BenchmarkController;
use Modules\TransferPricing\Http\Controllers\CorridorController;
use Modules\TransferPricing\Http\Controllers\DossierController;
use Modules\TransferPricing\Http\Controllers\LookupController;
use Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController;
use Modules\TransferPricing\Http\Controllers\RunController;

/*
|--------------------------------------------------------------------------
| Responsibility centers, OECD transfer pricing and intercompany management fees (Mod 226 / Issue #472)
|--------------------------------------------------------------------------
*/

// Responsibility center accounting (module "responsibility_centers").
Route::prefix('api/v1/responsibility-centers')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:responsibility_centers'])
    ->group(function (): void {
        Route::get('dictionary', [LookupController::class, 'responsibilityCenters'])->name('responsibility-centers.dictionary');
        Route::get('tree', [ResponsibilityCenterController::class, 'tree'])->name('responsibility-centers.tree');
        Route::get('pnl-overview', [ResponsibilityCenterController::class, 'overview'])->name('responsibility-centers.pnl-overview');

        Route::get('internal-transfers', [ResponsibilityCenterController::class, 'transfers'])->name('responsibility-centers.transfers.index');
        Route::post('internal-transfers', [ResponsibilityCenterController::class, 'storeTransfer'])->name('responsibility-centers.transfers.store');
        Route::delete('internal-transfers/{id}', [ResponsibilityCenterController::class, 'destroyTransfer'])->whereUuid('id')->name('responsibility-centers.transfers.destroy');

        Route::get('/', [ResponsibilityCenterController::class, 'index'])->name('responsibility-centers.index');
        Route::post('/', [ResponsibilityCenterController::class, 'store'])->name('responsibility-centers.store');
        Route::get('{id}', [ResponsibilityCenterController::class, 'show'])->whereUuid('id')->name('responsibility-centers.show');
        Route::put('{id}', [ResponsibilityCenterController::class, 'update'])->whereUuid('id')->name('responsibility-centers.update');
        Route::delete('{id}', [ResponsibilityCenterController::class, 'destroy'])->whereUuid('id')->name('responsibility-centers.destroy');
        Route::get('{id}/pnl', [ResponsibilityCenterController::class, 'pnl'])->whereUuid('id')->name('responsibility-centers.pnl');
    });

// Transfer pricing, cost plus allocation runs, corridor monitor and country file (module "transfer_pricing").
Route::prefix('api/v1/transfer-pricing')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:transfer_pricing'])
    ->group(function (): void {
        Route::get('dictionary', [LookupController::class, 'transferPricing'])->name('transfer-pricing.dictionary');

        Route::get('agreements', [AgreementController::class, 'index'])->name('transfer-pricing.agreements.index');
        Route::post('agreements', [AgreementController::class, 'store'])->name('transfer-pricing.agreements.store');
        Route::get('agreements/{id}', [AgreementController::class, 'show'])->whereUuid('id')->name('transfer-pricing.agreements.show');
        Route::put('agreements/{id}', [AgreementController::class, 'update'])->whereUuid('id')->name('transfer-pricing.agreements.update');
        Route::delete('agreements/{id}', [AgreementController::class, 'destroy'])->whereUuid('id')->name('transfer-pricing.agreements.destroy');
        Route::post('agreements/{id}/activate', [AgreementController::class, 'activate'])->whereUuid('id')->name('transfer-pricing.agreements.activate');
        Route::post('agreements/{id}/suspend', [AgreementController::class, 'suspend'])->whereUuid('id')->name('transfer-pricing.agreements.suspend');
        Route::post('agreements/{id}/benefit-test', [AgreementController::class, 'benefitTest'])->whereUuid('id')->name('transfer-pricing.agreements.benefit-test');
        Route::post('agreements/{id}/attachment', [AgreementController::class, 'attach'])->whereUuid('id')->name('transfer-pricing.agreements.attach');
        Route::get('agreements/{id}/attachment', [AgreementController::class, 'attachment'])->whereUuid('id')->name('transfer-pricing.agreements.attachment');
        Route::post('agreements/{id}/year-end-adjustment/preview', [CorridorController::class, 'preview'])->whereUuid('id')->name('transfer-pricing.year-end.preview');
        Route::post('agreements/{id}/year-end-adjustment', [CorridorController::class, 'store'])->whereUuid('id')->name('transfer-pricing.year-end.store');

        Route::get('benchmarks', [BenchmarkController::class, 'index'])->name('transfer-pricing.benchmarks.index');
        Route::post('benchmarks', [BenchmarkController::class, 'store'])->name('transfer-pricing.benchmarks.store');
        Route::put('benchmarks/{id}', [BenchmarkController::class, 'update'])->whereUuid('id')->name('transfer-pricing.benchmarks.update');
        Route::delete('benchmarks/{id}', [BenchmarkController::class, 'destroy'])->whereUuid('id')->name('transfer-pricing.benchmarks.destroy');

        Route::get('corridor-monitor', [CorridorController::class, 'monitor'])->name('transfer-pricing.corridor-monitor');

        Route::get('runs', [RunController::class, 'index'])->name('transfer-pricing.runs.index');
        Route::post('runs/preview', [RunController::class, 'preview'])->name('transfer-pricing.runs.preview');
        Route::post('runs', [RunController::class, 'store'])->name('transfer-pricing.runs.store');
        Route::get('runs/{id}', [RunController::class, 'show'])->whereUuid('id')->name('transfer-pricing.runs.show');
        Route::get('runs/{id}/lines', [RunController::class, 'lines'])->whereUuid('id')->name('transfer-pricing.runs.lines');
        Route::put('runs/{id}/lines/reclassify', [RunController::class, 'reclassify'])->whereUuid('id')->name('transfer-pricing.runs.reclassify');
        Route::post('runs/{id}/recalculate', [RunController::class, 'recalculate'])->whereUuid('id')->name('transfer-pricing.runs.recalculate');
        Route::post('runs/{id}/approve', [RunController::class, 'approve'])->whereUuid('id')->name('transfer-pricing.runs.approve');
        Route::post('runs/{id}/reverse', [RunController::class, 'reverse'])->whereUuid('id')->name('transfer-pricing.runs.reverse');
        Route::get('runs/{id}/dossier', [DossierController::class, 'forRun'])->whereUuid('id')->name('transfer-pricing.runs.dossier');
        Route::post('runs/{id}/dossier/generate', [DossierController::class, 'generateForRun'])->whereUuid('id')->name('transfer-pricing.runs.dossier.generate');

        Route::get('dossiers', [DossierController::class, 'index'])->name('transfer-pricing.dossiers.index');
        Route::get('dossiers/fiscal-year/{year}', [DossierController::class, 'fiscalYear'])->whereNumber('year')->name('transfer-pricing.dossiers.fiscal-year');
        Route::post('dossiers/fiscal-year/{year}/generate', [DossierController::class, 'generateFiscalYear'])->whereNumber('year')->name('transfer-pricing.dossiers.fiscal-year.generate');
        Route::get('dossiers/{id}', [DossierController::class, 'show'])->whereUuid('id')->name('transfer-pricing.dossiers.show');
        Route::post('dossiers/{id}/verify', [DossierController::class, 'verify'])->whereUuid('id')->name('transfer-pricing.dossiers.verify');
        Route::get('dossiers/{id}/export', [DossierController::class, 'export'])->whereUuid('id')->name('transfer-pricing.dossiers.export');
    });
