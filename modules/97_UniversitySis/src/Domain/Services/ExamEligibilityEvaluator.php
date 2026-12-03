<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

/**
 * The four conditions every student must meet before booking an exam: the course is in an approved study plan, every blocking prerequisite is passed and
 * recorded in the booklet, no tuition installment is overdue (no administrative hold) and the anonymous ANVUR teaching evaluation of the course is completed.
 * Each check carries a stable reason code the client translates (UNI.ELIGIBILITY.<check>.<reason>).
 */
final class ExamEligibilityEvaluator
{
    public const string STUDY_PLAN = 'study_plan';

    public const string PREREQUISITES = 'prerequisites';

    public const string TUITION = 'tuition_regularity';

    public const string ANVUR = 'anvur_survey';

    /**
     * @param  list<string>  $unmetPrerequisiteCodes  Codes of the prerequisite courses that are not passed yet.
     * @param  int  $overdueInstallments  Number of overdue fee installments of the student.
     * @return array{eligible: bool, checks: list<array{check: string, passed: bool, reason: string|null, params: array<string, scalar>}>}
     */
    public function evaluate(bool $inApprovedPlan, array $unmetPrerequisiteCodes, int $overdueInstallments, bool $anvurCompleted): array
    {
        $checks = [
            ['check' => self::STUDY_PLAN, 'passed' => $inApprovedPlan, 'reason' => $inApprovedPlan ? null : 'course_not_in_approved_plan', 'params' => []],
            ['check' => self::PREREQUISITES, 'passed' => $unmetPrerequisiteCodes === [], 'reason' => $unmetPrerequisiteCodes === [] ? null : 'prerequisites_not_passed', 'params' => ['courses' => implode(', ', $unmetPrerequisiteCodes)]],
            ['check' => self::TUITION, 'passed' => $overdueInstallments === 0, 'reason' => $overdueInstallments === 0 ? null : 'overdue_installments', 'params' => ['count' => $overdueInstallments]],
            ['check' => self::ANVUR, 'passed' => $anvurCompleted, 'reason' => $anvurCompleted ? null : 'survey_not_completed', 'params' => []],
        ];

        return ['eligible' => ! in_array(false, array_column($checks, 'passed'), true), 'checks' => $checks];
    }
}
