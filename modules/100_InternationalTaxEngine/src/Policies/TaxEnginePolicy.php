<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;

/**
 * Who reads and writes the tax engine is decided by the module access rules (config/permissions.php, module "tax_engine"). The policy keeps every
 * action inside the active company: the member of the company only; the global reference rows (rates, rules) are read-only for everybody and the
 * handlers refuse their modification.
 */
final class TaxEnginePolicy
{
    use ResolvesTenantMembership;

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    public function update(User $user): bool
    {
        return $this->isMember($user);
    }

    public function delete(User $user): bool
    {
        return $this->isMember($user);
    }
}
