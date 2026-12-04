<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;

/**
 * Appends one row to the execution log of the voice assistants and mirrors it into the audit trail. Sensitive slots (the spoken PIN, free dictation
 * of notes) are masked or shortened before they are stored.
 */
final class VoiceExecutionLogger
{
    /** Slots that never reach the log in clear text. */
    private const array MASKED_SLOTS = ['pin', 'voice_pin', 'spoken_pin'];

    public function __construct(private readonly VoiceAuditService $audit) {}

    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     */
    public function write(
        VoicePlatform $platform,
        ?VoiceAssistantAccountLinking $linking,
        ?string $userId,
        string $sessionId,
        ?string $correlationId,
        ?string $utterance,
        ?VoiceIntent $intent,
        ?string $intentName,
        array $slots,
        ?string $executed,
        string $spoken,
        bool $requiresPin,
        bool $pinVerified,
        bool $success,
        ?string $errorCode,
        int $durationMs,
        ?string $tenantId = null,
    ): VoiceCommandExecutionLog {
        $log = new VoiceCommandExecutionLog;
        $log->forceFill([
            'tenant_id' => $tenantId ?? $linking?->tenant_id,
            'user_id' => $userId ?? $linking?->user_id,
            'voice_assistant_account_linking_id' => $linking?->id,
            'voice_platform' => $platform->value,
            'session_id' => mb_substr($sessionId, 0, 191),
            'correlation_id' => $correlationId !== null ? mb_substr($correlationId, 0, 64) : null,
            'transcribed_utterance' => $utterance === null ? null : mb_substr($utterance, 0, 2000),
            'resolved_intent_name' => $intent instanceof VoiceIntent ? $intent->value : $intentName,
            'slot_parameters_json' => $this->sanitise($slots),
            'executed_command_or_query' => $executed,
            'spoken_response_text' => mb_substr($spoken, 0, 4000),
            'requires_pin_verification' => $requiresPin,
            'pin_verified' => $pinVerified,
            'success' => $success,
            'error_code' => $errorCode,
            'execution_duration_ms' => max(0, $durationMs),
        ]);
        $log->save();

        $this->audit->commandExecuted($log);

        return $log;
    }

    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     * @return array<string, string|int|float|bool|null>
     */
    private function sanitise(array $slots): array
    {
        $clean = [];

        foreach ($slots as $name => $value) {
            if (in_array($name, self::MASKED_SLOTS, true)) {
                $clean[$name] = '****';

                continue;
            }

            $clean[$name] = is_string($value) ? mb_substr($value, 0, 500) : $value;
        }

        return $clean;
    }
}
