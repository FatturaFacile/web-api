<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SiemAccessLogs\Domain\Services\HashChain;
use Modules\SiemAccessLogs\Models\UserAccessLog;

/**
 * @mixin UserAccessLog
 */
final class AccessLogResource extends JsonResource
{
    /**
     * @param  array{id: string, name: string|null, email: string|null}|null  $user
     */
    public function __construct(UserAccessLog $resource, private readonly ?array $user = null)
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
            'chain_sequence' => $this->chain_sequence,
            'event_type' => $this->event_type->value,
            'anomaly' => $this->anomaly?->value,
            'user' => $this->user,
            'user_id' => $this->user_id,
            'email_attempted' => $this->email_attempted,
            'ip_address' => $this->ip_address,
            'geo_country_code' => $this->geo_country_code,
            'geo_city' => $this->geo_city,
            'geo_latitude' => $this->geo_latitude === null ? null : (float) $this->geo_latitude,
            'geo_longitude' => $this->geo_longitude === null ? null : (float) $this->geo_longitude,
            'user_agent' => $this->user_agent,
            'client_platform' => $this->client_platform->value,
            'device_fingerprint' => $this->device_fingerprint,
            'is_sysadmin_action' => $this->is_sysadmin_action,
            'metadata' => $this->metadata ?? [],
            'occurred_at' => $this->occurred_at->clone()->utc()->toIso8601String(),
            'previous_hash' => $this->previous_hash,
            'immutable_hash' => $this->immutable_hash,
            // The record matches its own hash (an edited row shows false); the continuity of the whole chain is the verify-chain endpoint.
            'hash_verified' => hash_equals((new HashChain)->hash($this->previous_hash, $this->chainPayload()), (string) $this->immutable_hash),
        ];
    }
}
