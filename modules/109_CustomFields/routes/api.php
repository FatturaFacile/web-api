<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\CustomFields\Http\Controllers\DefinitionController;
use Modules\CustomFields\Http\Controllers\DictionaryController;
use Modules\CustomFields\Http\Controllers\PrintTemplateController;
use Modules\CustomFields\Http\Controllers\RecordController;

/*
|--------------------------------------------------------------------------
| No-code custom fields, form builder and print / PDF template designer (Mod 010 / Issue #254)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/custom-fields')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->name('custom-fields.')
    ->group(function (): void {
        // Definitions, layouts, templates: every member reads, owners and administrators write (module access "custom_fields").
        Route::middleware('module.access:custom_fields')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('dictionary');
            Route::get('forms/{entity}', [DictionaryController::class, 'form'])->name('forms.show');
            Route::post('formula/evaluate', [DictionaryController::class, 'evaluate'])->name('formula.evaluate');
            Route::get('references/{target}', [DictionaryController::class, 'references'])->name('references');

            Route::get('definitions', [DefinitionController::class, 'index'])->name('definitions.index');
            Route::post('definitions', [DefinitionController::class, 'store'])->name('definitions.store');
            Route::post('definitions/reorder', [DefinitionController::class, 'reorder'])->name('definitions.reorder');
            Route::get('definitions/{id}', [DefinitionController::class, 'show'])->whereUuid('id')->name('definitions.show');
            Route::put('definitions/{id}', [DefinitionController::class, 'update'])->whereUuid('id')->name('definitions.update');
            Route::delete('definitions/{id}', [DefinitionController::class, 'destroy'])->whereUuid('id')->name('definitions.destroy');
            Route::post('definitions/{id}/restore', [DefinitionController::class, 'restore'])->whereUuid('id')->name('definitions.restore');
            Route::get('layouts/{entity}', [DefinitionController::class, 'layout'])->name('layouts.show');
            Route::put('layouts/{entity}', [DefinitionController::class, 'saveLayout'])->name('layouts.update');

            Route::get('print-templates', [PrintTemplateController::class, 'index'])->name('print-templates.index');
            Route::post('print-templates', [PrintTemplateController::class, 'store'])->name('print-templates.store');
            Route::post('print-templates/import', [PrintTemplateController::class, 'import'])->name('print-templates.import');
            Route::post('print-templates/preview', [PrintTemplateController::class, 'preview'])->name('print-templates.preview');
            Route::get('print-templates/{id}', [PrintTemplateController::class, 'show'])->whereUuid('id')->name('print-templates.show');
            Route::put('print-templates/{id}', [PrintTemplateController::class, 'update'])->whereUuid('id')->name('print-templates.update');
            Route::delete('print-templates/{id}', [PrintTemplateController::class, 'destroy'])->whereUuid('id')->name('print-templates.destroy');
            Route::post('print-templates/{id}/duplicate', [PrintTemplateController::class, 'duplicate'])->whereUuid('id')->name('print-templates.duplicate');
            Route::post('print-templates/{id}/default', [PrintTemplateController::class, 'setDefault'])->whereUuid('id')->name('print-templates.default');
            Route::get('print-templates/{id}/export', [PrintTemplateController::class, 'export'])->whereUuid('id')->name('print-templates.export');
        });

        // Values of a record and export of an entity: guarded by the module access rule of the entity, like the entity endpoints themselves.
        foreach (['customer' => 'crm', 'product' => 'inventory', 'quote' => 'invoicing', 'invoice' => 'invoicing', 'delivery_note' => 'invoicing'] as $entity => $module) {
            Route::middleware('module.access:'.$module)->group(function () use ($entity): void {
                Route::get('records/'.$entity.'/{id}', [RecordController::class, 'show'])->whereUuid('id')->defaults('entity', $entity)->name('records.'.$entity.'.show');
                Route::put('records/'.$entity.'/{id}', [RecordController::class, 'update'])->whereUuid('id')->defaults('entity', $entity)->name('records.'.$entity.'.update');
                Route::get('export/'.$entity, [RecordController::class, 'export'])->defaults('entity', $entity)->name('export.'.$entity);
            });
        }

        // The PDF of a document with a chosen template and the per-document choice of the template.
        Route::middleware('module.access:invoicing')->group(function (): void {
            foreach (['invoice', 'quote', 'delivery_note'] as $entity) {
                Route::get('documents/'.$entity.'/{id}/pdf', [PrintTemplateController::class, 'documentPdf'])->whereUuid('id')->defaults('entity', $entity)->name('documents.'.$entity.'.pdf');
                Route::put('documents/'.$entity.'/{id}/template', [PrintTemplateController::class, 'assign'])->whereUuid('id')->defaults('entity', $entity)->name('documents.'.$entity.'.template');
            }
        });
    });
