<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController;
use Modules\ConversationalPortalAiBot\Http\Controllers\ChatFileController;
use Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController;
use Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController;
use Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController;
use Modules\ConversationalPortalAiBot\Http\Controllers\WebhookController;
use Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey;
use Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal;

/*
|--------------------------------------------------------------------------
| Conversational portal AI bot for customers and suppliers (Mod 307 / Issue #553)
|--------------------------------------------------------------------------
*/

/*
| Back office: channel configuration, knowledge base and the live handoff desk of the customer care.
*/
Route::prefix('api/v1/portal-chatbot')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:portal_chatbot'])
    ->whereUuid('id')
    ->group(function (): void {
        Route::get('handoffs', [HandoffConsoleController::class, 'index'])->name('portal-chatbot.handoffs.index');
        Route::get('handoffs/{id}', [HandoffConsoleController::class, 'show'])->name('portal-chatbot.handoffs.show');
        Route::get('handoffs/{id}/messages', [HandoffConsoleController::class, 'messages'])->name('portal-chatbot.handoffs.messages');
        Route::post('handoffs/{id}/claim', [HandoffConsoleController::class, 'claim'])->name('portal-chatbot.handoffs.claim');
        Route::post('handoffs/{id}/reply', [HandoffConsoleController::class, 'reply'])->name('portal-chatbot.handoffs.reply');
        Route::post('handoffs/{id}/resolve', [HandoffConsoleController::class, 'resolve'])->name('portal-chatbot.handoffs.resolve');

        Route::get('options', [ChannelConfigController::class, 'options'])->name('portal-chatbot.options');
        Route::get('channels', [ChannelConfigController::class, 'index'])->name('portal-chatbot.channels.index');
        Route::post('channels', [ChannelConfigController::class, 'store'])->name('portal-chatbot.channels.store');
        Route::get('channels/{id}', [ChannelConfigController::class, 'show'])->name('portal-chatbot.channels.show');
        Route::put('channels/{id}', [ChannelConfigController::class, 'update'])->name('portal-chatbot.channels.update');
        Route::post('channels/{id}/rotate-key', [ChannelConfigController::class, 'rotateKey'])->name('portal-chatbot.channels.rotate-key');
        Route::delete('channels/{id}', [ChannelConfigController::class, 'destroy'])->name('portal-chatbot.channels.destroy');

        Route::get('knowledge/documents', [KnowledgeController::class, 'index'])->name('portal-chatbot.knowledge.index');
        Route::post('knowledge/documents', [KnowledgeController::class, 'store'])->name('portal-chatbot.knowledge.store');
        Route::delete('knowledge/documents/{sourceType}/{sourceId}', [KnowledgeController::class, 'destroy'])->name('portal-chatbot.knowledge.destroy');
        Route::get('knowledge/status', [KnowledgeController::class, 'status'])->name('portal-chatbot.knowledge.status');
        Route::post('knowledge/reindex', [KnowledgeController::class, 'reindex'])->name('portal-chatbot.knowledge.reindex');
    });

/*
| The chat widget API: the same eight calls for the signed-in customer (portal session), the signed-in supplier (supplier portal token) and the anonymous
| visitor (public key of the widget). The middleware of each entrance decides who is talking; the controller never reads it from the payload.
*/
$widgetRoutes = static function (string $name): void {
    Route::get('widget-config', [PortalChatController::class, 'widgetConfig'])->name($name.'.config');
    Route::post('sessions', [PortalChatController::class, 'start'])->name($name.'.sessions.start');
    Route::get('sessions/{id}/messages', [PortalChatController::class, 'messages'])->whereUuid('id')->name($name.'.sessions.messages');
    Route::post('sessions/{id}/messages', [PortalChatController::class, 'send'])->whereUuid('id')->name($name.'.sessions.send');
    Route::post('sessions/{id}/handoff', [PortalChatController::class, 'handoff'])->whereUuid('id')->name($name.'.sessions.handoff');
    Route::post('sessions/{id}/rating', [PortalChatController::class, 'rate'])->whereUuid('id')->name($name.'.sessions.rating');
    Route::post('sessions/{id}/cards/invoice-download', [PortalChatController::class, 'invoiceDownload'])->whereUuid('id')->name($name.'.cards.invoice-download');
    Route::post('sessions/{id}/cards/payment-intent', [PortalChatController::class, 'paymentIntent'])->whereUuid('id')->name($name.'.cards.payment-intent');
};

Route::prefix('api/v1/portal/chatbot')
    ->middleware(['api', 'locale', 'throttle:120,1', 'portal.session'])
    ->group(fn () => $widgetRoutes('portal-chatbot.portal'));

Route::prefix('api/v1/supplier-self-service/chatbot')
    ->middleware(['api', 'locale', 'throttle:120,1', AuthenticateSupplierPortal::class])
    ->group(fn () => $widgetRoutes('portal-chatbot.supplier'));

Route::prefix('api/v1/chatbot/public/{publicKey}')
    ->middleware(['api', 'locale', 'throttle:60,1', ResolveChatbotPublicKey::class.':web'])
    ->group(fn () => $widgetRoutes('portal-chatbot.public'));

/*
| Signed, short-lived link of the invoice cards (the signature binds invoice, company and account).
*/
Route::get('api/v1/chatbot/files/invoices/{invoice}', [ChatFileController::class, 'invoice'])
    ->middleware(['api', 'signed', 'throttle:30,1'])
    ->whereUuid('invoice')
    ->name('portal-chatbot.files.invoice');

/*
| Omnichannel bridges: Telegram and the WhatsApp Business cloud API (Mod 143). Authenticated by the provider's secret, not by a user.
*/
Route::prefix('api/v1/chatbot/webhooks')
    ->middleware(['api', 'throttle:240,1'])
    ->group(function (): void {
        Route::post('telegram/{publicKey}', [WebhookController::class, 'telegram'])->middleware(ResolveChatbotPublicKey::class.':telegram')->name('portal-chatbot.webhooks.telegram');
        Route::get('whatsapp/{publicKey}', [WebhookController::class, 'whatsappVerify'])->middleware(ResolveChatbotPublicKey::class.':whatsapp')->name('portal-chatbot.webhooks.whatsapp.verify');
        Route::post('whatsapp/{publicKey}', [WebhookController::class, 'whatsapp'])->middleware(ResolveChatbotPublicKey::class.':whatsapp')->name('portal-chatbot.webhooks.whatsapp');
    });
