<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;

final class BulkOperationsPolicy
{
    use ResolvesTenantMembership;

    public const string ABILITY_ACCESS = 'bulk-operations.access';

    public const string ABILITY_ROLLBACK = 'bulk-operations.rollback';

    public function access(User $user): bool
    {
        return $this->isMember($user);
    }

    public function rollback(User $user): bool
    {
        return $this->isMember($user);
    }
}
