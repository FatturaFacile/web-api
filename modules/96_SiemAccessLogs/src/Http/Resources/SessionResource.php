<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SiemAccessLogs\Models\ActiveUserSession;

/**
 * @mixin ActiveUserSession
 */
final class SessionResource extends JsonResource
{
    /**
     * @param  array{id: string, name: string|null, email: string|null}|null  $user
     */
    public function __construct(ActiveUserSession $resource, private readonly ?array $user = null, private readonly ?string $currentSessionId = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'user' => $this->user,
            'user_id' => $this->user_id,
            'client_platform' => $this->client_platform->value,
            'ip_address' => $this->ip_address,
            'geo_country_code' => $this->geo_country_code,
            'geo_city' => $this->geo_city,
            'user_agent' => $this->user_agent,
            'device_fingerprint' => $this->device_fingerprint,
            'started_at' => $this->started_at->toIso8601String(),
            'last_activity_at' => $this->last_activity_at->toIso8601String(),
            'expires_at' => $this->expires_at?->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'revoked_by_user_id' => $this->revoked_by_user_id,
            'revocation_reason' => $this->revocation_reason,
            'is_current' => $this->currentSessionId !== null && $this->currentSessionId === (string) $this->id,
            'status' => $this->isRevoked() ? 'revoked' : ($this->expires_at !== null && $this->expires_at->isPast() ? 'expired' : 'active'),
        ];
    }
}
