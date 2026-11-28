<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\EquineVertical\Http\Controllers\BillingController;
use Modules\EquineVertical\Http\Controllers\ClinicalController;
use Modules\EquineVertical\Http\Controllers\CryoController;
use Modules\EquineVertical\Http\Controllers\DictionaryController;
use Modules\EquineVertical\Http\Controllers\DossierController;
use Modules\EquineVertical\Http\Controllers\FarrierController;
use Modules\EquineVertical\Http\Controllers\MedicationController;
use Modules\EquineVertical\Http\Controllers\ReproductionController;
use Modules\EquineVertical\Http\Controllers\StableController;

/*
|--------------------------------------------------------------------------
| Equine veterinary clinics, riding schools and stables (Mod 377 / Issue #623)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:equine'])
    ->group(function (): void {
        Route::get('verticals/equine/dictionary', [DictionaryController::class, 'dictionary'])->name('equine.dictionary');

        Route::prefix('equine')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('equine.dictionary.alias');
            Route::get('compliance', [DossierController::class, 'compliance'])->name('equine.compliance');

            Route::get('dossiers', [DossierController::class, 'index'])->name('equine.dossiers.index');
            Route::post('dossiers', [DossierController::class, 'store'])->name('equine.dossiers.store');
            Route::get('dossiers/{id}', [DossierController::class, 'show'])->whereUuid('id')->name('equine.dossiers.show');
            Route::put('dossiers/{id}', [DossierController::class, 'update'])->whereUuid('id')->name('equine.dossiers.update');
            Route::post('dossiers/{id}/food-chain', [DossierController::class, 'foodChain'])->whereUuid('id')->name('equine.dossiers.food-chain');
            Route::put('dossiers/{id}/shares', [DossierController::class, 'shares'])->whereUuid('id')->name('equine.dossiers.shares');

            Route::get('visits', [ClinicalController::class, 'index'])->name('equine.visits.index');
            Route::post('visits', [ClinicalController::class, 'store'])->name('equine.visits.store');
            Route::get('visits/{id}', [ClinicalController::class, 'show'])->whereUuid('id')->name('equine.visits.show');
            Route::post('visits/{id}/ppe', [ClinicalController::class, 'savePpe'])->whereUuid('id')->name('equine.ppe.save');
            Route::get('ppe/{id}', [ClinicalController::class, 'showPpe'])->whereUuid('id')->name('equine.ppe.show');
            Route::post('ppe/{id}/complete', [ClinicalController::class, 'completePpe'])->whereUuid('id')->name('equine.ppe.complete');
            Route::get('ppe/{id}/report', [ClinicalController::class, 'report'])->whereUuid('id')->name('equine.ppe.report');

            Route::get('substances', [MedicationController::class, 'substances'])->name('equine.substances.index');
            Route::get('medication-lots', [MedicationController::class, 'lots'])->name('equine.medication-lots.index');
            Route::post('medication-lots', [MedicationController::class, 'storeLot'])->name('equine.medication-lots.store');
            Route::get('medications', [MedicationController::class, 'index'])->name('equine.medications.index');
            Route::post('medications/preview', [MedicationController::class, 'preview'])->name('equine.medications.preview');
            Route::post('medications', [MedicationController::class, 'store'])->name('equine.medications.store');

            Route::get('farrier/schedule', [FarrierController::class, 'schedule'])->name('equine.farrier.schedule');
            Route::post('farrier-logs', [FarrierController::class, 'store'])->name('equine.farrier-logs.store');

            Route::get('reproduction/cycles', [ReproductionController::class, 'index'])->name('equine.cycles.index');
            Route::post('reproduction/cycles', [ReproductionController::class, 'store'])->name('equine.cycles.store');
            Route::get('reproduction/cycles/{id}', [ReproductionController::class, 'show'])->whereUuid('id')->name('equine.cycles.show');
            Route::post('reproduction/cycles/{id}/exams', [ReproductionController::class, 'exam'])->whereUuid('id')->name('equine.cycles.exam');
            Route::post('reproduction/cycles/{id}/foaling', [ReproductionController::class, 'foaling'])->whereUuid('id')->name('equine.cycles.foaling');

            Route::get('cryo/map', [CryoController::class, 'map'])->name('equine.cryo.map');
            Route::post('cryo/straws', [CryoController::class, 'straws'])->name('equine.cryo.straws');
            Route::get('cryo/shipments', [CryoController::class, 'shipments'])->name('equine.cryo.shipments.index');
            Route::post('cryo/shipments', [CryoController::class, 'ship'])->name('equine.cryo.shipments.store');
            Route::put('cryo/shipments/{id}', [CryoController::class, 'updateShipment'])->whereUuid('id')->name('equine.cryo.shipments.update');

            Route::get('stable/boxes', [StableController::class, 'index'])->name('equine.stable.boxes.index');
            Route::post('stable/boxes', [StableController::class, 'store'])->name('equine.stable.boxes.store');
            Route::put('stable/boxes/{id}', [StableController::class, 'update'])->whereUuid('id')->name('equine.stable.boxes.update');
            Route::post('stable/boxes/{id}/assign', [StableController::class, 'assign'])->whereUuid('id')->name('equine.stable.boxes.assign');
            Route::get('stable/feeding-sheet', [StableController::class, 'feedingSheet'])->name('equine.stable.feeding-sheet');
            Route::get('stable/diary', [StableController::class, 'diary'])->name('equine.stable.diary.index');
            Route::post('stable/diary', [StableController::class, 'addDiary'])->name('equine.stable.diary.store');

            Route::get('syndicate/preview', [BillingController::class, 'preview'])->name('equine.syndicate.preview');
            Route::post('syndicate/expenses', [BillingController::class, 'addExpense'])->name('equine.syndicate.expenses.store');
            Route::post('syndicate/invoices', [BillingController::class, 'generate'])->name('equine.syndicate.invoices.store');
        });
    });
