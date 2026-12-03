<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who deals with the change proposals of the suppliers. Reading follows the module access rules (config/permissions.php,
 * "supplier_portal"); the policy keeps every record inside the active company and reserves the decision (approving
 * applies the changes to the purchase order, rejecting closes the proposal) to owners, administrators, purchasing and
 * procurement managers, or members granted supplier_portal.orders_decide.
 */
final class OrderCollaborationPolicy
{
    use ResolvesTenantMembership;

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function view(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    /**
     * Approve or reject a change proposal.
     */
    public function decide(User $user, Model $record): bool
    {
        return $this->isOwnRecord($record)
            && $this->hasRoleOrPermission($user, ['owner', 'admin', 'procurement_manager', 'purchasing'], ['supplier_portal.orders_decide', 'supplier_portal.*']);
    }
}
