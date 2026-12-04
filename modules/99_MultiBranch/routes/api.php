<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\MultiBranch\Http\Controllers\Art36Controller;
use Modules\MultiBranch\Http\Controllers\BranchController;
use Modules\MultiBranch\Http\Controllers\ContextController;
use Modules\MultiBranch\Http\Controllers\GeoPriceListController;
use Modules\MultiBranch\Http\Controllers\ReportController;
use Modules\MultiBranch\Http\Controllers\SequenceController;

/*
|--------------------------------------------------------------------------
| Multi-branch, sectional sequences, geographic price lists and separate VAT activities (Mod 185 / Issue #431)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/multi-branch')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:multi_branch'])
    ->group(function (): void {
        Route::get('context', [ContextController::class, 'show'])->name('multi-branch.context');
        Route::get('users/{userId}/branch-assignments', [ContextController::class, 'assignments'])->whereUuid('userId')->name('multi-branch.assignments.show');
        Route::put('users/{userId}/branch-assignments', [ContextController::class, 'updateAssignments'])->whereUuid('userId')->name('multi-branch.assignments.update');

        Route::get('branches', [BranchController::class, 'index'])->name('multi-branch.branches.index');
        Route::post('branches', [BranchController::class, 'store'])->name('multi-branch.branches.store');
        Route::get('branches/{id}', [BranchController::class, 'show'])->whereUuid('id')->name('multi-branch.branches.show');
        Route::put('branches/{id}', [BranchController::class, 'update'])->whereUuid('id')->name('multi-branch.branches.update');
        Route::delete('branches/{id}', [BranchController::class, 'destroy'])->whereUuid('id')->name('multi-branch.branches.destroy');
        Route::get('branches/{id}/letterhead', [BranchController::class, 'letterhead'])->whereUuid('id')->name('multi-branch.branches.letterhead');

        Route::get('sequences', [SequenceController::class, 'index'])->name('multi-branch.sequences.index');
        Route::post('sequences', [SequenceController::class, 'store'])->name('multi-branch.sequences.store');
        Route::post('sequences/preview', [SequenceController::class, 'preview'])->name('multi-branch.sequences.preview');
        Route::post('sequences/allocate', [SequenceController::class, 'allocate'])->name('multi-branch.sequences.allocate');
        Route::get('sequences/{id}', [SequenceController::class, 'show'])->whereUuid('id')->name('multi-branch.sequences.show');
        Route::put('sequences/{id}', [SequenceController::class, 'update'])->whereUuid('id')->name('multi-branch.sequences.update');
        Route::delete('sequences/{id}', [SequenceController::class, 'destroy'])->whereUuid('id')->name('multi-branch.sequences.destroy');

        Route::get('geo-price-lists', [GeoPriceListController::class, 'index'])->name('multi-branch.geo-price-lists.index');
        Route::post('geo-price-lists', [GeoPriceListController::class, 'store'])->name('multi-branch.geo-price-lists.store');
        Route::post('geo-price-lists/resolve-price', [GeoPriceListController::class, 'resolve'])->name('multi-branch.geo-price-lists.resolve');
        Route::get('geo-price-lists/{id}', [GeoPriceListController::class, 'show'])->whereUuid('id')->name('multi-branch.geo-price-lists.show');
        Route::put('geo-price-lists/{id}', [GeoPriceListController::class, 'update'])->whereUuid('id')->name('multi-branch.geo-price-lists.update');
        Route::delete('geo-price-lists/{id}', [GeoPriceListController::class, 'destroy'])->whereUuid('id')->name('multi-branch.geo-price-lists.destroy');
        Route::put('geo-price-lists/{id}/overrides', [GeoPriceListController::class, 'overrides'])->whereUuid('id')->name('multi-branch.geo-price-lists.overrides');

        Route::get('art36/activities', [Art36Controller::class, 'index'])->name('multi-branch.art36.activities.index');
        Route::post('art36/activities', [Art36Controller::class, 'store'])->name('multi-branch.art36.activities.store');
        Route::get('art36/activities/{id}', [Art36Controller::class, 'show'])->whereUuid('id')->name('multi-branch.art36.activities.show');
        Route::put('art36/activities/{id}', [Art36Controller::class, 'update'])->whereUuid('id')->name('multi-branch.art36.activities.update');
        Route::delete('art36/activities/{id}', [Art36Controller::class, 'destroy'])->whereUuid('id')->name('multi-branch.art36.activities.destroy');
        Route::get('art36/transfers', [Art36Controller::class, 'transfers'])->name('multi-branch.art36.transfers.index');
        Route::post('art36/transfers', [Art36Controller::class, 'issueTransfer'])->name('multi-branch.art36.transfers.store');
        Route::get('art36/settlement', [Art36Controller::class, 'settlement'])->name('multi-branch.art36.settlement');

        Route::get('reports/branch-profit-and-loss', [ReportController::class, 'profitAndLoss'])->name('multi-branch.reports.profit-and-loss');
    });
