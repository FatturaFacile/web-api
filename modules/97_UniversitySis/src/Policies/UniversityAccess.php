<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\ExamSession;
use Modules\UniversitySis\Models\StudentCareer;

/**
 * Who does what in the student information system, on top of the module access rules (config/permissions.php, modules "university_sis" and
 * "university_sis_student"). Three personas share the module: the registrar office (owner, administrators, accountants and operations managers, or a user with
 * the `university_sis.registrar` permission) works every record; a teacher (permission `university_sis.teacher`) works the sessions of the own courses;
 * a student (any member) only reaches the career linked to the own user. Every record must belong to the active company.
 */
final class UniversityAccess
{
    use ResolvesTenantMembership;

    /** Roles of the registrar office. */
    private const array REGISTRAR_ROLES = ['owner', 'admin', 'accountant', 'operations_manager'];

    public function registrar(User $user): bool
    {
        return $this->hasRoleOrPermission($user, self::REGISTRAR_ROLES, ['university_sis.write', 'university_sis.registrar', 'university_sis.*']);
    }

    public function teacher(User $user): bool
    {
        return $this->registrar($user) || $this->hasRoleOrPermission($user, [], ['university_sis.teacher']);
    }

    /**
     * The career of a student: the registrar office and the teachers reach every career, a student only the own one.
     */
    public function career(User $user, StudentCareer $career): bool
    {
        if (! $this->isMember($user) || ! $this->isOwnRecord($career)) {
            return false;
        }

        return $this->teacher($user) || ($career->user_id !== null && (string) $career->user_id === (string) $user->getKey());
    }

    /**
     * An exam session: the registrar office, or a teacher who teaches the course or presides the commission.
     */
    public function session(User $user, ExamSession $session): bool
    {
        if (! $this->isMember($user) || ! $this->isOwnRecord($session)) {
            return false;
        }

        if ($this->registrar($user)) {
            return true;
        }

        if (! $this->teacher($user)) {
            return false;
        }

        $teacherId = CourseModule::query()->whereKey($session->course_module_id)->value('teacher_id');

        return ($teacherId !== null && (string) $teacherId === (string) $user->getKey())
            || ($session->commission_president_id !== null && (string) $session->commission_president_id === (string) $user->getKey());
    }
}
