<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\StudyPlanStatus;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\PrerequisiteRuleEngine;
use Modules\UniversitySis\Domain\Services\StudyPlanValidator;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\StudyPlan;

/**
 * Individual study plans: the validation against the credit rule groups, the mandatory courses and the prerequisites, the prerequisite lock indicators of the
 * plan builder, and the draft - submitted - approved/rejected workflow. An approved plan is the base of the exam booking eligibility.
 */
final class StudyPlanHandler
{
    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly StudyPlanValidator $validator,
        private readonly PrerequisiteRuleEngine $engine,
        private readonly CurriculumHandler $curriculum,
        private readonly TranscriptService $transcript,
    ) {}

    /**
     * Validates a selection without storing it and returns the progress per rule group plus the prerequisite locks of every course.
     *
     * @param  list<string>  $courseIds
     * @return array<string, mixed>
     */
    public function preview(string $careerId, array $courseIds): array
    {
        $career = $this->queries->career($careerId);
        $result = $this->evaluate($career, $courseIds);
        $catalog = $this->catalog($career->degree_program_id);
        $edges = $this->curriculum->edges($career->degree_program_id);
        $passed = $this->transcript->passedCourseIds($career->id);
        $attended = $this->attendedCourseIds($career->id) + array_fill_keys($courseIds, true);
        $locks = $this->engine->locks(array_column($catalog, 'id'), $edges, $passed, $attended);

        return $result + [
            'locks' => array_map(fn (array $unmet): array => array_map(static fn (array $u): array => ['prerequisite_course_id' => $u['prerequisite'], 'rule_type' => $u['rule']->value], $unmet), $locks),
            'passed_course_ids' => array_keys($passed),
        ];
    }

    /**
     * Creates the draft of an academic year or changes the draft/rejected plan given by `$planId`.
     *
     * @param  array<string, mixed>  $data  academic_year, curriculum, course_ids
     */
    public function save(string $careerId, array $data, ?string $planId, ?string $userId): StudyPlan
    {
        $career = $this->queries->career($careerId);

        if (! in_array($career->enrollment_status, [EnrollmentStatus::ActiveInCourse, EnrollmentStatus::OutOfCourse, EnrollmentStatus::Repeating, EnrollmentStatus::AdmissionRanked], true)) {
            throw UniversitySisException::because('career_not_active');
        }

        $courseIds = array_values(array_unique(array_map('strval', (array) $data['course_ids'])));
        $result = $this->evaluate($career, $courseIds);
        $values = [
            'curriculum' => $data['curriculum'] ?? null,
            'selected_course_ids' => $courseIds,
            'total_credits' => $result['total_credits'],
            'validation_diagnostics' => $result['diagnostics'],
        ];

        if ($planId !== null) {
            $plan = $this->queries->plan($planId);

            if ($plan->student_career_id !== $career->id || ! in_array($plan->status, [StudyPlanStatus::Draft, StudyPlanStatus::Rejected], true)) {
                throw UniversitySisException::because('plan_locked');
            }

            $plan->update($values + ['status' => StudyPlanStatus::Draft, 'rejection_reason' => null, 'updated_by' => $userId]);

            return $plan->refresh();
        }

        $year = (string) $data['academic_year'];

        if (StudyPlan::query()->where('student_career_id', $career->id)->where('academic_year', $year)->whereIn('status', [StudyPlanStatus::Draft->value, StudyPlanStatus::Submitted->value, StudyPlanStatus::Approved->value])->exists()) {
            throw UniversitySisException::because('plan_exists_for_year', ['year' => $year]);
        }

        return StudyPlan::query()->create($values + ['student_career_id' => $career->id, 'academic_year' => $year, 'status' => StudyPlanStatus::Draft, 'created_by' => $userId]);
    }

    public function submit(string $planId): StudyPlan
    {
        $plan = $this->queries->plan($planId);

        if ($plan->status !== StudyPlanStatus::Draft) {
            throw UniversitySisException::because('plan_locked');
        }

        $career = $this->queries->career($plan->student_career_id);
        $result = $this->evaluate($career, $plan->selected_course_ids);
        $plan->forceFill(['total_credits' => $result['total_credits'], 'validation_diagnostics' => $result['diagnostics']]);

        if (! $result['valid']) {
            $plan->save();

            throw UniversitySisException::because('plan_invalid', ['diagnostics' => $result['diagnostics']]);
        }

        $plan->forceFill(['status' => StudyPlanStatus::Submitted, 'submitted_at' => now()])->save();

        return $plan->refresh();
    }

    public function approve(string $planId, ?string $userId): StudyPlan
    {
        $plan = $this->queries->plan($planId);

        if ($plan->status !== StudyPlanStatus::Submitted) {
            throw UniversitySisException::because('plan_not_submitted');
        }

        $plan->forceFill(['status' => StudyPlanStatus::Approved, 'decided_at' => now(), 'decided_by' => $userId, 'rejection_reason' => null])->save();

        return $plan->refresh();
    }

    public function reject(string $planId, ?string $userId, string $reason): StudyPlan
    {
        $plan = $this->queries->plan($planId);

        if ($plan->status !== StudyPlanStatus::Submitted) {
            throw UniversitySisException::because('plan_not_submitted');
        }

        $plan->forceFill(['status' => StudyPlanStatus::Rejected, 'decided_at' => now(), 'decided_by' => $userId, 'rejection_reason' => $reason])->save();

        return $plan->refresh();
    }

    /**
     * The courses in the approved study plans of the career: the ones the student is allowed to attend and to be examined on.
     *
     * @return array<string, true>
     */
    public function attendedCourseIds(string $careerId): array
    {
        $ids = [];

        foreach (StudyPlan::query()->where('student_career_id', $careerId)->where('status', StudyPlanStatus::Approved->value)->get() as $plan) {
            foreach ($plan->selected_course_ids as $id) {
                $ids[(string) $id] = true;
            }
        }

        return $ids;
    }

    /**
     * @param  list<string>  $courseIds
     * @return array{valid: bool, total_credits: int, categories: list<array<string, mixed>>, diagnostics: list<array<string, mixed>>}
     */
    private function evaluate(StudentCareer $career, array $courseIds): array
    {
        $program = $this->queries->program($career->degree_program_id);
        $rules = array_map(static fn (array $r): array => ['category' => (string) $r['category'], 'min' => (int) ($r['min'] ?? 0), 'max' => isset($r['max']) ? (int) $r['max'] : null], (array) $program->credit_rules);

        return $this->validator->validate(
            $this->catalog($program->id),
            array_values($rules),
            $this->curriculum->edges($program->id),
            $program->required_credits_cfu_ects,
            (float) config('university_sis.plan_max_over_required', 0.15),
            $courseIds,
            $this->transcript->passedCourseIds($career->id),
        );
    }

    /**
     * @return list<array{id: string, code: string, credits: int, category: string, mandatory: bool, year: int}>
     */
    private function catalog(string $programId): array
    {
        return CourseModule::query()->where('degree_program_id', $programId)->where('is_active', true)->get()
            ->map(static fn (CourseModule $c): array => ['id' => $c->id, 'code' => $c->code, 'credits' => $c->cfu_ects, 'category' => $c->taf_or_category->value, 'mandatory' => $c->is_mandatory, 'year' => $c->academic_year])
            ->values()->all();
    }
}
