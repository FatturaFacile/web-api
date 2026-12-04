<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\UniversalBankStatementImporter\Http\Controllers\BatchController;
use Modules\UniversalBankStatementImporter\Http\Controllers\ImportController;
use Modules\UniversalBankStatementImporter\Http\Controllers\ProfileController;
use Modules\UniversalBankStatementImporter\Http\Controllers\RuleController;

/*
|--------------------------------------------------------------------------
| Universal bank statement import engine (Mod 210 / Issue #456)
|--------------------------------------------------------------------------
| Finance roles (module "treasury"): reads for finance readers, writes for finance.
*/

Route::prefix('api/v1/treasury')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:treasury'])
    ->group(function (): void {
        Route::get('bank-statements/meta', [ImportController::class, 'meta'])->name('treasury.bank-statements.meta');
        Route::post('bank-statements/inspect', [ImportController::class, 'inspect'])->name('treasury.bank-statements.inspect');
        Route::post('bank-statements/preview', [ImportController::class, 'preview'])->name('treasury.bank-statements.preview');
        Route::post('bank-statements/commit', [ImportController::class, 'commit'])->name('treasury.bank-statements.commit');

        Route::get('bank-import-profiles', [ProfileController::class, 'index'])->name('treasury.bank-import-profiles.index');
        Route::post('bank-import-profiles', [ProfileController::class, 'store'])->name('treasury.bank-import-profiles.store');
        Route::post('bank-import-profiles/import', [ProfileController::class, 'import'])->name('treasury.bank-import-profiles.import');
        Route::get('bank-import-profiles/{id}', [ProfileController::class, 'show'])->whereUuid('id')->name('treasury.bank-import-profiles.show');
        Route::put('bank-import-profiles/{id}', [ProfileController::class, 'update'])->whereUuid('id')->name('treasury.bank-import-profiles.update');
        Route::delete('bank-import-profiles/{id}', [ProfileController::class, 'destroy'])->whereUuid('id')->name('treasury.bank-import-profiles.destroy');
        Route::post('bank-import-profiles/{id}/clone', [ProfileController::class, 'clone'])->whereUuid('id')->name('treasury.bank-import-profiles.clone');
        Route::get('bank-import-profiles/{id}/export', [ProfileController::class, 'export'])->whereUuid('id')->name('treasury.bank-import-profiles.export');

        Route::get('bank-regex-rules', [RuleController::class, 'index'])->name('treasury.bank-regex-rules.index');
        Route::post('bank-regex-rules', [RuleController::class, 'store'])->name('treasury.bank-regex-rules.store');
        Route::post('bank-regex-rules/test', [RuleController::class, 'test'])->name('treasury.bank-regex-rules.test');
        Route::post('bank-regex-rules/learn', [RuleController::class, 'learn'])->name('treasury.bank-regex-rules.learn');
        Route::post('bank-regex-rules/reorder', [RuleController::class, 'reorder'])->name('treasury.bank-regex-rules.reorder');
        Route::put('bank-regex-rules/{id}', [RuleController::class, 'update'])->whereUuid('id')->name('treasury.bank-regex-rules.update');
        Route::delete('bank-regex-rules/{id}', [RuleController::class, 'destroy'])->whereUuid('id')->name('treasury.bank-regex-rules.destroy');

        Route::get('bank-import-batches', [BatchController::class, 'index'])->name('treasury.bank-import-batches.index');
        Route::get('bank-import-batches/{id}', [BatchController::class, 'show'])->whereUuid('id')->name('treasury.bank-import-batches.show');
        Route::get('bank-import-batches/{id}/lines', [BatchController::class, 'lines'])->whereUuid('id')->name('treasury.bank-import-batches.lines');
    });
