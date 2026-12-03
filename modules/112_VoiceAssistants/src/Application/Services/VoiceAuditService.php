<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;

/**
 * Writes the immutable entries of the audit trail (Mod 005) for the voice assistants: every executed command and every Voice PIN setup, change, reset,
 * failure and lockout, plus the linking and revoking of a surface. The PIN and its hash never reach a payload.
 */
final class VoiceAuditService
{
    public const string MODULE_CODE = 'MODULE_121_VOICE_ASSISTANTS';

    public const string COMMAND_EXECUTED = 'VOICE_COMMAND_EXECUTED';

    public const string COMMAND_BLOCKED = 'VOICE_COMMAND_BLOCKED';

    public const string PIN_SET = 'VOICE_PIN_SET';

    public const string PIN_CHANGED = 'VOICE_PIN_CHANGED';

    public const string PIN_RESET = 'VOICE_PIN_RESET';

    public const string PIN_FAILED = 'VOICE_PIN_FAILED';

    public const string PIN_LOCKED = 'VOICE_PIN_LOCKED';

    public const string PIN_VERIFIED = 'VOICE_PIN_VERIFIED';

    public const string ACCOUNT_LINKED = 'VOICE_ACCOUNT_LINKED';

    public const string ACCOUNT_REVOKED = 'VOICE_ACCOUNT_REVOKED';

    public const string PERMISSIONS_CHANGED = 'VOICE_PERMISSIONS_CHANGED';

    public function __construct(private readonly AuditLedgerInterface $ledger) {}

    public function commandExecuted(VoiceCommandExecutionLog $log): void
    {
        $blocked = $log->status() === 'blocked_pin_required';

        $this->ledger->record(
            action: $blocked ? self::COMMAND_BLOCKED : self::COMMAND_EXECUTED,
            model: $log,
            payloadBefore: null,
            payloadAfter: [
                'voice_platform' => $log->voice_platform->value,
                'resolved_intent_name' => $log->resolved_intent_name,
                'executed_command_or_query' => $log->executed_command_or_query,
                'user_id' => $log->user_id,
                'linking_id' => $log->voice_assistant_account_linking_id,
                'success' => $log->success,
                'error_code' => $log->error_code,
                'requires_pin_verification' => $log->requires_pin_verification,
                'pin_verified' => $log->pin_verified,
                'correlation_id' => $log->correlation_id,
            ],
            moduleCode: self::MODULE_CODE,
        );
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public function linkingEvent(string $action, VoiceAssistantAccountLinking $linking, array $context = []): void
    {
        $this->ledger->record(
            action: $action,
            model: $linking,
            payloadBefore: null,
            payloadAfter: array_merge([
                'user_id' => $linking->user_id,
                'voice_platform' => $linking->voice_platform->value,
                'locale' => $linking->locale->value,
                'is_active' => $linking->is_active,
                'pin_failed_attempts' => $linking->pin_failed_attempts,
                'pin_locked_until' => $linking->pin_locked_until?->toIso8601String(),
            ], $context),
            moduleCode: self::MODULE_CODE,
        );
    }
}
