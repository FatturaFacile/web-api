<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Queries;

use Modules\UniversitySis\Application\Handlers\CurriculumHandler;
use Modules\UniversitySis\Application\Handlers\StudyPlanHandler;
use Modules\UniversitySis\Application\Handlers\TuitionHandler;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Services\ExamEligibilityEvaluator;
use Modules\UniversitySis\Domain\Services\PrerequisiteRuleEngine;
use Modules\UniversitySis\Models\AnvurSurvey;
use Modules\UniversitySis\Models\CourseModule;

/**
 * Evaluates the four mandatory conditions of an exam booking and returns each check with its stable reason code, so the client can tell the student what
 * to fix. Nothing is written.
 */
final class ValidateExamBookingEligibilityQueryHandler
{
    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly StudyPlanHandler $plans,
        private readonly CurriculumHandler $curriculum,
        private readonly TuitionHandler $tuition,
        private readonly TranscriptService $transcript,
        private readonly PrerequisiteRuleEngine $engine,
        private readonly ExamEligibilityEvaluator $evaluator,
    ) {}

    /**
     * @return array{eligible: bool, checks: list<array{check: string, passed: bool, reason: string|null, params: array<string, scalar>}>}
     */
    public function handle(ValidateExamBookingEligibilityQuery $query): array
    {
        $session = $this->queries->session($query->examSessionId);

        return $this->forCourse($query->studentCareerId, $session->course_module_id, $session->academic_year);
    }

    /**
     * @return array{eligible: bool, checks: list<array{check: string, passed: bool, reason: string|null, params: array<string, scalar>}>}
     */
    public function forCourse(string $careerId, string $courseId, string $academicYear): array
    {
        $career = $this->queries->career($careerId);
        $course = $this->queries->course($courseId);
        $attended = $this->plans->attendedCourseIds($career->id);
        $passed = $this->transcript->passedCourseIds($career->id);
        $unmet = $this->engine->unmet($course->id, $this->curriculum->edges($course->degree_program_id), $passed, $attended);
        $codes = CourseModule::query()->whereIn('id', array_column($unmet, 'prerequisite'))->orderBy('code')->pluck('code')->all();

        return $this->evaluator->evaluate(
            isset($attended[$course->id]),
            array_map('strval', $codes),
            $this->tuition->overdueCount($career->id),
            AnvurSurvey::query()->where('student_career_id', $career->id)->where('course_module_id', $course->id)->where('academic_year', $academicYear)->exists(),
        );
    }
}
