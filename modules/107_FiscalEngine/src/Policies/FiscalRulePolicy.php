<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Modules\FiscalEngine\Models\FiscalRule;

/**
 * Members read the global and company rules; only the rows of the company can be changed (the global statutory rows are read-only).
 */
final class FiscalRulePolicy
{
    use ResolvesTenantMembership;

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function view(User $user, FiscalRule $rule): bool
    {
        return $this->isMember($user) && $this->isVisibleRecord($rule);
    }

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    public function update(User $user, FiscalRule $rule): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($rule);
    }

    public function delete(User $user, FiscalRule $rule): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($rule);
    }
}
