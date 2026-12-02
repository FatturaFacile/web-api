<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;

/**
 * An open access of a user (Bearer token or cookie session) with the device, address and location it came from. `jwt_id_jti` identifies it
 * (`t:<token id>` for a Bearer token, `s:<sha256 of the session id>` for the browser session); a revoked row refuses the next request.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $user_id
 * @property string $jwt_id_jti
 * @property string $refresh_token_family_id
 * @property ClientPlatform $client_platform
 * @property string|null $ip_address
 * @property string|null $geo_country_code
 * @property string|null $geo_city
 * @property string|null $user_agent
 * @property string|null $device_fingerprint
 * @property CarbonInterface $started_at
 * @property CarbonInterface $last_activity_at
 * @property CarbonInterface|null $expires_at
 * @property CarbonInterface|null $revoked_at
 * @property string|null $revoked_by_user_id
 * @property string|null $revocation_reason
 */
final class ActiveUserSession extends Model
{
    use HasUuids;

    public $timestamps = false;

    protected $table = 'active_user_sessions';

    protected $guarded = [];

    protected function casts(): array
    {
        return [
            'client_platform' => ClientPlatform::class,
            'started_at' => 'datetime',
            'last_activity_at' => 'datetime',
            'expires_at' => 'datetime',
            'revoked_at' => 'datetime',
        ];
    }

    public function isRevoked(): bool
    {
        return $this->revoked_at !== null;
    }

    /**
     * @param  Builder<ActiveUserSession>  $query
     * @return Builder<ActiveUserSession>
     */
    public function scopeForTenant(Builder $query, string $tenantId): Builder
    {
        return $query->where('tenant_id', $tenantId);
    }

    /**
     * Not revoked and not expired.
     *
     * @param  Builder<ActiveUserSession>  $query
     * @return Builder<ActiveUserSession>
     */
    public function scopeLive(Builder $query): Builder
    {
        return $query->whereNull('revoked_at')->where(fn (Builder $q) => $q->whereNull('expires_at')->orWhere('expires_at', '>', now()));
    }
}
