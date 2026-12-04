<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\BulkOperations\Http\Controllers\BulkEntityController;
use Modules\BulkOperations\Http\Controllers\BulkUpdateController;
use Modules\BulkOperations\Http\Controllers\DataQualityController;
use Modules\BulkOperations\Http\Controllers\ExportController;
use Modules\BulkOperations\Http\Controllers\ImportController;
use Modules\BulkOperations\Http\Controllers\OperationController;

/*
|--------------------------------------------------------------------------
| Bulk import/export, data quality and reversible bulk updates (Mod 104 / Issue #279)
|--------------------------------------------------------------------------
| A POST that saves nothing (a preview) is checked as a read: module.access:bulk_operations,read.
*/
Route::prefix('api/v1/bulk-operations')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->group(function (): void {
        Route::middleware('module.access:bulk_operations')->group(function (): void {
            Route::get('entities', [BulkEntityController::class, 'index'])->name('bulk-operations.entities.index');
            Route::get('entities/{entity}/template', [BulkEntityController::class, 'template'])->name('bulk-operations.entities.template');

            Route::post('imports', [ImportController::class, 'store'])->name('bulk-operations.imports.store');
            Route::post('imports/{id}/start', [ImportController::class, 'start'])->whereUuid('id')->name('bulk-operations.imports.start');

            Route::get('operations', [OperationController::class, 'index'])->name('bulk-operations.operations.index');
            Route::get('operations/{id}', [OperationController::class, 'show'])->whereUuid('id')->name('bulk-operations.operations.show');
            Route::get('operations/{id}/error-report', [OperationController::class, 'errorReport'])->whereUuid('id')->name('bulk-operations.operations.error-report');
            Route::get('operations/{id}/download', [OperationController::class, 'download'])->whereUuid('id')->name('bulk-operations.operations.download');
            Route::post('operations/{id}/rollback', [OperationController::class, 'rollback'])->whereUuid('id')->name('bulk-operations.operations.rollback');
            Route::get('operations/{id}/duplicates', [OperationController::class, 'duplicates'])->whereUuid('id')->name('bulk-operations.operations.duplicates');
            Route::post('operations/{id}/duplicates/{reviewId}/resolve', [OperationController::class, 'resolveDuplicate'])->whereUuid('id')->whereUuid('reviewId')->name('bulk-operations.operations.duplicates.resolve');

            Route::post('exports', [ExportController::class, 'store'])->name('bulk-operations.exports.store');
            Route::post('bulk-updates', [BulkUpdateController::class, 'store'])->name('bulk-operations.bulk-updates.store');

            Route::get('data-quality/rules', [DataQualityController::class, 'rules'])->name('bulk-operations.data-quality.rules');
            Route::put('data-quality/rules', [DataQualityController::class, 'saveRules'])->name('bulk-operations.data-quality.rules.save');
            Route::get('data-quality/audit', [DataQualityController::class, 'audit'])->name('bulk-operations.data-quality.audit');
            Route::get('data-quality/duplicates', [DataQualityController::class, 'duplicates'])->name('bulk-operations.data-quality.duplicates');
            Route::post('data-quality/merge', [DataQualityController::class, 'merge'])->name('bulk-operations.data-quality.merge');
        });

        Route::middleware('module.access:bulk_operations,read')->group(function (): void {
            Route::post('imports/{id}/preview', [ImportController::class, 'preview'])->whereUuid('id')->name('bulk-operations.imports.preview');
            Route::post('bulk-updates/preview', [BulkUpdateController::class, 'preview'])->name('bulk-operations.bulk-updates.preview');
        });
    });
