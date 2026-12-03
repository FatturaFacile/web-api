<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Policies;

use App\Models\User;
use Modules\PrivateSchoolManagement\Models\TermReportCard;

class ReportCardPolicy
{
    public function view(User $user, TermReportCard $reportCard): bool
    {
        if ($user->tenant_id !== $reportCard->tenant_id) {
            return false;
        }

        if ($user->hasAnyRole(['principal', 'school_admin', 'teacher', 'admin', 'super-admin'])) {
            return true;
        }

        return $reportCard->published_at !== null;
    }

    public function ratifyAndSign(User $user, TermReportCard $reportCard): bool
    {
        return $user->hasAnyRole(['principal', 'school_admin', 'admin', 'super-admin'])
            && $user->tenant_id === $reportCard->tenant_id;
    }
}
