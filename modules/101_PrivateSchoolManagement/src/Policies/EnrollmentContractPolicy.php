<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Policies;

use App\Models\User;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;

class EnrollmentContractPolicy
{
    public function viewAny(User $user): bool
    {
        return $this->isAdminOrBursarOrPrincipal($user);
    }

    public function view(User $user, StudentEnrollmentContract $contract): bool
    {
        return $this->isAdminOrBursarOrPrincipal($user) && $user->tenant_id === $contract->tenant_id;
    }

    public function create(User $user): bool
    {
        return $this->isAdminOrBursarOrPrincipal($user);
    }

    public function overrideArrears(User $user, StudentEnrollmentContract $contract): bool
    {
        return $user->hasAnyRole(['principal', 'school_admin']) && $user->tenant_id === $contract->tenant_id;
    }

    private function isAdminOrBursarOrPrincipal(User $user): bool
    {
        if ($user->hasRole('teacher') && ! $user->hasAnyRole(['school_admin', 'bursar', 'principal'])) {
            return false;
        }

        return $user->hasAnyRole(['school_admin', 'bursar', 'principal', 'admin', 'super-admin']);
    }
}
