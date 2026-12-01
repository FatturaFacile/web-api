<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;

/**
 * Who reads the vendor ratings and who sets the rating rules. Reading and recalculating follow the module access rules
 * (config/permissions.php, module "supplier_portal"); changing the weights and thresholds of the company is reserved to
 * owners, administrators, procurement managers and members granted supplier_portal.vendor_rating_manage.
 */
final class VendorRatingPolicy
{
    use ResolvesTenantMembership;

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function recalculate(User $user): bool
    {
        return $this->isMember($user);
    }

    /**
     * Change the weight and threshold profile.
     */
    public function manageProfile(User $user): bool
    {
        return $this->hasRoleOrPermission($user, ['owner', 'admin', 'procurement_manager'], ['supplier_portal.vendor_rating_manage', 'supplier_portal.*']);
    }
}
