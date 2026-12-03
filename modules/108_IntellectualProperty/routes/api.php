<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\IntellectualProperty\Http\Controllers\AgreementController;
use Modules\IntellectualProperty\Http\Controllers\AnnuityController;
use Modules\IntellectualProperty\Http\Controllers\AwardController;
use Modules\IntellectualProperty\Http\Controllers\DictionaryController;
use Modules\IntellectualProperty\Http\Controllers\FamilyController;
use Modules\IntellectualProperty\Http\Controllers\FilingController;
use Modules\IntellectualProperty\Http\Controllers\PatentBoxController;
use Modules\IntellectualProperty\Http\Controllers\StatementController;

/*
|--------------------------------------------------------------------------
| Intellectual property, royalties and Patent Box (Mod 384 / Issue #630)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/ip')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:intellectual_property'])
    ->name('ip.')
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('dictionary');
        Route::get('dashboard', [DictionaryController::class, 'dashboard'])->name('dashboard');
        Route::get('coverage-map', [DictionaryController::class, 'coverageMap'])->name('coverage-map');
        Route::get('traceability', [DictionaryController::class, 'traceability'])->name('traceability');

        // Portfolio: families, filings, annuities.
        Route::get('families', [FamilyController::class, 'index'])->name('families.index');
        Route::post('families', [FamilyController::class, 'store'])->name('families.store');
        Route::get('families/{id}', [FamilyController::class, 'show'])->whereUuid('id')->name('families.show');
        Route::put('families/{id}', [FamilyController::class, 'update'])->whereUuid('id')->name('families.update');
        Route::delete('families/{id}', [FamilyController::class, 'destroy'])->whereUuid('id')->name('families.destroy');
        Route::put('families/{id}/products', [FamilyController::class, 'linkProducts'])->whereUuid('id')->name('families.products');
        Route::get('families/{id}/timeline', [FamilyController::class, 'timeline'])->whereUuid('id')->name('families.timeline');
        Route::post('families/{id}/refresh-deadlines', [FamilyController::class, 'refreshDeadlines'])->whereUuid('id')->name('families.refresh-deadlines');
        Route::post('families/{id}/filings', [FilingController::class, 'store'])->whereUuid('id')->name('filings.store');

        Route::get('filings', [FilingController::class, 'index'])->name('filings.index');
        Route::get('filings/{id}', [FilingController::class, 'show'])->whereUuid('id')->name('filings.show');
        Route::put('filings/{id}', [FilingController::class, 'update'])->whereUuid('id')->name('filings.update');
        Route::delete('filings/{id}', [FilingController::class, 'destroy'])->whereUuid('id')->name('filings.destroy');
        Route::put('filings/{id}/asset', [FilingController::class, 'linkAsset'])->whereUuid('id')->name('filings.asset');
        Route::post('filings/{id}/regenerate-schedule', [FilingController::class, 'regenerateSchedule'])->whereUuid('id')->name('filings.regenerate-schedule');

        Route::get('annuities', [AnnuityController::class, 'index'])->name('annuities.index');
        Route::post('annuities/{id}/pay', [AnnuityController::class, 'pay'])->whereUuid('id')->name('annuities.pay');
        Route::post('annuities/{id}/waive', [AnnuityController::class, 'waive'])->whereUuid('id')->name('annuities.waive');

        // Employee inventors.
        Route::post('awards/preview', [AwardController::class, 'preview'])->name('awards.preview');
        Route::get('families/{id}/awards', [AwardController::class, 'index'])->whereUuid('id')->name('awards.index');
        Route::post('families/{id}/awards', [AwardController::class, 'store'])->whereUuid('id')->name('awards.store');
        Route::put('awards/{id}', [AwardController::class, 'update'])->whereUuid('id')->name('awards.update');
        Route::post('awards/{id}/approve', [AwardController::class, 'approve'])->whereUuid('id')->name('awards.approve');
        Route::post('awards/{id}/pay', [AwardController::class, 'pay'])->whereUuid('id')->name('awards.pay');
        Route::delete('awards/{id}', [AwardController::class, 'destroy'])->whereUuid('id')->name('awards.destroy');

        // Licensing agreements and royalty statements.
        Route::get('agreements', [AgreementController::class, 'index'])->name('agreements.index');
        Route::post('agreements', [AgreementController::class, 'store'])->name('agreements.store');
        Route::get('agreements/{id}', [AgreementController::class, 'show'])->whereUuid('id')->name('agreements.show');
        Route::put('agreements/{id}', [AgreementController::class, 'update'])->whereUuid('id')->name('agreements.update');
        Route::delete('agreements/{id}', [AgreementController::class, 'destroy'])->whereUuid('id')->name('agreements.destroy');
        Route::post('agreements/{id}/status', [AgreementController::class, 'status'])->whereUuid('id')->name('agreements.status');

        Route::post('statements/preview', [StatementController::class, 'preview'])->name('statements.preview');
        Route::get('statements', [StatementController::class, 'index'])->name('statements.index');
        Route::post('statements', [StatementController::class, 'store'])->name('statements.store');
        Route::get('statements/{id}', [StatementController::class, 'show'])->whereUuid('id')->name('statements.show');
        Route::post('statements/{id}/confirm', [StatementController::class, 'confirm'])->whereUuid('id')->name('statements.confirm');
        Route::post('statements/{id}/dispute', [StatementController::class, 'dispute'])->whereUuid('id')->name('statements.dispute');
        Route::post('statements/{id}/settle', [StatementController::class, 'settle'])->whereUuid('id')->name('statements.settle');
        Route::delete('statements/{id}', [StatementController::class, 'destroy'])->whereUuid('id')->name('statements.destroy');

        // Patent Box CH / IT.
        Route::post('patent-box/compute', [PatentBoxController::class, 'compute'])->name('patent-box.compute');
        Route::get('patent-box/ledgers', [PatentBoxController::class, 'index'])->name('patent-box.ledgers.index');
        Route::post('patent-box/ledgers', [PatentBoxController::class, 'store'])->name('patent-box.ledgers.store');
        Route::get('patent-box/ledgers/{id}', [PatentBoxController::class, 'show'])->whereUuid('id')->name('patent-box.ledgers.show');
        Route::post('patent-box/ledgers/{id}/dossier', [PatentBoxController::class, 'dossier'])->whereUuid('id')->name('patent-box.ledgers.dossier');
        Route::post('patent-box/ledgers/{id}/seal', [PatentBoxController::class, 'seal'])->whereUuid('id')->name('patent-box.ledgers.seal');
        Route::get('patent-box/ledgers/{id}/verify', [PatentBoxController::class, 'verify'])->whereUuid('id')->name('patent-box.ledgers.verify');
    });
