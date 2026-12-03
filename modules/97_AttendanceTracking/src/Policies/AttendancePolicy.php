<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;

/**
 * Who reads and writes the attendance data is decided by the module access rules (config/permissions.php, modules "attendance" and
 * "attendance_self"). The policy adds the one decision the modules cannot make: who may act on the time of another employee (the personnel
 * office: owners, administrators and HR) and keeps every record inside the active company.
 */
final class AttendancePolicy
{
    use ResolvesTenantMembership;

    /** Roles that manage the attendance of every employee. */
    private const array MANAGER_ROLES = ['owner', 'admin', 'hr'];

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
        return $this->manage($user) && $this->isOwnRecord($record);
    }

    public function delete(User $user, Model $record): bool
    {
        return $this->manage($user) && $this->isOwnRecord($record);
    }

    /**
     * The personnel office: reads and changes the time of any employee, decides corrections and closes the month.
     */
    public function manage(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::MANAGER_ROLES, ['attendance.*', 'attendance.write']);
    }
}
