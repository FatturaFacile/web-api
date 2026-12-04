<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\OmnichannelMessaging\Http\Controllers\AccountController;
use Modules\OmnichannelMessaging\Http\Controllers\AnalyticsController;
use Modules\OmnichannelMessaging\Http\Controllers\ConsentController;
use Modules\OmnichannelMessaging\Http\Controllers\MediaController;
use Modules\OmnichannelMessaging\Http\Controllers\MessageController;
use Modules\OmnichannelMessaging\Http\Controllers\TemplateController;
use Modules\OmnichannelMessaging\Http\Controllers\ThreadController;
use Modules\OmnichannelMessaging\Http\Controllers\WebhookController;
use Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature;

/*
|--------------------------------------------------------------------------
| Omnichannel messaging: WhatsApp Business, Telegram bot and SMS gateways (Mod 143 / Issue #389)
|--------------------------------------------------------------------------
*/

// Channel accounts and template management: owners and administrators (module "omnichannel_admin").
Route::prefix('api/v1/omnichannel')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:omnichannel_admin'])
    ->name('omnichannel.')
    ->group(function (): void {
        Route::get('accounts', [AccountController::class, 'index'])->name('accounts.index');
        Route::post('accounts', [AccountController::class, 'store'])->name('accounts.store');
        Route::get('accounts/{id}', [AccountController::class, 'show'])->whereUuid('id')->name('accounts.show');
        Route::put('accounts/{id}', [AccountController::class, 'update'])->whereUuid('id')->name('accounts.update');
        Route::delete('accounts/{id}', [AccountController::class, 'destroy'])->whereUuid('id')->name('accounts.destroy');
        Route::post('accounts/{id}/test-connection', [AccountController::class, 'testConnection'])->whereUuid('id')->name('accounts.test-connection');

        Route::post('templates', [TemplateController::class, 'store'])->name('templates.store');
        Route::put('templates/{id}', [TemplateController::class, 'update'])->whereUuid('id')->name('templates.update');
        Route::delete('templates/{id}', [TemplateController::class, 'destroy'])->whereUuid('id')->name('templates.destroy');
    });

// Inbox, sending, consents and analytics: everyone who talks to customers (module "omnichannel").
Route::prefix('api/v1/omnichannel')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:omnichannel'])
    ->name('omnichannel.')
    ->group(function (): void {
        Route::get('templates', [TemplateController::class, 'index'])->name('templates.index');
        Route::post('templates/preview', [TemplateController::class, 'preview'])->name('templates.preview');
        Route::get('templates/{id}', [TemplateController::class, 'show'])->whereUuid('id')->name('templates.show');

        Route::get('threads', [ThreadController::class, 'index'])->name('threads.index');
        Route::get('threads/{id}', [ThreadController::class, 'show'])->whereUuid('id')->name('threads.show');
        Route::get('threads/{id}/messages', [ThreadController::class, 'messages'])->whereUuid('id')->name('threads.messages');
        Route::post('threads/{id}/reply', [ThreadController::class, 'reply'])->whereUuid('id')->name('threads.reply');
        Route::post('threads/{id}/assign', [ThreadController::class, 'assign'])->whereUuid('id')->name('threads.assign');
        Route::post('threads/{id}/status', [ThreadController::class, 'changeStatus'])->whereUuid('id')->name('threads.status');
        Route::post('threads/{id}/read', [ThreadController::class, 'read'])->whereUuid('id')->name('threads.read');
        Route::get('threads/{id}/compliance', [ThreadController::class, 'compliance'])->whereUuid('id')->name('threads.compliance');
        Route::get('assignees', [ThreadController::class, 'assignees'])->name('assignees');

        Route::post('messages/dispatch', [MessageController::class, 'send'])->name('messages.dispatch');
        Route::get('entities/{entityType}/{entityId}/context', [MessageController::class, 'context'])->whereUuid('entityId')->name('entities.context');

        Route::get('consents', [ConsentController::class, 'index'])->name('consents.index');
        Route::post('consents', [ConsentController::class, 'store'])->name('consents.store');
        Route::post('consents/{id}/opt-out', [ConsentController::class, 'optOut'])->whereUuid('id')->name('consents.opt-out');

        Route::get('analytics', [AnalyticsController::class, 'show'])->name('analytics');
    });

// Public provider callbacks: authenticated by the signature of each provider, never by a user session.
Route::prefix('api/webhooks/omnichannel')
    ->middleware(['api', 'throttle:600,1'])
    ->name('omnichannel.webhooks.')
    ->group(function (): void {
        Route::get('whatsapp/{accountId}', [WebhookController::class, 'verifyWhatsApp'])->name('whatsapp.verify');

        Route::middleware(VerifyOmnichannelWebhookSignature::class)->group(function (): void {
            Route::post('whatsapp/{accountId}', [WebhookController::class, 'whatsApp'])->name('whatsapp.receive');
            Route::post('telegram/{accountId}', [WebhookController::class, 'telegram'])->name('telegram');
            Route::post('sms/{accountId}', [WebhookController::class, 'sms'])->name('sms');
        });
    });

// Temporary signed download of a message PDF, for the gateways and the SMS recipient.
Route::get('api/webhooks/omnichannel/media/{log}', MediaController::class)
    ->middleware(['api', 'signed', 'throttle:120,1'])
    ->name('omnichannel.media');
