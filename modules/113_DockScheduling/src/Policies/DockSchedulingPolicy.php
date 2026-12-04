<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Policies;

use App\Models\User;
use App\Services\Tenancy\TenantContext;

/**
 * Authorization of the dock scheduling module.
 *  - viewAny: every member of the company (the yard display and the calendar are read-only).
 *  - operate: appointments, gate check-in actions, call to dock and the milestones: warehouse, procurement, logistics staff, administrators and accountants.
 *  - manage: the dock configuration and the module settings: owners, administrators, managers and warehouse / procurement managers.
 */
final class DockSchedulingPolicy
{
    private const array OperateRoles = ['owner', 'admin', 'accountant', 'manager', 'operator', 'production', 'warehouse', 'technician', 'procurement_manager', 'purchasing', 'member'];

    private const array ManageRoles = ['owner', 'admin', 'manager', 'warehouse', 'procurement_manager'];

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function viewAny(User $user): bool
    {
        return $this->membership($user) !== null;
    }

    public function operate(User $user): bool
    {
        return $this->allows($user, self::OperateRoles, ['dock_scheduling.write', 'dock_scheduling.*']);
    }

    public function manage(User $user): bool
    {
        return $this->allows($user, self::ManageRoles, ['dock_scheduling.manage', 'dock_scheduling.*']);
    }

    /**
     * @param  list<string>  $roles
     * @param  list<string>  $grants
     */
    private function allows(User $user, array $roles, array $grants): bool
    {
        $membership = $this->membership($user);

        if ($membership === null) {
            return false;
        }

        if (in_array($membership->role, $roles, true)) {
            return true;
        }

        $permissions = is_string($membership->permissions) ? json_decode($membership->permissions, true) : $membership->permissions;

        return array_intersect(is_array($permissions) ? $permissions : [], ['*', ...$grants]) !== [];
    }

    private function membership(User $user): ?object
    {
        $tenantId = $this->tenantContext->getTenantId();

        if ($tenantId === null || $tenantId === '') {
            return null;
        }

        return $user->tenants()->where('tenants.id', $tenantId)->first()?->pivot;
    }
}
