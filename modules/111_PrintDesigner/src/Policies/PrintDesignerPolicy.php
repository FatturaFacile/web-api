<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes templates is decided by the module access rules (config/permissions.php, module `print_designer`). The policy keeps every
 * template inside the active company: the system templates (no company) are readable by every member and never writable.
 */
final class PrintDesignerPolicy
{
    use ResolvesTenantMembership;

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function view(User $user, Model $model): bool
    {
        return $this->isMember($user) && $this->isVisibleRecord($model);
    }

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    /** System templates (no company) are not writable here: the lifecycle service answers them with `system_template_read_only`. */
    public function update(User $user, Model $model): bool
    {
        return $this->isMember($user) && $this->isVisibleRecord($model);
    }

    public function delete(User $user, Model $model): bool
    {
        return $this->isMember($user) && $this->isVisibleRecord($model);
    }
}
