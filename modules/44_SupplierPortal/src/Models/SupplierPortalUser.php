<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Contracts\Translation\HasLocalePreference;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Notifications\Notifiable;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\PortalUserRole;
use Modules\SupplierPortal\Enums\PortalUserStatus;

/**
 * A person of a supplier organisation who logs in to the supplier portal without a password: a one-time code or magic
 * link by email, and optionally a second factor (TOTP or email code).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $name
 * @property string $email
 * @property string $org_role
 * @property string $status
 * @property string|null $locale
 * @property bool $two_factor_enabled
 * @property string|null $two_factor_method
 * @property string|null $two_factor_secret
 * @property string|null $two_factor_pending_secret
 * @property int|null $two_factor_last_step
 * @property string|null $invited_by_user_id
 * @property string|null $invited_by_portal_user_id
 * @property Carbon|null $invited_at
 * @property Carbon|null $suspended_at
 * @property Carbon|null $last_login_at
 * @property string|null $last_login_ip
 */
final class SupplierPortalUser extends BaseEnterpriseModel implements HasLocalePreference
{
    use Notifiable;

    protected $table = 'supplier_portal_users';

    /**
     * @var list<string>
     */
    protected $hidden = ['two_factor_secret', 'two_factor_pending_secret'];

    /**
     * Secrets never reach the audit trail.
     *
     * @var list<string>
     */
    protected $auditExclude = ['two_factor_secret', 'two_factor_pending_secret', 'two_factor_last_step'];

    protected function casts(): array
    {
        return [
            'two_factor_enabled' => 'boolean',
            'two_factor_secret' => 'encrypted',
            'two_factor_pending_secret' => 'encrypted',
            'two_factor_last_step' => 'integer',
            'invited_at' => 'datetime',
            'suspended_at' => 'datetime',
            'last_login_at' => 'datetime',
        ];
    }

    public function roleEnum(): PortalUserRole
    {
        return PortalUserRole::from((string) $this->org_role);
    }

    public function statusEnum(): PortalUserStatus
    {
        return PortalUserStatus::from((string) $this->status);
    }

    public function isActive(): bool
    {
        return (string) $this->status === PortalUserStatus::Active->value;
    }

    public function managesUsers(): bool
    {
        return $this->roleEnum()->managesUsers();
    }

    public function preferredLocale(): string
    {
        return in_array($this->locale, ['it', 'de', 'fr', 'en'], true) ? (string) $this->locale : (string) config('app.locale', 'it');
    }

    public function routeNotificationForMail(): string
    {
        return (string) $this->email;
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }

    /**
     * @return HasMany<PortalSession, $this>
     */
    public function sessions(): HasMany
    {
        return $this->hasMany(PortalSession::class, 'portal_user_id');
    }
}
