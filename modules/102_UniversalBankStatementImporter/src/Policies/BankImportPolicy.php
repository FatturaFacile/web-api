<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes the import engine is decided by the module access rules (config/permissions.php, module "treasury"); the policy keeps every
 * record inside the active company: a member of the company, on records of the company or (read only) the global system presets.
 */
final class BankImportPolicy
{
    use ResolvesTenantMembership;

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function view(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isVisibleRecord($record);
    }

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    public function update(User $user, Model|string|null $record = null): bool
    {
        return $this->isMember($user) && ($record instanceof Model ? $this->isOwnRecord($record) : true);
    }

    public function delete(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }
}
