<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Providers;

use App\Models\User;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\UniversitySis\Console\SweepOverdueInstallmentsCommand;
use Modules\UniversitySis\Domain\Services\EctsGradeConverter;
use Modules\UniversitySis\Domain\Services\GradePolicy;
use Modules\UniversitySis\Models\ExamSession;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Policies\UniversityAccess;

/**
 * Mod 400 — university and higher education student information system: degree programs, prerequisite matrix, careers, study plans, ISEE-U / CIU tuition,
 * exam sessions with FEQ sealed minutes, electronic booklet, Erasmus+ / SEMP mobility, thesis, graduation and the bilingual Diploma Supplement (Issue #646).
 */
final class UniversitySisServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(GradePolicy::class, static fn (): GradePolicy => GradePolicy::fromConfig((array) config('university_sis.grading')));
        $this->app->singleton(EctsGradeConverter::class, static fn ($app): EctsGradeConverter => new EctsGradeConverter((array) config('university_sis.ects_conversion'), $app->make(GradePolicy::class)));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        $access = new UniversityAccess;
        Gate::define('university.registrar', static fn (User $user): bool => $access->registrar($user));
        Gate::define('university.teacher', static fn (User $user): bool => $access->teacher($user));
        Gate::define('university.career', static fn (User $user, StudentCareer $career): bool => $access->career($user, $career));
        Gate::define('university.session', static fn (User $user, ExamSession $session): bool => $access->session($user, $session));

        if ($this->app->runningInConsole()) {
            $this->commands([SweepOverdueInstallmentsCommand::class]);
        }
    }
}
