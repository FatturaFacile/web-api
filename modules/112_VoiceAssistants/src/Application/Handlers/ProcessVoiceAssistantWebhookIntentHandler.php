<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Auth;
use Modules\VoiceAssistants\Application\Commands\ProcessVoiceAssistantWebhookIntentCommand;
use Modules\VoiceAssistants\Application\Commands\VerifySpokenSecurityPinCommand;
use Modules\VoiceAssistants\Application\Services\PendingVoiceIntentStore;
use Modules\VoiceAssistants\Application\Services\VoiceAccessGuard;
use Modules\VoiceAssistants\Application\Services\VoiceExecutionLogger;
use Modules\VoiceAssistants\Application\Services\VoiceIntentRouter;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Application\Services\VoicePinService;
use Modules\VoiceAssistants\Application\Services\VoiceSpeechRenderer;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Application\Support\VoiceRequest;
use Modules\VoiceAssistants\Application\Support\VoiceResponse;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;
use Throwable;

/**
 * The single door of every spoken command, whatever the platform: Alexa, Google Assistant, Siri Shortcuts, the phone app and the browser console all end
 * here with a normalised request.
 *
 * 1. The tenant of the linking becomes the active tenant and its user the acting user; a suspended or revoked link answers nothing.
 * 2. The intent must be allowed on the link and by the role of the user in the company.
 * 3. Zero trust: financial intents (and every business intent on a shared smart speaker) need the Voice PIN. Without a verified PIN the intent and its
 *    slots wait encrypted in the cache and the user is challenged; the spoken PIN resumes it in the same turn. Three wrong PINs lock the PIN.
 * 4. The intent handler runs against the real ERP services, the answer is rendered as plain text and SSML in the locale, and the command is written to
 *    the immutable execution log and the audit trail.
 */
