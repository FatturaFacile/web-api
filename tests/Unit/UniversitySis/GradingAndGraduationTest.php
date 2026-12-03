<?php

declare(strict_types=1);

use Modules\UniversitySis\Domain\Enums\EctsGrade;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\EctsGradeConverter;
use Modules\UniversitySis\Domain\Services\GpaCalculator;
use Modules\UniversitySis\Domain\Services\GradePolicy;
use Modules\UniversitySis\Domain\Services\GraduationBaseCalculator;
use Modules\UniversitySis\Domain\ValueObjects\GradedCredit;
use Modules\UniversitySis\Domain\ValueObjects\GraduationFormula;

function uniErrorCode(callable $call): ?string
{
    try {
        $call();
    } catch (UniversitySisException $exception) {
        return $exception->errorCode();
    }

    return null;
}

test('Italian grades go from 18 to 30 and honours only exist on 30', function (): void {
    $policy = new GradePolicy;

    expect(uniErrorCode(fn () => $policy->assertValid(GradeScale::It30110, 30, true)))->toBeNull()
        ->and(uniErrorCode(fn () => $policy->assertValid(GradeScale::It30110, 27, true)))->toBe('invalid_grade')
        ->and(uniErrorCode(fn () => $policy->assertValid(GradeScale::It30110, 31, false)))->toBe('invalid_grade')
        ->and(uniErrorCode(fn () => $policy->assertValid(GradeScale::It30110, 24.5, false)))->toBe('invalid_grade')
        ->and($policy->passes(GradeScale::It30110, 18))->toBeTrue()
        ->and($policy->passes(GradeScale::It30110, 17))->toBeFalse()
        ->and($policy->display(GradeScale::It30110, 30, true))->toBe('30L')
        ->and($policy->display(GradeScale::It30110, 27, false))->toBe('27')
        ->and($policy->numeric(GradeScale::It30110, 30))->toBe(30.0);
});

test('Swiss grades go from 1.0 to 6.0 in steps of 0.25 with 4.0 as pass mark', function (): void {
    $policy = new GradePolicy;

    foreach ([1.0, 4.0, 5.75, 6.0] as $grade) {
        expect(uniErrorCode(fn () => $policy->assertValid(GradeScale::Ch16, $grade, false)))->toBeNull();
    }

    foreach ([0.5, 5.6, 6.25] as $grade) {
        expect(uniErrorCode(fn () => $policy->assertValid(GradeScale::Ch16, $grade, false)))->toBe('invalid_grade');
    }

    expect($policy->passes(GradeScale::Ch16, 4.0))->toBeTrue()
        ->and($policy->passes(GradeScale::Ch16, 3.75))->toBeFalse()
        ->and($policy->display(GradeScale::Ch16, 5.5))->toBe('5.5')
        ->and($policy->display(GradeScale::Ch16, 4.0))->toBe('4.0')
        ->and($policy->display(GradeScale::Ch16, 5.75))->toBe('5.75')
        ->and(uniErrorCode(fn () => $policy->assertValid(GradeScale::Ch16, 6.0, true)))->toBe('invalid_grade');
});

test('the grade policy reads its configuration', function (): void {
    $policy = GradePolicy::fromConfig(['it' => ['min_pass' => 20, 'max' => 30], 'ch' => ['pass' => 4.5, 'step' => 0.5]]);

    expect($policy->passMark(GradeScale::It30110))->toBe(20.0)
        ->and($policy->passMark(GradeScale::Ch16))->toBe(4.5)
        ->and(uniErrorCode(fn () => $policy->assertValid(GradeScale::Ch16, 5.25, false)))->toBe('invalid_grade');
});

test('the averages are the plain mean and the credit weighted mean', function (): void {
    $exams = [new GradedCredit(9, 28), new GradedCredit(12, 30, true), new GradedCredit(6, 24)];
    $gpa = new GpaCalculator;

    expect($gpa->arithmetic($exams))->toBe(27.333)
        ->and($gpa->weighted($exams))->toBe(28.0)
        ->and($gpa->credits($exams))->toBe(27)
        ->and($gpa->arithmetic([]))->toBeNull()
        ->and($gpa->weighted([]))->toBeNull();
});

test('the Italian starting base scales the weighted average to 110 with the in-course and honours bonus', function (): void {
    $exams = [new GradedCredit(9, 28), new GradedCredit(12, 30, true), new GradedCredit(6, 24)];
    $calculator = new GraduationBaseCalculator;

    $plain = $calculator->startingBase(GradeScale::It30110, $exams, new GraduationFormula, false);
    $inCourse = $calculator->startingBase(GradeScale::It30110, $exams, new GraduationFormula, true);

    expect($plain['base'])->toBe(round(28 / 30 * 110 + 0.2, 2))
        ->and($inCourse['base'])->toBe(104.87)
        ->and($inCourse['in_course_bonus'])->toBe(2.0)
        ->and($inCourse['honors_bonus'])->toBe(0.2);
});

