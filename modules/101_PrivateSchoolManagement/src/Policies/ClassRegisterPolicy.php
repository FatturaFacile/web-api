<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Policies;

use App\Models\User;
use Modules\PrivateSchoolManagement\Models\TeacherAssignment;

class ClassRegisterPolicy
{
    public function accessClassDidactics(User $user, string $classId, ?string $subjectId = null): bool
    {
        if ($user->hasAnyRole(['principal', 'school_admin', 'admin', 'super-admin'])) {
            return true;
        }

        if (! $user->hasRole('teacher')) {
            return false;
        }

        $query = TeacherAssignment::query()
            ->where('tenant_id', $user->tenant_id)
            ->where('teacher_id', $user->id)
            ->where('class_id', $classId);

        if ($subjectId !== null) {
            $query->where('subject_id', $subjectId);
        }

        return $query->exists();
    }
}
