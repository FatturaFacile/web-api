<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Policies;

use App\Models\User;
use Modules\PrivateSchoolManagement\Models\SchoolTuitionInstallment;

class TuitionInstallmentPolicy
{
    public function viewAny(User $user): bool
    {
        if ($user->hasRole('teacher') && ! $user->hasAnyRole(['school_admin', 'bursar', 'principal'])) {
            return false;
        }

        return $user->hasAnyRole(['school_admin', 'bursar', 'principal', 'admin', 'super-admin']);
    }

    public function view(User $user, SchoolTuitionInstallment $installment): bool
    {
        return $this->viewAny($user) && $user->tenant_id === $installment->tenant_id;
    }
}
