<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Services;

use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\GpaCalculator;
use Modules\UniversitySis\Domain\Services\GradePolicy;
use Modules\UniversitySis\Domain\Services\GraduationBaseCalculator;
use Modules\UniversitySis\Domain\ValueObjects\GradedCredit;
use Modules\UniversitySis\Domain\ValueObjects\GraduationFormula;

/**
 * Stateless what-if simulator: adds hypothetical upcoming exams to the booklet of a career and returns the averages and the projected graduation score
 * before and after. Nothing is stored. A hypothetical exam below the pass mark does not count (it would not enter the booklet) and is reported.
 */
final class SimulatorService
{
    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly TranscriptService $transcript,
        private readonly GpaCalculator $gpa,
        private readonly GradePolicy $grades,
        private readonly GraduationBaseCalculator $graduation,
    ) {}

    /**
     * @param  list<array{cfu_ects: int|string, expected_grade: float|int|string, cum_laude?: bool}>  $hypothetical
     * @return array<string, mixed>
     */
    public function simulate(string $careerId, array $hypothetical): array
    {
        $career = $this->queries->career($careerId);
        $program = $this->queries->program($career->degree_program_id);
        $scale = $program->degree_scale;
        $formula = $this->transcript->formula($program);
        $inCourse = $career->enrollment_status === EnrollmentStatus::ActiveInCourse;
        $current = $this->transcript->gradedCredits($career->id);
        $added = [];
        $ignored = [];

        foreach ($hypothetical as $index => $exam) {
            $grade = (float) $exam['expected_grade'];
            $laude = (bool) ($exam['cum_laude'] ?? false);
            $this->grades->assertValid($scale, $grade, $laude);

            if (! $this->grades->passes($scale, $grade)) {
                $ignored[] = $index;

                continue;
            }

            $added[] = new GradedCredit((int) $exam['cfu_ects'], $this->grades->numeric($scale, $grade), $laude);
        }

        $projectedExams = [...$current, ...$added];
        $earned = $career->earned_credits_cfu_ects;
        $projectedCredits = $earned + $this->gpa->credits($added);

        return [
            'scale' => $scale->value,
            'current' => $this->snapshot($scale, $current, $earned, $formula, $inCourse),
            'projected' => $this->snapshot($scale, $projectedExams, $projectedCredits, $formula, $inCourse),
            'required_credits' => $program->required_credits_cfu_ects,
            'credits_missing' => max(0, $program->required_credits_cfu_ects - $projectedCredits),
            'ignored_indexes' => $ignored,
        ];
    }

    /**
     * @param  list<GradedCredit>  $exams
     * @return array<string, mixed>
     */
    private function snapshot(GradeScale $scale, array $exams, int $credits, GraduationFormula $formula, bool $inCourse): array
    {
        if ($exams === []) {
            return ['arithmetic_gpa' => null, 'weighted_gpa' => null, 'credits' => $credits, 'graduation_base' => null, 'final_estimate' => null];
        }

        $base = $this->graduation->startingBase($scale, $exams, $formula, $inCourse)['base'];

        try {
            $estimate = $this->graduation->finalGrade($scale, $base, 0.0, false, $formula);
        } catch (UniversitySisException) {
            $estimate = null;
        }

        return [
            'arithmetic_gpa' => $this->gpa->arithmetic($exams),
            'weighted_gpa' => $this->gpa->weighted($exams),
            'credits' => $credits,
            'graduation_base' => $base,
            'final_estimate' => $estimate === null ? null : ['numeric' => $estimate['numeric'], 'display' => $estimate['display']],
        ];
    }
}
