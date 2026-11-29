<?php

declare(strict_types=1);

namespace Modules\SolarOm\Policies;

use App\Models\User;
use App\Services\Tenancy\TenantContext;

/**
 * Authorization of the solar O&M module.
 *  - viewAny: owners, administrators, accountants (also read-only), operations managers, technicians and members.
 *  - manage: plants, twin, telemetry, thermography, campaigns and the regulatory register: owners, administrators, accountants,
 *    operations managers, technicians and members.
 *  - bill: generation of the invoices and credit notes: owners, administrators and accountants only.
 */
final class SolarOmPolicy
{
    private const array ReadRoles = ['owner', 'admin', 'accountant', 'accountant_readonly', 'operations_manager', 'technician', 'member'];

    private const array ManageRoles = ['owner', 'admin', 'accountant', 'operations_manager', 'technician', 'member'];

    private const array BillRoles = ['owner', 'admin', 'accountant'];

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function viewAny(User $user): bool
    {
        return $this->allows($user, self::ReadRoles, ['solar_om.read', 'solar_om.write', 'solar_om.bill', 'solar_om.*']);
    }

    public function manage(User $user): bool
    {
        return $this->allows($user, self::ManageRoles, ['solar_om.write', 'solar_om.bill', 'solar_om.*']);
    }

    public function bill(User $user): bool
    {
        return $this->allows($user, self::BillRoles, ['solar_om.bill', 'solar_om.*']);
    }

    /**
     * @param  list<string>  $roles
     * @param  list<string>  $grants
     */
    private function allows(User $user, array $roles, array $grants): bool
    {
        $tenantId = $this->tenantContext->getTenantId();

        if ($tenantId === null || $tenantId === '') {
            return false;
        }

        $membership = $user->tenants()->where('tenants.id', $tenantId)->first()?->pivot;

        if ($membership === null) {
            return false;
        }

        if (in_array($membership->role, $roles, true)) {
            return true;
        }

        $permissions = is_string($membership->permissions) ? json_decode($membership->permissions, true) : $membership->permissions;

        return array_intersect(is_array($permissions) ? $permissions : [], ['*', ...$grants]) !== [];
    }
}
