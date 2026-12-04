<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController;
use Modules\CollaborationWorkspace\Http\Controllers\DeliveryController;
use Modules\CollaborationWorkspace\Http\Controllers\IdentityController;
use Modules\CollaborationWorkspace\Http\Controllers\IntegrationController;
use Modules\CollaborationWorkspace\Http\Controllers\WebhookController;
use Modules\CollaborationWorkspace\Http\Middleware\VerifySlackSignature;
use Modules\CollaborationWorkspace\Http\Middleware\VerifyTeamsBotToken;

/*
|--------------------------------------------------------------------------
| Microsoft Teams, Slack and Google Workspace integration (Mod 120 / Issue #366)
|--------------------------------------------------------------------------
*/

// Every member: the status, the personal account links and the own calendar bindings (module "collaboration_personal"). Connecting a workspace
// (purpose workspace of the OAuth endpoints) is checked again against "collaboration_workspace" by the form request.
Route::prefix('api/v1/collaboration')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:collaboration_personal'])
    ->name('collaboration.workspace.')
    ->group(function (): void {
        Route::get('status', [IntegrationController::class, 'status'])->name('status');
        Route::post('oauth/{platform}/authorize-url', [IntegrationController::class, 'authorizeUrl'])->name('oauth.authorize-url');
        Route::post('oauth/{platform}/callback', [IntegrationController::class, 'callback'])->name('oauth.callback');

        Route::post('identity/link', [IdentityController::class, 'link'])->name('identity.link');
        Route::delete('identity/unlink/{platform}', [IdentityController::class, 'unlink'])->name('identity.unlink');

        Route::get('calendar-bindings', [CalendarBindingController::class, 'index'])->name('calendar-bindings.index');
        Route::get('calendar-providers/{provider}/calendars', [CalendarBindingController::class, 'calendars'])->name('calendar-providers.calendars');
        Route::post('calendar-bindings', [CalendarBindingController::class, 'store'])->name('calendar-bindings.store');
        Route::patch('calendar-bindings/{id}', [CalendarBindingController::class, 'update'])->whereUuid('id')->name('calendar-bindings.update');
        Route::delete('calendar-bindings/{id}', [CalendarBindingController::class, 'destroy'])->whereUuid('id')->name('calendar-bindings.destroy');
        Route::post('calendar-bindings/{id}/sync-now', [CalendarBindingController::class, 'syncNow'])->whereUuid('id')->name('calendar-bindings.sync-now');
    });

// Owners and administrators: the connected workspaces and the delivery log of the approval cards (module "collaboration_workspace").
Route::prefix('api/v1/collaboration')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:collaboration_workspace'])
    ->name('collaboration.workspace.')
    ->group(function (): void {
        Route::patch('integrations/{id}', [IntegrationController::class, 'update'])->whereUuid('id')->name('integrations.update');
        Route::delete('integrations/{id}', [IntegrationController::class, 'destroy'])->whereUuid('id')->name('integrations.destroy');
        Route::get('integrations/{id}/channels', [IntegrationController::class, 'channels'])->whereUuid('id')->name('integrations.channels');
        Route::post('integrations/{id}/health-check', [IntegrationController::class, 'healthCheck'])->whereUuid('id')->name('integrations.health-check');
        Route::get('deliveries', [DeliveryController::class, 'index'])->name('deliveries.index');
    });

// Public callbacks of the platforms: authenticated by the Bot Framework bearer JWT (Teams) or the request signature (Slack), never by a user session.
Route::prefix('api/webhooks/collaboration')
    ->middleware(['api', 'throttle:600,1'])
    ->name('collaboration.workspace.webhooks.')
    ->group(function (): void {
        Route::post('teams/messages', [WebhookController::class, 'teams'])->middleware(VerifyTeamsBotToken::class)->name('teams');

        Route::middleware(VerifySlackSignature::class)->group(function (): void {
            Route::post('slack/events', [WebhookController::class, 'slackEvents'])->name('slack.events');
            Route::post('slack/interactions', [WebhookController::class, 'slackInteractions'])->name('slack.interactions');
        });
    });
