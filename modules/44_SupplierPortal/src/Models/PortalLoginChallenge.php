<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A one-time login challenge: the hashed 6-digit code and magic link token of a login (purpose LOGIN), the pending
 * second factor of a login that already proved the first (SECOND_FACTOR), or the email code that confirms enabling
 * the email second factor (ENABLE_2FA). Never stores a plaintext secret.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $portal_user_id
 * @property string $purpose
 * @property string $email
 * @property string|null $code_hash
 * @property string|null $link_token_hash
 * @property int $attempts
 * @property int $max_attempts
 * @property Carbon $expires_at
 * @property Carbon|null $consumed_at
 * @property string|null $ip_address
 * @property string|null $user_agent
 */
final class PortalLoginChallenge extends BaseEnterpriseModel
{
    public const string Login = 'LOGIN';

    public const string SecondFactor = 'SECOND_FACTOR';

    public const string EnableTwoFactor = 'ENABLE_2FA';

    protected $table = 'supplier_portal_login_challenges';

    /**
     * Hashes of one-time secrets never reach the audit trail.
     *
     * @var list<string>
     */
    protected $auditExclude = ['code_hash', 'link_token_hash'];

    protected function casts(): array
    {
        return [
            'attempts' => 'integer',
            'max_attempts' => 'integer',
            'expires_at' => 'datetime',
            'consumed_at' => 'datetime',
        ];
    }

    public function isUsable(): bool
    {
        return $this->consumed_at === null && $this->expires_at->isFuture() && $this->attempts < $this->max_attempts;
    }

    /**
     * @return BelongsTo<SupplierPortalUser, $this>
     */
    public function user(): BelongsTo
    {
        return $this->belongsTo(SupplierPortalUser::class, 'portal_user_id');
    }
}
