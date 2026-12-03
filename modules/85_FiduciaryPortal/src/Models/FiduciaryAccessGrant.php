<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Modules\FiduciaryPortal\Domain\Enums\GrantAccessLevel;

/**
 * Client-scoped access of an external accountant: invited by e-mail, accepted with a one-time token, limited to some
 * sections and to a period, with an expiry and a revocation. Only the SHA-256 of the token is stored.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $invitee_email
 * @property string|null $invitee_name
 * @property string $role
 * @property GrantAccessLevel $access_level
 * @property list<string>|null $scopes
 * @property Carbon|null $period_from
 * @property Carbon|null $period_to
 * @property Carbon $expires_at
 * @property string $token_hash
 * @property string|null $invited_by
 * @property string|null $user_id
 * @property Carbon|null $accepted_at
 * @property Carbon|null $revoked_at
 * @property string|null $revoked_by
 * @property string|null $revoke_reason
 */
final class FiduciaryAccessGrant extends BaseEnterpriseModel
{
    protected $table = 'fiduciary_access_grants';

    protected $hidden = ['token_hash'];

    protected function casts(): array
    {
        return [
            'access_level' => GrantAccessLevel::class,
            'scopes' => 'array',
            'period_from' => 'date',
            'period_to' => 'date',
            'expires_at' => 'datetime',
            'accepted_at' => 'datetime',
            'revoked_at' => 'datetime',
        ];
    }

    /**
     * pending (not accepted yet), active, expired or revoked.
     */
    public function status(): string
    {
        return match (true) {
            $this->revoked_at !== null => 'revoked',
            $this->expires_at->isPast() => 'expired',
            $this->accepted_at === null => 'pending',
            default => 'active',
        };
    }
}
