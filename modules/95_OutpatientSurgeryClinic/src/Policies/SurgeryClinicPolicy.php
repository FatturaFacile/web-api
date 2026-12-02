<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;

/**
 * Who reads and writes the clinic data is decided by the module access rules (config/permissions.php, modules "surgery_clinic" and "surgery_clinic_doctor").
 * The policy keeps every record inside the active company and limits the doctor portal: a member who is not a clinic manager only reaches the staff
 * record that is linked to the own user (`user_id`).
 */
final class SurgeryClinicPolicy
{
    use ResolvesTenantMembership;

    /** Roles that work the records of every doctor. */
    private const array MANAGER_ROLES = ['owner', 'admin', 'accountant', 'operations_manager'];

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

    /**
     * Doctor portal: managers reach every doctor, a doctor only the own staff record.
     */
    public function doctorPortal(User $user, ClinicStaffMember $member): bool
    {
        if (! $this->isMember($user) || ! $this->isOwnRecord($member)) {
            return false;
        }

        return $this->hasRoleOrPermission($user, self::MANAGER_ROLES, ['surgery_clinic.*', 'surgery_clinic.write'])
            || ($member->user_id !== null && (string) $member->user_id === (string) $user->getKey());
    }
}
