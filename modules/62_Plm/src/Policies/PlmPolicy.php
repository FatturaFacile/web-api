<?php

declare(strict_types=1);

namespace Modules\Plm\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes the PLM records is decided by the module access rules (config/permissions.php, module
 * "plm"). The policy keeps every record inside the active company.
 */
final class PlmPolicy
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
     * Approving or retiring a technical document is reserved to owners, administrators, production and technical staff
     * (or members granted plm.approve).
     */
    public function approveDocument(User $user, Model $record): bool
    {
        return $this->hasRoleOrPermission($user, ['owner', 'admin', 'production', 'technician'], ['plm.approve']) && $this->isOwnRecord($record);
    }

    public function delete(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }
}
