<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;
use Modules\SiemAccessLogs\Models\Concerns\AppendOnly;

/**
 * One authentication or session event, chained to the previous one of its tenant (or of the system chain) by SHA-256.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $chain_key
 * @property int $chain_sequence
 * @property string|null $user_id
 * @property string|null $email_attempted
 * @property AccessEventType $event_type
 * @property AccessAnomaly|null $anomaly
 * @property string|null $ip_address
 * @property string|null $geo_country_code
 * @property string|null $geo_city
 * @property string|null $geo_latitude
 * @property string|null $geo_longitude
 * @property string|null $user_agent
 * @property ClientPlatform $client_platform
 * @property string|null $device_fingerprint
 * @property bool $is_sysadmin_action
 * @property array<string, mixed>|null $metadata
 * @property CarbonInterface $occurred_at
 * @property string $previous_hash
 * @property string $immutable_hash
 */
final class UserAccessLog extends Model
{
    use AppendOnly;
    use HasUuids;

    public $timestamps = false;

    protected $table = 'user_access_logs';

    protected $guarded = [];

    protected $dateFormat = 'Y-m-d H:i:s.u';

    protected function casts(): array
    {
        return [
            'event_type' => AccessEventType::class,
            'anomaly' => AccessAnomaly::class,
            'client_platform' => ClientPlatform::class,
            'is_sysadmin_action' => 'boolean',
            'metadata' => 'array',
            'geo_latitude' => 'decimal:7',
            'geo_longitude' => 'decimal:7',
            'occurred_at' => 'datetime',
        ];
    }

    /**
     * Rows of the tenant only (null: the system chain of failed sign-ins that belong to no tenant).
     *
     * @param  Builder<UserAccessLog>  $query
     * @return Builder<UserAccessLog>
     */
    public function scopeForTenant(Builder $query, ?string $tenantId): Builder
    {
        return $tenantId === null ? $query->whereNull('tenant_id') : $query->where('tenant_id', $tenantId);
    }

    /**
     * The fields the hash covers: everything but the hash itself.
     *
     * @return array<string, mixed>
     */
    public function chainPayload(): array
    {
        return [
            'id' => (string) $this->id,
            'tenant_id' => $this->tenant_id,
            'chain_sequence' => (int) $this->chain_sequence,
            'user_id' => $this->user_id,
            'email_attempted' => $this->email_attempted,
            'event_type' => $this->event_type->value,
            'anomaly' => $this->anomaly?->value,
            'ip_address' => $this->ip_address,
            'geo_country_code' => $this->geo_country_code,
            'geo_city' => $this->geo_city,
            'geo_latitude' => $this->geo_latitude === null ? null : number_format((float) $this->geo_latitude, 7, '.', ''),
            'geo_longitude' => $this->geo_longitude === null ? null : number_format((float) $this->geo_longitude, 7, '.', ''),
            'user_agent' => $this->user_agent,
            'client_platform' => $this->client_platform->value,
            'device_fingerprint' => $this->device_fingerprint,
            'is_sysadmin_action' => (bool) $this->is_sysadmin_action,
            'metadata' => $this->metadata ?? [],
            'occurred_at' => $this->occurred_at->clone()->utc()->format('Y-m-d\TH:i:s.u\Z'),
        ];
    }
}
