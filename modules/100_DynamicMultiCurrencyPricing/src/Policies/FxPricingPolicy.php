<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes the dynamic pricing records is decided by the module access rules (config/permissions.php, modules "fx_pricing" and
 * "fx_pricing_guard"). The policy keeps every record inside the active company (the shipped rounding profiles are read-only to everybody) and
 * limits the unlock of a blocked margin alert to the approvers.
 */
final class FxPricingPolicy
{
    use ResolvesTenantMembership;

    public const string APPROVE_PERMISSION = 'approve-margin-override';

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function view(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isVisibleRecord($record);
    }

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    public function update(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    public function delete(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    /**
     * Whether the user may unlock (approve) or reject a blocked margin alert: owners, administrators, sales managers and the members granted
     * `approve-margin-override`.
     */
    public function approveMarginOverride(User $user): bool
    {
        return $this->hasRoleOrPermission($user, array_values((array) config('fx_pricing.approver_roles', ['owner', 'admin', 'sales_manager'])), [self::APPROVE_PERMISSION]);
    }
}
