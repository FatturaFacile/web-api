<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\ValueObjects\GradedCredit;
use Modules\UniversitySis\Domain\ValueObjects\GraduationFormula;

/**
 * Graduation score. Italy: the credit weighted average on 30 scaled to 110 (weighted / 30 x 110), after dropping the credits of the worst grades allowed by the
 * program, plus the in-course bonus and the honours bonus; the commission then adds its points and the result is rounded to the whole mark (66 is the minimum,
 * 110 the maximum, honours need the full 110). Switzerland: the credit weighted average on the 1-6 scale, optionally blended with the thesis grade and
 * rounded to the step of the institution (4.0 is the minimum).
 */
final class GraduationBaseCalculator
{
    private const float IT_MINIMUM = 66.0;

    private const float IT_MAXIMUM = 110.0;

    public function __construct(private readonly GpaCalculator $gpa = new GpaCalculator, private readonly GradePolicy $grades = new GradePolicy) {}

    /**
     * @param  list<GradedCredit>  $exams
     * @return array{base: float, weighted: float|null, dropped_credits: int, in_course_bonus: float, honors_bonus: float}
     */
    public function startingBase(GradeScale $scale, array $exams, GraduationFormula $formula, bool $inCourse): array
    {
        if ($scale === GradeScale::Ch16) {
            $weighted = $this->gpa->weighted($exams);

            return ['base' => $weighted === null ? 0.0 : round($weighted, 2), 'weighted' => $weighted, 'dropped_credits' => 0, 'in_course_bonus' => 0.0, 'honors_bonus' => 0.0];
        }

        [$kept, $dropped] = $this->dropWorst($exams, $formula->worstCfuDrop);
        $weighted = $this->gpa->weighted($kept);
        $raw = $weighted === null ? 0.0 : $weighted / $this->grades->maxMark($scale) * self::IT_MAXIMUM;
        $laudes = count(array_filter($exams, static fn (GradedCredit $e): bool => $e->laude));
        $honors = min($formula->honorsBonusCap, $laudes * $formula->honorsBonusPerLaude);
        $inCourseBonus = $inCourse ? $formula->inCourseBonus : 0.0;

        return [
            'base' => min(self::IT_MAXIMUM, round($raw + $inCourseBonus + $honors, 2)),
            'weighted' => $weighted,
            'dropped_credits' => $dropped,
            'in_course_bonus' => $inCourseBonus,
            'honors_bonus' => round($honors, 2),
        ];
    }

    /**
     * The commission grade: the starting base plus the points of the commission (Italy) or the base blended with the thesis (Switzerland).
     *
     * @return array{numeric: float, display: string, laude: bool}
     *
     * @throws UniversitySisException
     */
    public function finalGrade(GradeScale $scale, float $base, float $commissionBonus, bool $commissionLaude, GraduationFormula $formula, ?float $thesisGrade = null): array
    {
        if ($scale === GradeScale::Ch16) {
            return $this->swissFinal($base, $formula, $thesisGrade);
        }

        if ($commissionBonus < 0 || $commissionBonus > $formula->maxCommissionBonus) {
            throw UniversitySisException::because('commission_bonus_out_of_range', ['max' => $formula->maxCommissionBonus]);
        }

        $total = (float) round($base + $commissionBonus);

        if ($total < self::IT_MINIMUM) {
            throw UniversitySisException::because('graduation_below_minimum', ['minimum' => (int) self::IT_MINIMUM]);
        }

        $total = min($total, self::IT_MAXIMUM);

        if ($commissionLaude && $total < self::IT_MAXIMUM) {
            throw UniversitySisException::because('laude_requires_full_marks');
        }

        return ['numeric' => $total, 'display' => (int) $total.'/110'.($commissionLaude ? ' e Lode' : ''), 'laude' => $commissionLaude];
    }

    /**
     * @return array{numeric: float, display: string, laude: bool}
     */
    private function swissFinal(float $base, GraduationFormula $formula, ?float $thesisGrade): array
    {
        $blended = $thesisGrade !== null && $formula->thesisWeightCh > 0 ? $base * (1 - $formula->thesisWeightCh) + $thesisGrade * $formula->thesisWeightCh : $base;
        $rounded = round($blended / $formula->chRoundingStep) * $formula->chRoundingStep;
        $rounded = min($this->grades->maxMark(GradeScale::Ch16), round($rounded, 2));

        if ($rounded < $this->grades->passMark(GradeScale::Ch16)) {
            throw UniversitySisException::because('graduation_below_minimum', ['minimum' => $this->grades->passMark(GradeScale::Ch16)]);
        }

        return ['numeric' => $rounded, 'display' => $this->grades->display(GradeScale::Ch16, $rounded), 'laude' => false];
    }

    /**
     * Removes the credits of the lowest grades, up to the allowed budget (an exam may be dropped partially).
     *
     * @param  list<GradedCredit>  $exams
     * @return array{0: list<GradedCredit>, 1: int}
     */
    private function dropWorst(array $exams, int $budget): array
    {
        $total = $this->gpa->credits($exams);

        if ($budget <= 0 || $total - $budget <= 0) {
            return [$exams, 0];
        }

        usort($exams, static fn (GradedCredit $a, GradedCredit $b): int => $a->grade <=> $b->grade);
        $kept = [];
        $left = $budget;

        foreach ($exams as $exam) {
            $take = min($left, $exam->credits);
            $left -= $take;

            if ($exam->credits - $take > 0) {
                $kept[] = new GradedCredit($exam->credits - $take, $exam->grade, $exam->laude);
            }
        }

        return [$kept, $budget - $left];
    }
}
