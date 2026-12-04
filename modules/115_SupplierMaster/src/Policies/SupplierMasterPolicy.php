<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;

/**
 * Who may take the sensitive supplier decisions: grant a purchase order override, approve or reject an onboarding and
 * change the rating and block policy. Plain reading and editing of the master data follows the module access rules of
 * procurement (config/permissions.php).
 */
final class SupplierMasterPolicy
{
    use ResolvesTenantMembership;

    public function override(User $user): bool
    {
        return $this->hasRoleOrPermission($user, (array) config('supplier_master.override_roles'), ['supplier_master.override', 'supplier_master.*']);
    }

    public function decide(User $user): bool
    {
        return $this->hasRoleOrPermission($user, (array) config('supplier_master.decision_roles'), ['supplier_master.decide', 'supplier_master.*']);
    }

    public function configure(User $user): bool
    {
        return $this->hasRoleOrPermission($user, ['owner', 'admin', 'procurement_manager', 'cfo', 'compliance_officer'], ['supplier_master.configure', 'supplier_master.*']);
    }
}
