<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A bearer session of a supplier portal user: only the SHA-256 of the token is stored.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $portal_user_id
 * @property string $token_hash
 * @property bool $two_factor_verified
 * @property Carbon $expires_at
 * @property Carbon|null $last_used_at
 * @property Carbon|null $revoked_at
 * @property string|null $ip_address
 * @property string|null $user_agent
 */
final class PortalSession extends BaseEnterpriseModel
{
    protected $table = 'supplier_portal_sessions';

    /**
     * Token hashes and usage counters never reach the audit trail.
     *
     * @var list<string>
     */
    protected $auditExclude = ['token_hash', 'last_used_at'];

    protected function casts(): array
    {
        return [
            'two_factor_verified' => 'boolean',
            'expires_at' => 'datetime',
            'last_used_at' => 'datetime',
            'revoked_at' => 'datetime',
        ];
    }

    public function isUsable(): bool
    {
        return $this->revoked_at === null && $this->expires_at->isFuture();
    }

    /**
     * @return BelongsTo<SupplierPortalUser, $this>
     */
    public function user(): BelongsTo
    {
        return $this->belongsTo(SupplierPortalUser::class, 'portal_user_id');
    }
}
