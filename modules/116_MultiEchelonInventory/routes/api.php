<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController;
use Modules\MultiEchelonInventory\Http\Controllers\MatrixController;
use Modules\MultiEchelonInventory\Http\Controllers\ParameterController;
use Modules\MultiEchelonInventory\Http\Controllers\PolicyController;
use Modules\MultiEchelonInventory\Http\Controllers\RecalculationController;
use Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController;

/*
|--------------------------------------------------------------------------
| Multi-echelon inventory optimization (Mod 235 / Issue #481)
|--------------------------------------------------------------------------
| Reads are open to the members of the inventory module; every write (policy, recalculation, approving or rejecting a transfer, applying a
| simulation) is the inventory manager's (Gate inventory.manage, checked by the form requests).
*/

Route::prefix('api/v1/inventory-optimization')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:inventory'])
    ->group(function (): void {
        Route::get('policies', [PolicyController::class, 'show'])->name('inventory-optimization.policies.show');
        Route::put('policies', [PolicyController::class, 'update'])->name('inventory-optimization.policies.update');

        Route::post('recalculate', [RecalculationController::class, 'store'])->name('inventory-optimization.recalculate');

        Route::get('matrix', [MatrixController::class, 'summary'])->name('inventory-optimization.matrix');
        Route::get('matrix/items', [MatrixController::class, 'items'])->name('inventory-optimization.matrix.items');
        Route::get('seasonal-indices', [MatrixController::class, 'seasonalIndices'])->name('inventory-optimization.seasonal-indices');

        Route::get('parameters', [ParameterController::class, 'index'])->name('inventory-optimization.parameters.index');
        Route::get('parameters/{id}', [ParameterController::class, 'show'])->whereUuid('id')->name('inventory-optimization.parameters.show');

        Route::get('transfers', [TransferSuggestionController::class, 'index'])->name('inventory-optimization.transfers.index');
        Route::post('transfers/bulk-approve', [TransferSuggestionController::class, 'bulkApprove'])->name('inventory-optimization.transfers.bulk-approve');
        Route::post('transfers/{id}/approve', [TransferSuggestionController::class, 'approve'])->whereUuid('id')->name('inventory-optimization.transfers.approve');
        Route::post('transfers/{id}/reject', [TransferSuggestionController::class, 'reject'])->whereUuid('id')->name('inventory-optimization.transfers.reject');

        Route::get('analytics', [AnalyticsController::class, 'show'])->name('inventory-optimization.analytics');
        Route::post('simulate', [AnalyticsController::class, 'simulate'])->name('inventory-optimization.simulate');
        Route::post('simulate/apply', [AnalyticsController::class, 'apply'])->name('inventory-optimization.simulate.apply');
    });
