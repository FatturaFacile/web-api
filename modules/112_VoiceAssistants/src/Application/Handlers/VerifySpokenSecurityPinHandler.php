<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use Modules\VoiceAssistants\Application\Commands\VerifySpokenSecurityPinCommand;
use Modules\VoiceAssistants\Application\Services\PendingVoiceIntentStore;
use Modules\VoiceAssistants\Application\Services\VoicePinService;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Validates the spoken PIN with the rate limit of the PIN service (three mistakes lock it for fifteen minutes). A valid PIN opens the elevation
 * window and releases the pending intent of the conversation so the caller can run it in the same turn; a lockout throws the pending intent away.
 */
final class VerifySpokenSecurityPinHandler
{
    public function __construct(private readonly VoicePinService $pins, private readonly PendingVoiceIntentStore $pending) {}

    /**
     * @return array{result: string, attempts_left: int, locked_until: ?string, pending: array{intent: VoiceIntent, slots: array<string, string|int|float|bool|null>, utterance: ?string}|null}
     */
    public function handle(VerifySpokenSecurityPinCommand $command): array
    {
        $linking = $command->linking;
        $outcome = $this->pins->verify($linking, $command->spokenPin);
        $pending = null;

        if ($outcome['result'] === VoicePinService::RESULT_VALID) {
            $pending = $this->pending->pull((string) $linking->id, $command->sessionId);
        } elseif (in_array($outcome['result'], [VoicePinService::RESULT_LOCKED, VoicePinService::RESULT_NOT_SET], true)) {
            $this->pending->forget((string) $linking->id, $command->sessionId);
        }

        return $outcome + ['pending' => $pending];
    }
}
