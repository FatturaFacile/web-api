<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes is decided by the module access rules (config/permissions.php, module "quality_maintenance"). The policy keeps every record inside
 * the active company and reserves the sign-off of an 8D closure and the override of an inspection disposition to owners, administrators and members
 * granted quality_maintenance.approve.
 */
final class QualityMaintenancePolicy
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

    public function approve(User $user, Model $record): bool
    {
        return $this->isOwnRecord($record) && $this->hasRoleOrPermission($user, ['owner', 'admin'], ['quality_maintenance.approve', 'quality_maintenance.*']);
    }
}
