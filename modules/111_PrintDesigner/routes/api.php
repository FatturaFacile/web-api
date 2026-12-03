<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PrintDesigner\Http\Controllers\LetterheadProfileController;
use Modules\PrintDesigner\Http\Controllers\PrintTemplateController;
use Modules\PrintDesigner\Http\Controllers\TemplatePreviewController;
use Modules\PrintDesigner\Http\Controllers\TemplateVersionController;

/*
|--------------------------------------------------------------------------
| Print engine and visual document designer (Mod 142 / Issue #388)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/print-templates')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:print_designer'])
    ->name('print-templates.')
    ->group(function (): void {
        // Fixed paths first: they must not be read as a template id.
        Route::get('/', [PrintTemplateController::class, 'index'])->name('index');
        Route::post('/', [PrintTemplateController::class, 'store'])->name('store');
        Route::post('validate', [PrintTemplateController::class, 'validateDraft'])->name('validate');
        Route::get('binding-fields', [PrintTemplateController::class, 'bindingFields'])->name('binding-fields');
        Route::get('documents/lookup', [TemplatePreviewController::class, 'lookup'])->name('documents.lookup');

        Route::get('letterhead-profiles', [LetterheadProfileController::class, 'index'])->name('letterheads.index');
        Route::post('letterhead-profiles', [LetterheadProfileController::class, 'store'])->name('letterheads.store');
        Route::put('letterhead-profiles/{id}', [LetterheadProfileController::class, 'update'])->whereUuid('id')->name('letterheads.update');
        Route::delete('letterhead-profiles/{id}', [LetterheadProfileController::class, 'destroy'])->whereUuid('id')->name('letterheads.destroy');

        Route::get('{id}', [PrintTemplateController::class, 'show'])->whereUuid('id')->name('show');
        Route::put('{id}', [PrintTemplateController::class, 'update'])->whereUuid('id')->name('update');
        Route::delete('{id}', [PrintTemplateController::class, 'destroy'])->whereUuid('id')->name('destroy');
        Route::post('{id}/set-default', [PrintTemplateController::class, 'setDefault'])->whereUuid('id')->name('set-default');
        Route::post('{id}/duplicate', [PrintTemplateController::class, 'duplicate'])->whereUuid('id')->name('duplicate');
        Route::post('{id}/preview', [TemplatePreviewController::class, 'preview'])->whereUuid('id')->name('preview');

        Route::get('{id}/versions', [TemplateVersionController::class, 'index'])->whereUuid('id')->name('versions.index');
        Route::get('{id}/versions/{versionNumber}', [TemplateVersionController::class, 'show'])->whereUuid('id')->whereNumber('versionNumber')->name('versions.show');
        Route::post('{id}/versions/{versionNumber}/rollback', [TemplateVersionController::class, 'rollback'])->whereUuid('id')->whereNumber('versionNumber')->name('versions.rollback');
    });
