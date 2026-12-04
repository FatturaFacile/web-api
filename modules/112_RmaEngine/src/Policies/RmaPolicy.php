<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Module access (config/permissions.php, module "rma_engine") decides who reads and writes. The policy keeps every record inside the active
 * company and reserves approving or rejecting a return, settling it financially and overriding the return window to owners, administrators and
 * members granted rma_engine.approve.
 */
final class RmaPolicy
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

    public function approve(User $user, Model $record): bool
    {
        return $this->isOwnRecord($record) && $this->mayApprove($user);
    }

    public function mayApprove(User $user): bool
    {
        return $this->hasRoleOrPermission($user, ['owner', 'admin'], ['rma_engine.approve', 'rma_engine.*']);
    }
}