final class ProcessVoiceAssistantWebhookIntentHandler
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly VoiceIntentRouter $router,
        private readonly VoiceAccessGuard $guard,
        private readonly PendingVoiceIntentStore $pending,
        private readonly VerifySpokenSecurityPinHandler $pinVerifier,
        private readonly VoiceSpeechRenderer $renderer,
        private readonly VoiceExecutionLogger $logger,
        private readonly VoiceLinkingService $linkings,
    ) {}

    public function handle(ProcessVoiceAssistantWebhookIntentCommand $command): VoiceResponse
    {
        $linking = $command->linking;
        $request = $command->request;
        $locale = $request->locale;
        $tenant = Tenant::query()->find($linking->tenant_id);
        $user = User::query()->find($linking->user_id);

        if (! $tenant instanceof Tenant || ! $user instanceof User) {
            return $this->silent('error.account_unavailable', $locale);
        }

        return $this->tenants->runWithTenant($tenant, function () use ($request, $linking, $user, $tenant, $locale): VoiceResponse {
            $previousLocale = app()->getLocale();
            $previousUser = Auth::user();
            app()->setLocale($locale->language());
            Auth::setUser($user);

            try {
                $started = hrtime(true);

                if (! $this->isUsable($linking, $user, (string) $tenant->id)) {
                    return $this->respond($request, $linking, $user, $started, null, new IntentResult([['error.account_unavailable', []]], 'VoiceAccount::unavailable', [], false, 'account_unavailable'), false, false, []);
                }

                return $this->route($request, $linking, $user, $started);
            } finally {
                app()->setLocale($previousLocale);

                if ($previousUser !== null) {
                    Auth::setUser($previousUser);
                }
            }
        });
    }

    private function route(VoiceRequest $request, VoiceAssistantAccountLinking $linking, User $user, int $started): VoiceResponse
    {
        $this->linkings->touch($linking);

        $simple = match ($request->type) {
            VoiceRequest::TYPE_LAUNCH => new IntentResult([['session.welcome', ['name' => (string) $user->name]]], 'Voice::launch', [], true, null, true, 'session.help'),
            VoiceRequest::TYPE_HELP => new IntentResult([['session.help', []]], 'Voice::help', [], true, null, true, 'session.help'),
            VoiceRequest::TYPE_STOP => new IntentResult([['session.goodbye', []]], 'Voice::stop'),
            VoiceRequest::TYPE_SESSION_ENDED => null,
            default => null,
        };

        if ($request->type === VoiceRequest::TYPE_SESSION_ENDED) {
            $this->pending->forget((string) $linking->id, $request->sessionId);

            return new VoiceResponse('', '<speak></speak>', true);
        }

        if ($simple !== null) {
            return $this->respond($request, $linking, $user, $started, null, $simple, false, false, []);
        }

        $intent = $request->intent ?? ($request->intentName !== null ? VoiceIntent::resolve($request->intentName) : null);

        if ($intent === null) {
            return $this->respond($request, $linking, $user, $started, null, new IntentResult([['session.fallback', []]], 'Voice::fallback', [], false, 'intent_not_recognised', true, 'session.help'), false, false, $request->slots);
        }

        if ($intent === VoiceIntent::VerifySpokenSecurityPin) {
            return $this->verifyPin($request, $linking, $user, $started);
        }

        return $this->dispatch($request, $linking, $user, $started, $intent, $request->slots, $request->utterance, []);
    }

    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     * @param  list<array{0: string, 1: array<string, mixed>}>  $leading  sentences spoken before the answer (the PIN was accepted)
     */
    private function dispatch(VoiceRequest $request, VoiceAssistantAccountLinking $linking, User $user, int $started, VoiceIntent $intent, array $slots, ?string $utterance, array $leading): VoiceResponse
    {
        $tenantId = (string) $linking->tenant_id;
        $needsPin = $intent->requiresPin($request->platform);

        if (! $linking->allowsIntent($intent)) {
            return $this->respond($request, $linking, $user, $started, $intent, IntentResult::fail('error.intent_not_allowed', 'intent_not_allowed', 'VoiceAccess::linking'), $needsPin, false, $slots, $leading);
        }

        if (! $this->guard->allows($user, $tenantId, $intent)) {
            return $this->respond($request, $linking, $user, $started, $intent, IntentResult::fail('error.permission_denied', 'permission_denied', VoiceAccessGuard::class), $needsPin, false, $slots, $leading);
        }

        if (! $this->router->supports($intent)) {
            return $this->respond($request, $linking, $user, $started, $intent, IntentResult::fail('error.not_supported', 'intent_not_supported', VoiceIntentRouter::class), $needsPin, false, $slots, $leading);
        }

        $linking->refresh();
        $elevated = $linking->isPinElevated();

        if ($needsPin && ! $elevated) {
            return $this->challenge($request, $linking, $user, $started, $intent, $slots, $utterance, $leading);
        }

        $context = new VoiceExecutionContext($user, $linking, $request->platform, $request->locale, $request->sessionId, $slots, $elevated, $utterance);

        try {
            $result = $this->router->handlerFor($intent)->handle($context);
        } catch (Throwable $exception) {
            report($exception);
            $result = IntentResult::fail('error.execution_failed', 'execution_failed', $this->router->handlerFor($intent)::class);
        }

        return $this->respond($request, $linking, $user, $started, $intent, $result, $needsPin, $needsPin, $slots, $leading, $utterance);
    }

    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     * @param  list<array{0: string, 1: array<string, mixed>}>  $leading
     */
    private function challenge(VoiceRequest $request, VoiceAssistantAccountLinking $linking, User $user, int $started, VoiceIntent $intent, array $slots, ?string $utterance, array $leading): VoiceResponse
    {
        $executed = 'VoicePin::challenge';

        if (! $linking->hasPin()) {
            return $this->respond($request, $linking, $user, $started, $intent, IntentResult::fail('pin.not_set', 'pin_not_set', $executed), true, false, $slots, $leading, $utterance);
        }

        if ($linking->isPinLocked()) {
            $minutes = max(1, (int) ceil(now()->diffInSeconds($linking->pin_locked_until, false) / 60));

            return $this->respond($request, $linking, $user, $started, $intent, IntentResult::fail('pin.locked', 'pin_locked', $executed, ['minutes' => SpokenValue::number($minutes)]), true, false, $slots, $leading, $utterance);
        }

        $this->pending->put((string) $linking->id, $request->sessionId, $intent, $slots, $utterance);

        return $this->respond(
            $request,
            $linking,
            $user,
            $started,
            $intent,
            new IntentResult([['pin.required', []]], $executed, [], false, 'pin_required', true, 'pin.required_reprompt'),
            true,
            false,
            $slots,
            $leading,
            $utterance,
            true,
        );
    }

    private function verifyPin(VoiceRequest $request, VoiceAssistantAccountLinking $linking, User $user, int $started): VoiceResponse
    {
        $executed = VerifySpokenSecurityPinCommand::class;
        $intent = VoiceIntent::VerifySpokenSecurityPin;
        $pin = $request->slotString('pin') ?? $request->slotString('spoken_pin');

        if ($pin === null) {
            return $this->respond($request, $linking, $user, $started, $intent, new IntentResult([['pin.ask', []]], $executed, [], false, 'pin_missing', true, 'pin.required_reprompt'), true, false, $request->slots, [], $request->utterance, true);
        }

        $outcome = $this->pinVerifier->handle(new VerifySpokenSecurityPinCommand($linking, $pin, $request->sessionId));

        if ($outcome['result'] === VoicePinService::RESULT_VALID) {
            $pending = $outcome['pending'];

            if ($pending === null) {
                return $this->respond($request, $linking, $user, $started, $intent, new IntentResult([['pin.accepted_nothing_pending', []]], $executed, ['resumed' => false], true, null, true, 'session.help'), true, true, $request->slots, [], $request->utterance);
            }

            // The verification itself is logged first; the resumed intent writes its own entry.
            $this->respond($request, $linking, $user, $started, $intent, new IntentResult([['pin.accepted', []]], $executed, ['resumed' => true], true), true, true, $request->slots, [], $request->utterance);

            return $this->dispatch(
                $request->withIntent($pending['intent'], $pending['slots']),
                $linking,
                $user,
                $started,
                $pending['intent'],
                $pending['slots'],
                $pending['utterance'],
                [['pin.accepted', []]],
            );
        }

        $result = match ($outcome['result']) {
            VoicePinService::RESULT_INVALID => new IntentResult([['pin.invalid', ['attempts' => SpokenValue::number($outcome['attempts_left'])]]], $executed, ['attempts_left' => $outcome['attempts_left']], false, 'pin_invalid', true, 'pin.required_reprompt'),
            VoicePinService::RESULT_LOCKED => new IntentResult([['pin.locked_now', ['minutes' => SpokenValue::number((int) config('voice_assistant.pin.lockout_minutes', 15))]]], $executed, ['locked_until' => $outcome['locked_until']], false, 'pin_locked'),
            default => new IntentResult([['pin.not_set', []]], $executed, [], false, 'pin_not_set'),
        };

        return $this->respond($request, $linking, $user, $started, $intent, $result, true, false, $request->slots, [], $request->utterance, $outcome['result'] === VoicePinService::RESULT_INVALID);
    }

    /**
     * Renders the answer, writes the log and the audit entry, and builds the response.
     *
     * @param  array<string, string|int|float|bool|null>  $slots
     * @param  list<array{0: string, 1: array<string, mixed>}>  $leading
     */
    private function respond(
        VoiceRequest $request,
        VoiceAssistantAccountLinking $linking,
        User $user,
        int $started,
        ?VoiceIntent $intent,
        IntentResult $result,
        bool $requiresPin,
        bool $pinVerified,
        array $slots,
        array $leading = [],
        ?string $utterance = null,
        bool $pinChallenge = false,
        bool $writeLog = true,
    ): VoiceResponse {
        $rendered = $this->renderer->render([...$leading, ...$result->speech], $request->locale);
        $reprompt = $result->continueSession && $result->repromptKey !== null ? $this->renderer->renderKey($result->repromptKey, $request->locale) : null;
        $log = null;

        if ($writeLog) {
            $log = $this->logger->write(
                platform: $request->platform,
                linking: $linking,
                userId: (string) $user->id,
                sessionId: $request->sessionId,
                correlationId: $request->correlationId,
                utterance: $utterance ?? $request->utterance,
                intent: $intent,
                intentName: $request->intentName ?? $request->type,
                slots: $slots,
                executed: $result->executed,
                spoken: $rendered['plain'],
                requiresPin: $requiresPin,
                pinVerified: $pinVerified,
                success: $result->success,
                errorCode: $result->errorCode,
                durationMs: (int) round((hrtime(true) - $started) / 1_000_000),
            );
        }

        return new VoiceResponse(
            speech: $rendered['plain'],
            ssml: $rendered['ssml'],
            endSession: ! $result->continueSession,
            reprompt: $reprompt['plain'] ?? null,
            intent: $intent,
            success: $result->success,
            errorCode: $result->errorCode,
            pinRequired: $pinChallenge,
            data: $result->data,
            logId: $log?->id,
        );
    }

    private function silent(string $key, VoiceLocale $locale): VoiceResponse
    {
        $rendered = $this->renderer->renderKey($key, $locale);

        return new VoiceResponse($rendered['plain'], $rendered['ssml'], true, null, null, false, 'account_unavailable');
    }

    private function isUsable(VoiceAssistantAccountLinking $linking, User $user, string $tenantId): bool
    {
        return $linking->is_active
            && $user->is_active
            && $user->tenants()->where('tenants.id', $tenantId)->whereNull('tenant_user.suspended_at')->exists();
    }
}
