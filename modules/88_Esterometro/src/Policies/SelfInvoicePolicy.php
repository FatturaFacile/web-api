<?php

declare(strict_types=1);

namespace Modules\Esterometro\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Modules\Esterometro\Models\SelfInvoice;

/**
 * Access to the self-invoices follows the membership of the user in the active tenant: the role (or a permission granted
 * on the membership) decides, the way the other modules do. The permission slugs match `config/permissions.php`.
 */
final class SelfInvoicePolicy
{
    use ResolvesTenantMembership;

    private const array ReadRoles = ['owner', 'admin', 'accountant', 'accountant_readonly', 'external_fiduciary'];

    private const array WriteRoles = ['owner', 'admin', 'accountant'];

    private const array ManageRoles = ['owner', 'admin'];

    private const array ReadPermissions = ['esterometro.read', 'esterometro.view', 'esterometro.write', 'esterometro.manage', 'esterometro.send', 'esterometro.*'];

    private const array WritePermissions = ['esterometro.write', 'esterometro.manage', 'esterometro.send', 'esterometro.*'];

    private const array SendPermissions = ['esterometro.send', 'esterometro.manage', 'esterometro.*'];

    private const array ManagePermissions = ['esterometro.manage', 'esterometro.*'];

    public function viewAny(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::ReadRoles, self::ReadPermissions);
    }

    public function view(User $user, SelfInvoice $selfInvoice): bool
    {
        return $this->isOwnRecord($selfInvoice) && $this->viewAny($user);
    }

    public function create(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::WriteRoles, self::WritePermissions);
    }

    public function update(User $user, SelfInvoice $selfInvoice): bool
    {
        return $this->isOwnRecord($selfInvoice) && $this->create($user);
    }

    public function send(User $user, SelfInvoice $selfInvoice): bool
    {
        return $this->isOwnRecord($selfInvoice) && $this->hasRoleOrPermission($user, self::WriteRoles, self::SendPermissions);
    }

    public function delete(User $user, SelfInvoice $selfInvoice): bool
    {
        return $this->isOwnRecord($selfInvoice) && $this->hasRoleOrPermission($user, self::ManageRoles, self::ManagePermissions);
    }
}
