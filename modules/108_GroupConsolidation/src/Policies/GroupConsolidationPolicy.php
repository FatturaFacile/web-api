<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes is decided by the module access rules (config/permissions.php, module "group_consolidation"). The policy keeps every record inside
 * the active company and reserves the finalization of a perimeter (group_consolidation.finalize) to owners, administrators, accountants and members granted
 * that permission.
 */
final class GroupConsolidationPolicy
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

    public function delete(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    public function finalize(User $user, Model $record): bool
    {
        return $this->isOwnRecord($record) && $this->hasRoleOrPermission($user, ['owner', 'admin', 'accountant'], ['group_consolidation.finalize', 'group_consolidation.*']);
    }
}
