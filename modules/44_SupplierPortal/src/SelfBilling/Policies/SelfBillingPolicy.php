<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;

/**
 * Who works on the self-billing records. Reading and writing follow the module access rules of supplier_portal (owner,
 * admin, accountant, purchasing, procurement manager); the policy keeps every record inside the active company and
 * reserves the steps that carry fiscal weight:
 *  - approving or rejecting an agreement (maker-checker): owner, admin, accountant, procurement manager, or
 *    supplier_portal.self_billing_approve; never the user who wrote or submitted the agreement;
 *  - suspending or terminating an agreement: the same roles or supplier_portal.self_billing_approve;
 *  - issuing a run (SDI transmission or publication to the supplier) and cancelling one: owner, admin, accountant, or
 *    supplier_portal.self_billing_issue.
 */
final class SelfBillingPolicy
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

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    public function update(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    /**
     * Approve or reject an agreement. The author and the submitter never decide their own agreement.
     */
    public function approve(User $user, SelfBillingAgreement $agreement): bool
    {
        return $this->isOwnRecord($agreement)
            && (string) $agreement->created_by !== (string) $user->getKey()
            && (string) $agreement->submitted_by !== (string) $user->getKey()
            && $this->hasRoleOrPermission($user, ['owner', 'admin', 'accountant', 'procurement_manager'], ['supplier_portal.self_billing_approve', 'supplier_portal.*']);
    }

    /**
     * Suspend, resume or terminate an agreement.
     */
    public function govern(User $user, SelfBillingAgreement $agreement): bool
    {
        return $this->isOwnRecord($agreement)
            && $this->hasRoleOrPermission($user, ['owner', 'admin', 'accountant', 'procurement_manager'], ['supplier_portal.self_billing_approve', 'supplier_portal.*']);
    }

    /**
     * Issue or cancel a run.
     */
    public function issue(User $user, Model $run): bool
    {
        return $this->isOwnRecord($run)
            && $this->hasRoleOrPermission($user, ['owner', 'admin', 'accountant'], ['supplier_portal.self_billing_issue', 'supplier_portal.*']);
    }
}
