<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Providers;

use Illuminate\Support\ServiceProvider;
use Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface;
use Modules\VoiceAssistants\Application\Contracts\VoiceIntentHandlerInterface;
use Modules\VoiceAssistants\Application\Intents\CheckCashLiquidityIntentHandler;
use Modules\VoiceAssistants\Application\Intents\CheckItemStockAvailabilityIntentHandler;
use Modules\VoiceAssistants\Application\Intents\CheckMonthlyRevenueIntentHandler;
use Modules\VoiceAssistants\Application\Intents\CheckOverdueInvoicesIntentHandler;
use Modules\VoiceAssistants\Application\Intents\ClockInOutAttendanceIntentHandler;
use Modules\VoiceAssistants\Application\Intents\ConfirmPickByVoiceTaskIntentHandler;
use Modules\VoiceAssistants\Application\Intents\CreateCrmVisitNoteIntentHandler;
use Modules\VoiceAssistants\Application\Intents\CreateFieldServiceReportNoteIntentHandler;
use Modules\VoiceAssistants\Application\Intents\ExecutiveMorningBriefingIntentHandler;
use Modules\VoiceAssistants\Application\Intents\GetNextPickByVoiceTaskIntentHandler;
use Modules\VoiceAssistants\Application\Intents\LogJobOrderHoursIntentHandler;
use Modules\VoiceAssistants\Application\Intents\StartJobOrderTimerIntentHandler;
use Modules\VoiceAssistants\Application\Intents\StopJobOrderTimerIntentHandler;
use Modules\VoiceAssistants\Application\Services\PendingVoiceIntentStore;
use Modules\VoiceAssistants\Application\Services\VoiceIntentRouter;
use Modules\VoiceAssistants\Application\Services\VoiceTextRepository;
use Modules\VoiceAssistants\Speech\SpeechToTextManager;

/**
 * Mod 121 — hands-free voice assistants (Issue #367): Amazon Alexa skill, Google Assistant, Apple Siri Shortcuts and the in-app voice console on one
 * pipeline with OAuth account linking (PKCE), a Zero-Trust personal Voice PIN, fourteen native intents over the real ERP services, pick-by-voice for
 * the warehouse and the shop floor, a pluggable speech to text provider and an immutable execution log that mirrors into the audit trail.
 */
final class VoiceAssistantsServiceProvider extends ServiceProvider
{
    /** @var list<class-string<VoiceIntentHandlerInterface>> */
    private const array INTENT_HANDLERS = [
        ExecutiveMorningBriefingIntentHandler::class,
        CheckCashLiquidityIntentHandler::class,
        CheckMonthlyRevenueIntentHandler::class,
        CheckOverdueInvoicesIntentHandler::class,
        ClockInOutAttendanceIntentHandler::class,
        StartJobOrderTimerIntentHandler::class,
        StopJobOrderTimerIntentHandler::class,
        LogJobOrderHoursIntentHandler::class,
        CreateCrmVisitNoteIntentHandler::class,
        CreateFieldServiceReportNoteIntentHandler::class,
        CheckItemStockAvailabilityIntentHandler::class,
        GetNextPickByVoiceTaskIntentHandler::class,
        ConfirmPickByVoiceTaskIntentHandler::class,
    ];

    public function register(): void
    {
        $this->app->singleton(VoiceTextRepository::class);
        $this->app->singleton(PendingVoiceIntentStore::class);
        $this->app->singleton(SpeechToTextManager::class);
        $this->app->bind(SpeechToTextProviderInterface::class, static fn ($app): SpeechToTextProviderInterface => $app->make(SpeechToTextManager::class)->provider());

        $this->app->singleton(VoiceIntentRouter::class, static function ($app): VoiceIntentRouter {
            $router = new VoiceIntentRouter;

            foreach (self::INTENT_HANDLERS as $handler) {
                $router->register($app->make($handler));
            }

            return $router;
        });
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
