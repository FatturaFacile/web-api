<?php

declare(strict_types=1);

namespace Modules\Inventory\Policies;

use App\Models\User;
use Modules\Inventory\Models\InventoryPeriodClosing;
use Modules\Inventory\Services\InventoryPermissionChecker;

/**
 * Any member of the tenant reads the closings; closing needs `inventory.period.close`, reopening the separate (and
 * more restricted) `inventory.period.reopen`. Tenant admins hold both through their role.
 */
final class InventoryPeriodClosingPolicy
{
    public function __construct(private readonly InventoryPermissionChecker $permissions) {}

    public function viewAny(User $user): bool
    {
        return $this->permissions->isMember($user);
    }

    public function view(User $user, InventoryPeriodClosing $closing): bool
    {
        return $this->sameTenant($closing) && $this->permissions->isMember($user);
    }

    public function close(User $user): bool
    {
        return $this->permissions->allows($user, InventoryPermissionChecker::PERIOD_CLOSE);
    }

    public function reopen(User $user, InventoryPeriodClosing $closing): bool
    {
        return $this->sameTenant($closing) && $this->permissions->allows($user, InventoryPermissionChecker::PERIOD_REOPEN);
    }

    private function sameTenant(InventoryPeriodClosing $closing): bool
    {
        return (string) $closing->tenant_id === (string) $this->permissions->currentTenantId();
    }
}
