<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PrivateSchoolManagement\Models\ClassAttendanceLog;
use Modules\PrivateSchoolManagement\Models\SchoolClassLesson;
use Modules\PrivateSchoolManagement\Models\SchoolTuitionInstallment;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;
use Modules\PrivateSchoolManagement\Models\StudentGrade;
use Modules\PrivateSchoolManagement\Models\TermReportCard;
use Modules\PrivateSchoolManagement\Policies\ClassRegisterPolicy;
use Modules\PrivateSchoolManagement\Policies\EnrollmentContractPolicy;
use Modules\PrivateSchoolManagement\Policies\ReportCardPolicy;
use Modules\PrivateSchoolManagement\Policies\TuitionInstallmentPolicy;

class PrivateSchoolManagementServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        $this->loadMigrationsFrom(__DIR__.'/../../database/migrations');
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        Gate::policy(StudentEnrollmentContract::class, EnrollmentContractPolicy::class);
        Gate::policy(SchoolTuitionInstallment::class, TuitionInstallmentPolicy::class);
        Gate::policy(SchoolClassLesson::class, ClassRegisterPolicy::class);
        Gate::policy(ClassAttendanceLog::class, ClassRegisterPolicy::class);
        Gate::policy(StudentGrade::class, ClassRegisterPolicy::class);
        Gate::policy(TermReportCard::class, ReportCardPolicy::class);
    }
}
