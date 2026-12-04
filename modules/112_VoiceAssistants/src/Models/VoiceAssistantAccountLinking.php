<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Models;

use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * A voice surface linked to one user: an Alexa skill, a Google Assistant action, the Siri Shortcuts of a phone or the in-app console. It carries the
 * personal Voice PIN (only its hash), the failed-attempt lockout, the short elevation window opened by a valid PIN and the intents the user allows.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $user_id
 * @property VoicePlatform $voice_platform
 * @property string|null $display_name
 * @property string|null $oauth_client_id
 * @property string|null $access_token_hash
 * @property CarbonInterface|null $access_token_expires_at
 * @property string|null $refresh_token_hash
 * @property CarbonInterface|null $refresh_token_expires_at
 * @property string|null $external_account_id
 * @property string|null $device_fingerprint
 * @property string|null $voice_pin_hash
 * @property int $pin_failed_attempts
 * @property CarbonInterface|null $pin_locked_until
 * @property CarbonInterface|null $pin_set_at
 * @property CarbonInterface|null $voice_pin_verified_until
 * @property list<string>|null $allowed_voice_intents_json
 * @property VoiceLocale $locale
 * @property bool $is_active
 * @property CarbonInterface|null $last_used_at
 * @property CarbonInterface|null $revoked_at
 */
final class VoiceAssistantAccountLinking extends BaseEnterpriseModel
{
    protected $table = 'voice_account_linkings';

    /** @var list<string> */
    protected $hidden = ['voice_pin_hash', 'access_token_hash', 'refresh_token_hash'];

    /** The hash of the PIN and of the tokens never enter the immutable audit ledger. */
    protected array $auditExclude = ['voice_pin_hash', 'access_token_hash', 'refresh_token_hash'];

    protected function casts(): array
    {
        return [
            'voice_platform' => VoicePlatform::class,
            'locale' => VoiceLocale::class,
            'allowed_voice_intents_json' => 'array',
            'access_token_expires_at' => 'datetime',
            'refresh_token_expires_at' => 'datetime',
            'pin_failed_attempts' => 'integer',
            'pin_locked_until' => 'datetime',
            'pin_set_at' => 'datetime',
            'voice_pin_verified_until' => 'datetime',
            'is_active' => 'boolean',
            'last_used_at' => 'datetime',
            'revoked_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<User, $this> */
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class);
    }

    /** @return HasMany<VoiceCommandExecutionLog, $this> */
    public function executionLogs(): HasMany
    {
        return $this->hasMany(VoiceCommandExecutionLog::class, 'voice_assistant_account_linking_id');
    }

    public function hasPin(): bool
    {
        return $this->voice_pin_hash !== null && $this->voice_pin_hash !== '';
    }

    public function isPinLocked(): bool
    {
        return $this->pin_locked_until !== null && $this->pin_locked_until->isFuture();
    }

    public function isPinElevated(): bool
    {
        return $this->voice_pin_verified_until !== null && $this->voice_pin_verified_until->isFuture();
    }

    /**
     * A null list means that the user never restricted the link: every configurable intent is allowed.
     */
    public function allowsIntent(VoiceIntent $intent): bool
    {
        if ($intent === VoiceIntent::VerifySpokenSecurityPin) {
            return true;
        }

        $allowed = $this->allowed_voice_intents_json;

        return $allowed === null || in_array($intent->value, $allowed, true);
    }

    /**
     * @return list<string>
     */
    public function effectiveIntents(): array
    {
        return $this->allowed_voice_intents_json
            ?? array_map(static fn (VoiceIntent $intent): string => $intent->value, VoiceIntent::configurable());
    }
}
