<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;

/**
 * Who works the AI governance of the company. The module access rules (config/permissions.php, module "ai_governance") open the door; this policy
 * decides each ability: owners and administrators, or a member (the DPO) granted the permission on the membership.
 *
 *  - ai_governance.view            read the settings, the FinOps dashboard, the register and the sandbox
 *  - ai_governance.manage_policies change the AI policy and the routing rules
 *  - ai_governance.manage_budgets  change the token budgets
 *  - ai_governance.review_hitl     approve or reject the AI results that wait for a human decision
 *  - ai_governance.manage_opt_outs register and revoke the objections of users and persons of the registry
 */
final class AiGovernancePolicy
{
    use ResolvesTenantMembership;

    private const array ROLES = ['owner', 'admin'];

    public function view(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::ROLES, ['ai_governance.view', 'ai_governance.*']);
    }

    public function managePolicies(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::ROLES, ['ai_governance.manage_policies', 'ai_governance.*']);
    }

    public function manageBudgets(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::ROLES, ['ai_governance.manage_budgets', 'ai_governance.*']);
    }

    public function reviewHitl(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::ROLES, ['ai_governance.review_hitl', 'ai_governance.*']);
    }

    public function manageOptOuts(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::ROLES, ['ai_governance.manage_opt_outs', 'ai_governance.*']);
    }

    /**
     * Every member decides on the own AI processing and sees whether a subject objected.
     */
    public function selfService(User $user): bool
    {
        return $this->isMember($user);
    }
}