test('the worst credits can be dropped from the Italian average, partially if needed', function (): void {
    $exams = [new GradedCredit(9, 28), new GradedCredit(12, 30, true), new GradedCredit(6, 24)];
    $result = (new GraduationBaseCalculator)->startingBase(GradeScale::It30110, $exams, new GraduationFormula(worstCfuDrop: 6), true);

    expect($result['dropped_credits'])->toBe(6)
        ->and($result['base'])->toBe(109.06);

    $partial = (new GraduationBaseCalculator)->startingBase(GradeScale::It30110, $exams, new GraduationFormula(worstCfuDrop: 3), false);

    expect($partial['dropped_credits'])->toBe(3);
});

test('credits are never dropped when nothing would be left', function (): void {
    $result = (new GraduationBaseCalculator)->startingBase(GradeScale::It30110, [new GradedCredit(6, 24)], new GraduationFormula(worstCfuDrop: 6), false);

    expect($result['dropped_credits'])->toBe(0);
});

test('the Italian final grade adds the commission points, caps at 110 and needs 110 for honours', function (): void {
    $calculator = new GraduationBaseCalculator;
    $formula = new GraduationFormula;

    expect($calculator->finalGrade(GradeScale::It30110, 104.87, 3.0, false, $formula))->toBe(['numeric' => 108.0, 'display' => '108/110', 'laude' => false])
        ->and($calculator->finalGrade(GradeScale::It30110, 109.06, 2.0, false, $formula)['display'])->toBe('110/110')
        ->and($calculator->finalGrade(GradeScale::It30110, 109.06, 2.0, true, $formula)['display'])->toBe('110/110 e Lode')
        ->and(uniErrorCode(fn () => $calculator->finalGrade(GradeScale::It30110, 100.0, 0.0, true, $formula)))->toBe('laude_requires_full_marks')
        ->and(uniErrorCode(fn () => $calculator->finalGrade(GradeScale::It30110, 60.0, 0.0, false, $formula)))->toBe('graduation_below_minimum')
        ->and(uniErrorCode(fn () => $calculator->finalGrade(GradeScale::It30110, 100.0, 9.0, false, $formula)))->toBe('commission_bonus_out_of_range');
});

test('the Swiss base is the weighted average and the final grade is rounded to the step', function (): void {
    $calculator = new GraduationBaseCalculator;
    $exams = [new GradedCredit(9, 5.5), new GradedCredit(9, 6.0), new GradedCredit(6, 4.5)];
    $base = $calculator->startingBase(GradeScale::Ch16, $exams, new GraduationFormula, true);

    expect($base['base'])->toBe(5.44)
        ->and($base['in_course_bonus'])->toBe(0.0)
        ->and($calculator->finalGrade(GradeScale::Ch16, $base['base'], 0.0, false, new GraduationFormula)['display'])->toBe('5.5')
        ->and($calculator->finalGrade(GradeScale::Ch16, $base['base'], 0.0, false, new GraduationFormula(thesisWeightCh: 0.5), 6.0)['display'])->toBe('5.75')
        ->and(uniErrorCode(fn () => $calculator->finalGrade(GradeScale::Ch16, 3.5, 0.0, false, new GraduationFormula)))->toBe('graduation_below_minimum');
});

test('the graduation formula merges the defaults of the configuration with the overrides of the program', function (): void {
    $formula = GraduationFormula::fromArray(['worst_cfu_drop' => 12], ['in_course_bonus' => 3.0, 'worst_cfu_drop' => 0]);

    expect($formula->worstCfuDrop)->toBe(12)
        ->and($formula->inCourseBonus)->toBe(3.0)
        ->and(GraduationFormula::fromArray(null)->chRoundingStep)->toBe(0.25);
});

test('ECTS grades convert to the Italian and the Swiss scale and an agreement can override the table', function (): void {
    $defaults = ['it' => ['A' => 30, 'B' => 28, 'C' => 25, 'D' => 22, 'E' => 18, 'F' => 0], 'ch' => ['A' => 6.0, 'B' => 5.5, 'C' => 5.0, 'D' => 4.5, 'E' => 4.0, 'F' => 3.0], 'it_laude_for_a' => true];
    $converter = new EctsGradeConverter($defaults);

    expect($converter->convert(EctsGrade::A, GradeScale::It30110))->toBe(['grade' => 30.0, 'laude' => true, 'passed' => true])
        ->and($converter->convert(EctsGrade::B, GradeScale::Ch16))->toBe(['grade' => 5.5, 'laude' => false, 'passed' => true])
        ->and($converter->convert(EctsGrade::F, GradeScale::It30110)['passed'])->toBeFalse()
        ->and($converter->convert(EctsGrade::F, GradeScale::Ch16)['passed'])->toBeFalse()
        ->and($converter->convert(EctsGrade::A, GradeScale::It30110, ['A' => 29])['grade'])->toBe(29.0)
        ->and(uniErrorCode(fn () => $converter->convert(EctsGrade::B, GradeScale::It30110, ['A' => 29])))->toBe('ects_grade_not_convertible');
});
