<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * A linking without its secrets: the PIN hash and the token hashes never leave the server, only the state of the PIN does.
 *
 * @mixin VoiceAssistantAccountLinking
 */
final class LinkingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'user_id' => $this->user_id,
            'user' => $this->whenLoaded('user', fn (): array => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email]),
            'voice_platform' => $this->voice_platform->value,
            'display_name' => $this->display_name,
            'locale' => $this->locale->value,
            'oauth_client_id' => $this->oauth_client_id,
            'is_active' => $this->is_active,
            'has_pin' => $this->hasPin(),
            'pin_set_at' => $this->pin_set_at?->toIso8601String(),
            'pin_failed_attempts' => $this->pin_failed_attempts,
            'pin_locked' => $this->isPinLocked(),
            'pin_locked_until' => $this->isPinLocked() ? $this->pin_locked_until?->toIso8601String() : null,
            'pin_elevated_until' => $this->isPinElevated() ? $this->voice_pin_verified_until?->toIso8601String() : null,
            'allowed_voice_intents' => $this->effectiveIntents(),
            'last_used_at' => $this->last_used_at?->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
