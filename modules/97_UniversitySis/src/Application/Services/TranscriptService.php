<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Collection;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\GpaCalculator;
use Modules\UniversitySis\Domain\Services\GradePolicy;
use Modules\UniversitySis\Domain\Services\GraduationBaseCalculator;
use Modules\UniversitySis\Domain\ValueObjects\GradedCredit;
use Modules\UniversitySis\Domain\ValueObjects\GraduationFormula;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\DegreeProgram;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TranscriptRecord;

/**
 * The electronic booklet of a career: appends the passed exams (the entries are never changed or deleted afterwards) and recomputes, in the same
 * transaction of the caller, the arithmetic and credit weighted averages, the earned credits and the projected graduation base score.
 */
final class TranscriptService
{
    public function __construct(
        private readonly GradePolicy $grades,
        private readonly GpaCalculator $gpa,
        private readonly GraduationBaseCalculator $graduation,
    ) {}

    /**
     * @return Collection<int, TranscriptRecord>
     */
    public function records(string $careerId): Collection
    {
        return TranscriptRecord::query()->with('course')->where('student_career_id', $careerId)->orderBy('recorded_date')->orderBy('created_at')->get();
    }

    /**
     * @return array<string, true>
     */
    public function passedCourseIds(string $careerId): array
    {
        return array_fill_keys(TranscriptRecord::query()->where('student_career_id', $careerId)->pluck('course_module_id')->all(), true);
    }

    /**
     * The graded exams (credits and numeric grade); the validated credits without a mark do not enter the averages.
     *
     * @return list<GradedCredit>
     */
    public function gradedCredits(string $careerId): array
    {
        return $this->records($careerId)
            ->filter(static fn (TranscriptRecord $r): bool => (float) $r->grade_numeric > 0)
            ->map(static fn (TranscriptRecord $r): GradedCredit => new GradedCredit($r->credits_cfu_ects, (float) $r->grade_numeric, $r->cum_laude))
            ->values()->all();
    }

    /**
     * @throws UniversitySisException course_already_recorded
     */
    public function record(StudentCareer $career, CourseModule $course, float $grade, bool $laude, TranscriptOrigin $origin, CarbonInterface $date, ?string $sessionId = null, ?string $feqHash = null, ?int $credits = null): TranscriptRecord
    {
        if (TranscriptRecord::query()->where('student_career_id', $career->id)->where('course_module_id', $course->id)->exists()) {
            throw UniversitySisException::because('course_already_recorded', ['code' => $course->code]);
        }

        $scale = $this->program($career)->degree_scale;

        return TranscriptRecord::query()->create([
            'student_career_id' => $career->id,
            'course_module_id' => $course->id,
            'exam_session_id' => $sessionId,
            'credits_cfu_ects' => $credits ?? $course->cfu_ects,
            'grade_numeric' => $grade > 0 ? $this->grades->numeric($scale, $grade) : 0,
            'grade_display' => $grade > 0 ? $this->grades->display($scale, $grade, $laude) : 'PASS',
            'cum_laude' => $laude,
            'recorded_date' => $date->toDateString(),
            'origin' => $origin,
            'feq_verification_hash' => $feqHash,
        ]);
    }

    /**
     * Recomputes and stores the averages, the earned credits and the projected graduation base of the career.
     */
    public function recompute(StudentCareer $career): StudentCareer
    {
        $exams = $this->gradedCredits($career->id);
        $program = $this->program($career);
        $formula = $this->formula($program);
        $inCourse = $career->enrollment_status === EnrollmentStatus::ActiveInCourse;
        $earned = (int) TranscriptRecord::query()->where('student_career_id', $career->id)->sum('credits_cfu_ects');
        $base = $exams === [] ? null : $this->graduation->startingBase($program->degree_scale, $exams, $formula, $inCourse)['base'];

        $career->forceFill([
            'arithmetic_gpa' => $this->gpa->arithmetic($exams),
            'weighted_gpa' => $this->gpa->weighted($exams),
            'projected_graduation_base' => $base,
            'earned_credits_cfu_ects' => $earned,
        ])->save();

        return $career->refresh();
    }

    public function formula(DegreeProgram $program): GraduationFormula
    {
        return GraduationFormula::fromArray($program->graduation_formula, (array) config('university_sis.graduation', []));
    }

    public function program(StudentCareer $career): DegreeProgram
    {
        return DegreeProgram::query()->findOrFail($career->degree_program_id);
    }
}
