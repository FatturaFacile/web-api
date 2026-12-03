<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Models;

use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use LogicException;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * One spoken command, written once and never changed: what was heard, which intent it resolved to, what ran, what was answered and whether the Voice PIN
 * was needed and verified. Updates and deletes are refused so the log stays a faithful record.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $user_id
 * @property string|null $voice_assistant_account_linking_id
 * @property VoicePlatform $voice_platform
 * @property string|null $session_id
 * @property string|null $correlation_id
 * @property string|null $transcribed_utterance
 * @property string|null $resolved_intent_name
 * @property array<string, mixed>|null $slot_parameters_json
 * @property string|null $executed_command_or_query
 * @property string|null $spoken_response_text
 * @property bool $requires_pin_verification
 * @property bool $pin_verified
 * @property bool $success
 * @property string|null $error_code
 * @property int $execution_duration_ms
 * @property CarbonInterface|null $created_at
 */
final class VoiceCommandExecutionLog extends BaseEnterpriseModel
{
    protected $table = 'voice_command_execution_logs';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw new LogicException('A voice command execution log is immutable.');
        });
        self::deleting(static function (): never {
            throw new LogicException('A voice command execution log is immutable.');
        });
    }

    protected function casts(): array
    {
        return [
            'voice_platform' => VoicePlatform::class,
            'slot_parameters_json' => 'array',
            'requires_pin_verification' => 'boolean',
            'pin_verified' => 'boolean',
            'success' => 'boolean',
            'execution_duration_ms' => 'integer',
        ];
    }

    /** @return BelongsTo<User, $this> */
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class);
    }

    /** @return BelongsTo<VoiceAssistantAccountLinking, $this> */
    public function linking(): BelongsTo
    {
        return $this->belongsTo(VoiceAssistantAccountLinking::class, 'voice_assistant_account_linking_id');
    }

    /**
     * success, blocked_pin_required or failed: the three states of the audit viewer.
     */
    public function status(): string
    {
        if ($this->success) {
            return 'success';
        }

        return $this->requires_pin_verification && ! $this->pin_verified ? 'blocked_pin_required' : 'failed';
    }
}
