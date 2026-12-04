<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController;
use Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController;
use Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController;
use Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController;
use Modules\MultiEchelonInventory\Http\Controllers\MatrixController;
use Modules\MultiEchelonInventory\Http\Controllers\ParameterController;
use Modules\MultiEchelonInventory\Http\Controllers\PolicyController;
use Modules\MultiEchelonInventory\Http\Controllers\PurchaseDraftController;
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

        // "Buy" execution: purchase requisition drafts from the suggested purchase quantities.
        Route::get('purchase-drafts', [PurchaseDraftController::class, 'index'])->name('inventory-optimization.purchase-drafts.index');
        Route::post('purchase-drafts', [PurchaseDraftController::class, 'store'])->name('inventory-optimization.purchase-drafts.store');

        // Purchasing consortium: demand aggregation, price break, cost allocation. Owned by the coordinating company; members take part by consent.
        Route::get('consortia', [ConsortiumController::class, 'index'])->name('inventory-optimization.consortia.index');
        Route::post('consortia', [ConsortiumController::class, 'store'])->name('inventory-optimization.consortia.store');
        Route::get('consortia/{id}', [ConsortiumController::class, 'show'])->whereUuid('id')->name('inventory-optimization.consortia.show');
        Route::put('consortia/{id}', [ConsortiumController::class, 'update'])->whereUuid('id')->name('inventory-optimization.consortia.update');
        Route::put('consortia/{id}/price-breaks', [ConsortiumController::class, 'syncPriceBreaks'])->whereUuid('id')->name('inventory-optimization.consortia.price-breaks');
        Route::post('consortia/{id}/members', [ConsortiumMemberController::class, 'invite'])->whereUuid('id')->name('inventory-optimization.consortia.members.invite');
        Route::put('consortia/{id}/members/{memberId}', [ConsortiumMemberController::class, 'update'])->whereUuid(['id', 'memberId'])->name('inventory-optimization.consortia.members.update');
        Route::delete('consortia/{id}/members/{memberId}', [ConsortiumMemberController::class, 'destroy'])->whereUuid(['id', 'memberId'])->name('inventory-optimization.consortia.members.destroy');
        Route::get('consortia/{id}/runs', [ConsortiumRunController::class, 'index'])->whereUuid('id')->name('inventory-optimization.consortia.runs.index');
        Route::post('consortia/{id}/runs', [ConsortiumRunController::class, 'generate'])->whereUuid('id')->name('inventory-optimization.consortia.runs.generate');
        Route::get('consortium-runs/{id}', [ConsortiumRunController::class, 'show'])->whereUuid('id')->name('inventory-optimization.consortium-runs.show');
        Route::post('consortium-runs/{id}/approve', [ConsortiumRunController::class, 'approve'])->whereUuid('id')->name('inventory-optimization.consortium-runs.approve');
        Route::post('consortium-runs/{id}/order', [ConsortiumRunController::class, 'order'])->whereUuid('id')->name('inventory-optimization.consortium-runs.order');
        Route::post('consortium-runs/{id}/cancel', [ConsortiumRunController::class, 'cancel'])->whereUuid('id')->name('inventory-optimization.consortium-runs.cancel');
        Route::get('consortium-runs/{id}/statements', [ConsortiumRunController::class, 'statements'])->whereUuid('id')->name('inventory-optimization.consortium-runs.statements');
        Route::get('consortium-statements', [ConsortiumRunController::class, 'ownStatements'])->name('inventory-optimization.consortium-statements');
        Route::get('consortium-invitations', [ConsortiumMemberController::class, 'invitations'])->name('inventory-optimization.consortium-invitations.index');
        Route::post('consortium-invitations/{id}/respond', [ConsortiumMemberController::class, 'respond'])->whereUuid('id')->name('inventory-optimization.consortium-invitations.respond');
    });
