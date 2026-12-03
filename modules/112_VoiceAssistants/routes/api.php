<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\VoiceAssistants\Http\Controllers\AudioController;
use Modules\VoiceAssistants\Http\Controllers\IntentController;
use Modules\VoiceAssistants\Http\Controllers\LinkingController;
use Modules\VoiceAssistants\Http\Controllers\LogController;
use Modules\VoiceAssistants\Http\Controllers\OAuthController;
use Modules\VoiceAssistants\Http\Controllers\WebhookController;
use Modules\VoiceAssistants\Http\Middleware\VerifyAlexaRequestSignature;
use Modules\VoiceAssistants\Http\Middleware\VerifyGoogleAssistantWebhook;

/*
|--------------------------------------------------------------------------
| Hands-free voice assistants: Amazon Alexa, Google Assistant, Siri Shortcuts and the in-app voice console (Mod 121 / Issue #367)
|--------------------------------------------------------------------------
*/

// Signed-in users (session or token) of the company: their linkings, the Voice PIN, the commands of their surfaces, the audit viewer and the catalog.
Route::prefix('api/v1/voice')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:voice_assistant'])
    ->name('voice.')
    ->group(function (): void {
        Route::get('linkings', [LinkingController::class, 'index'])->name('linkings.index');
        Route::post('linkings', [LinkingController::class, 'store'])->name('linkings.store');
        Route::post('linkings/pairing-code', [LinkingController::class, 'pairingCode'])->name('linkings.pairing-code');
        Route::get('linkings/{id}', [LinkingController::class, 'show'])->whereUuid('id')->name('linkings.show');
        Route::patch('linkings/{id}', [LinkingController::class, 'update'])->whereUuid('id')->name('linkings.update');
        Route::delete('linkings/{id}', [LinkingController::class, 'destroy'])->whereUuid('id')->name('linkings.destroy');
        Route::put('linkings/{id}/pin', [LinkingController::class, 'setPin'])->whereUuid('id')->name('linkings.pin.set');
        Route::delete('linkings/{id}/pin', [LinkingController::class, 'resetPin'])->whereUuid('id')->name('linkings.pin.reset');

        Route::get('oauth/setup', [OAuthController::class, 'setup'])->name('oauth.setup');
        Route::post('oauth/authorize', [OAuthController::class, 'grant'])->name('oauth.authorize');

        Route::post('intents/execute', [IntentController::class, 'execute'])->name('intents.execute');
        Route::post('audio/transcribe-and-execute', [AudioController::class, 'transcribeAndExecute'])->middleware('throttle:30,1')->name('audio.execute');

        Route::get('catalog/manifests', [IntentController::class, 'manifests'])->name('catalog.manifests');
        Route::get('catalog/intents', [IntentController::class, 'intents'])->name('catalog.intents');

        Route::get('logs', [LogController::class, 'index'])->name('logs.index');
        Route::get('logs/{id}', [LogController::class, 'show'])->whereUuid('id')->name('logs.show');
    });

// Public endpoints of the platforms and of paired devices. They carry no session: the voice access token (or the Alexa signature) identifies the
// linking, and the linking identifies the company and the user.
Route::prefix('api/v1/voice')
    ->middleware(['api'])
    ->name('voice.public.')
    ->group(function (): void {
        Route::post('webhooks/alexa', [WebhookController::class, 'alexa'])->middleware([VerifyAlexaRequestSignature::class, 'throttle:120,1'])->name('webhooks.alexa');
        Route::post('webhooks/google-assistant', [WebhookController::class, 'google'])->middleware([VerifyGoogleAssistantWebhook::class, 'throttle:120,1'])->name('webhooks.google');
        Route::post('oauth/token', [OAuthController::class, 'token'])->middleware('throttle:30,1')->name('oauth.token');
        Route::post('pairing/redeem', [OAuthController::class, 'redeem'])->middleware('throttle:10,1')->name('pairing.redeem');
        Route::post('device/intents/execute', [IntentController::class, 'deviceExecute'])->middleware('throttle:120,1')->name('device.execute');
    });
