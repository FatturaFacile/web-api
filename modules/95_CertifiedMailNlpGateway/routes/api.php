<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController;
use Modules\CertifiedMailNlpGateway\Http\Controllers\DeadlineController;
use Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController;
use Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController;

/*
|--------------------------------------------------------------------------
| Mail-to-ERP NLP gateway for certified mail: PEC (IT) and IncaMail / PrivaSphere (CH) (Mod 306 / Issue #552)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/certified-mail')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:certified_mail'])
    ->group(function (): void {
        Route::get('presets', [AccountController::class, 'presets'])->name('certified-mail.presets');

        Route::get('accounts', [AccountController::class, 'index'])->name('certified-mail.accounts.index');
        Route::post('accounts', [AccountController::class, 'store'])->name('certified-mail.accounts.store');
        Route::get('accounts/{id}', [AccountController::class, 'show'])->whereUuid('id')->name('certified-mail.accounts.show');
        Route::put('accounts/{id}', [AccountController::class, 'update'])->whereUuid('id')->name('certified-mail.accounts.update');
        Route::delete('accounts/{id}', [AccountController::class, 'destroy'])->whereUuid('id')->name('certified-mail.accounts.destroy');
        Route::post('accounts/{id}/test-connection', [AccountController::class, 'test'])->whereUuid('id')->name('certified-mail.accounts.test');
        Route::post('accounts/{id}/sync', [AccountController::class, 'sync'])->whereUuid('id')->name('certified-mail.accounts.sync');

        Route::get('messages', [MessageController::class, 'index'])->name('certified-mail.messages.index');
        Route::get('messages/{id}', [MessageController::class, 'show'])->whereUuid('id')->name('certified-mail.messages.show');
        Route::post('messages/{id}/assign', [MessageController::class, 'assign'])->whereUuid('id')->name('certified-mail.messages.assign');
        Route::post('messages/{id}/acknowledge', [MessageController::class, 'acknowledge'])->whereUuid('id')->name('certified-mail.messages.acknowledge');
        Route::post('messages/{id}/link-entity', [MessageController::class, 'linkEntity'])->whereUuid('id')->name('certified-mail.messages.link');
        Route::post('messages/{id}/triage', [MessageController::class, 'triage'])->whereUuid('id')->name('certified-mail.messages.triage');
        Route::post('messages/{id}/reply', [MessageController::class, 'reply'])->whereUuid('id')->name('certified-mail.messages.reply');
        Route::post('messages/{id}/preserve', [MessageController::class, 'preserve'])->whereUuid('id')->name('certified-mail.messages.preserve');
        Route::get('messages/{id}/download/{kind}', [MessageController::class, 'download'])->whereUuid('id')->name('certified-mail.messages.download');
        Route::get('messages/{id}/attachments/{attachmentId}/download', [MessageController::class, 'downloadAttachment'])->whereUuid(['id', 'attachmentId'])->name('certified-mail.attachments.download');
        Route::get('entity-lookup', [MessageController::class, 'entityLookup'])->name('certified-mail.entity-lookup');

        Route::get('deadlines', [DeadlineController::class, 'index'])->name('certified-mail.deadlines.index');
        Route::post('deadlines/{id}/resolve', [DeadlineController::class, 'resolve'])->whereUuid('id')->name('certified-mail.deadlines.resolve');
        Route::get('dashboard-stats', [DeadlineController::class, 'stats'])->name('certified-mail.dashboard');

        Route::get('reply-templates', [TemplateController::class, 'index'])->name('certified-mail.templates.index');
        Route::post('reply-templates', [TemplateController::class, 'store'])->name('certified-mail.templates.store');
        Route::put('reply-templates/{id}', [TemplateController::class, 'update'])->whereUuid('id')->name('certified-mail.templates.update');
        Route::delete('reply-templates/{id}', [TemplateController::class, 'destroy'])->whereUuid('id')->name('certified-mail.templates.destroy');
        Route::post('reply-templates/{id}/render', [TemplateController::class, 'render'])->whereUuid('id')->name('certified-mail.templates.render');
    });
