<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\GrantsInnovation\Http\Controllers\DictionaryController;
use Modules\GrantsInnovation\Http\Controllers\DossierController;
use Modules\GrantsInnovation\Http\Controllers\F24CeilingController;
use Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController;
use Modules\GrantsInnovation\Http\Controllers\ProjectController;
use Modules\GrantsInnovation\Http\Controllers\TimesheetController;

/*
|--------------------------------------------------------------------------
| Grants, R&D tax credits, Transizione 5.0 and Innosuisse (Mod 385 / Issue #631)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/grants')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:grants'])
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('grants.dictionary');
        Route::get('dashboard', [DictionaryController::class, 'dashboard'])->name('grants.dashboard');

        Route::get('projects', [ProjectController::class, 'index'])->name('grants.projects.index');
        Route::post('projects', [ProjectController::class, 'store'])->name('grants.projects.store');
        Route::get('projects/{id}', [ProjectController::class, 'show'])->whereUuid('id')->name('grants.projects.show');
        Route::put('projects/{id}', [ProjectController::class, 'update'])->whereUuid('id')->name('grants.projects.update');
        Route::delete('projects/{id}', [ProjectController::class, 'destroy'])->whereUuid('id')->name('grants.projects.destroy');
        Route::get('projects/{id}/balance', [ProjectController::class, 'balance'])->whereUuid('id')->name('grants.projects.balance');
        Route::get('projects/{id}/innosuisse-export', [ProjectController::class, 'innosuisseExport'])->whereUuid('id')->name('grants.projects.innosuisse-export');
        Route::get('projects/{id}/milestones', [ProjectController::class, 'milestones'])->whereUuid('id')->name('grants.milestones.index');
        Route::post('projects/{id}/milestones', [ProjectController::class, 'storeMilestone'])->whereUuid('id')->name('grants.milestones.store');
        Route::put('projects/{id}/milestones/{milestoneId}', [ProjectController::class, 'updateMilestone'])->whereUuid(['id', 'milestoneId'])->name('grants.milestones.update');
        Route::get('projects/{id}/partner-payments', [ProjectController::class, 'partnerPayments'])->whereUuid('id')->name('grants.partner-payments.index');
        Route::post('projects/{id}/partner-payments', [ProjectController::class, 'storePartnerPayment'])->whereUuid('id')->name('grants.partner-payments.store');
        Route::post('projects/{id}/purchase-orders', [ProjectController::class, 'linkPurchaseOrder'])->whereUuid('id')->name('grants.projects.purchase-orders');
        Route::get('purchase-orders/{id}/annotation', [ProjectController::class, 'annotation'])->whereUuid('id')->name('grants.purchase-orders.annotation');
        Route::post('projects/{id}/dossiers', [DossierController::class, 'store'])->whereUuid('id')->name('grants.dossiers.store');

        Route::get('dossiers', [DossierController::class, 'index'])->name('grants.dossiers.index');
        Route::post('dossiers/simulate', [DossierController::class, 'simulate'])->name('grants.dossiers.simulate');
        Route::get('dossiers/{id}', [DossierController::class, 'show'])->whereUuid('id')->name('grants.dossiers.show');
        Route::put('dossiers/{id}', [DossierController::class, 'update'])->whereUuid('id')->name('grants.dossiers.update');
        Route::post('dossiers/{id}/ex-ante', [DossierController::class, 'exAnte'])->whereUuid('id')->name('grants.dossiers.ex-ante');
        Route::post('dossiers/{id}/interconnection', [DossierController::class, 'interconnection'])->whereUuid('id')->name('grants.dossiers.interconnection');
        Route::post('dossiers/{id}/ex-post', [DossierController::class, 'exPost'])->whereUuid('id')->name('grants.dossiers.ex-post');
        Route::post('dossiers/{id}/auditor-certification', [DossierController::class, 'auditor'])->whereUuid('id')->name('grants.dossiers.auditor');
        Route::post('dossiers/{id}/close', [DossierController::class, 'close'])->whereUuid('id')->name('grants.dossiers.close');
        Route::get('dossiers/{id}/pillars', [DossierController::class, 'pillars'])->whereUuid('id')->name('grants.dossiers.pillars');
        Route::post('dossiers/{id}/sync', [DossierController::class, 'sync'])->whereUuid('id')->name('grants.dossiers.sync');
        Route::post('dossiers/{id}/post-accounting', [DossierController::class, 'postAccounting'])->whereUuid('id')->name('grants.dossiers.post-accounting');
        Route::get('dossiers/{id}/deferred-income', [DossierController::class, 'deferredIncome'])->whereUuid('id')->name('grants.dossiers.deferred-income');

        Route::get('invoice-checks', [InvoiceCheckController::class, 'index'])->name('grants.invoice-checks.index');
        Route::post('invoice-checks/scan', [InvoiceCheckController::class, 'scan'])->name('grants.invoice-checks.scan');
        Route::get('invoice-checks/{id}', [InvoiceCheckController::class, 'show'])->whereUuid('id')->name('grants.invoice-checks.show');
        Route::post('invoice-checks/{id}/regularization', [InvoiceCheckController::class, 'regularize'])->whereUuid('id')->name('grants.invoice-checks.regularize');
        Route::post('invoice-checks/{id}/regularization/complete', [InvoiceCheckController::class, 'completeRegularization'])->whereUuid('id')->name('grants.invoice-checks.regularization-complete');

        Route::get('timesheets', [TimesheetController::class, 'index'])->name('grants.timesheets.index');
        Route::get('timesheets/matrix', [TimesheetController::class, 'matrix'])->name('grants.timesheets.matrix');
        Route::post('timesheets', [TimesheetController::class, 'store'])->name('grants.timesheets.store');
        Route::get('timesheets/{id}', [TimesheetController::class, 'show'])->whereUuid('id')->name('grants.timesheets.show');
        Route::put('timesheets/{id}', [TimesheetController::class, 'update'])->whereUuid('id')->name('grants.timesheets.update');
        Route::delete('timesheets/{id}', [TimesheetController::class, 'destroy'])->whereUuid('id')->name('grants.timesheets.destroy');
        Route::post('timesheets/{id}/submit', [TimesheetController::class, 'submit'])->whereUuid('id')->name('grants.timesheets.submit');
        Route::post('timesheets/{id}/sign', [TimesheetController::class, 'sign'])->whereUuid('id')->name('grants.timesheets.sign');
        Route::post('timesheets/{id}/certify', [TimesheetController::class, 'certify'])->whereUuid('id')->name('grants.timesheets.certify');

        Route::get('f24-ceilings', [F24CeilingController::class, 'index'])->name('grants.f24-ceilings.index');
        Route::post('f24-ceilings/{id}/utilize', [F24CeilingController::class, 'utilize'])->whereUuid('id')->name('grants.f24-ceilings.utilize');
    });
