<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes the shop data is decided by the module access rules (config/permissions.php, module "erepair"). The policy keeps every
 * record inside the active company and guards the two sensitive abilities: reading the unlock credentials of a customer device (technicians
 * and managers only, every read is logged) and closing a ticket with an incomplete checklist (managers only).
 */
final class RepairPolicy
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

    public function revealCredentials(User $user, Model $ticket): bool
    {
        return $this->isOwnRecord($ticket) && $this->hasRoleOrPermission($user, ['owner', 'admin', 'technician', 'operations_manager', 'service_manager'], ['erepair.credentials']);
    }

    public function overrideChecklist(User $user): bool
    {
        return $this->hasRoleOrPermission($user, ['owner', 'admin', 'operations_manager', 'service_manager'], ['erepair.override']);
    }
}
