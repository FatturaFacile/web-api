<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes is decided by the module access rules (config/permissions.php, module "manufacturing_costing"). The policy keeps every record
 * inside the active company and reserves the freeze of a standard cost version (manufacturing.costing.freeze) and the settlement of a production order
 * (manufacturing.costing.settle) to owners, administrators, accountants and members granted those permissions.
 */
final class ManufacturingCostingPolicy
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

    public function freeze(User $user, Model $record): bool
    {
        return $this->isOwnRecord($record) && $this->hasRoleOrPermission($user, ['owner', 'admin', 'accountant'], ['manufacturing.costing.freeze', 'manufacturing_costing.*']);
    }

    public function settle(User $user, Model $record): bool
    {
        return $this->isOwnRecord($record) && $this->hasRoleOrPermission($user, ['owner', 'admin', 'accountant'], ['manufacturing.costing.settle', 'manufacturing_costing.*']);
    }
}
