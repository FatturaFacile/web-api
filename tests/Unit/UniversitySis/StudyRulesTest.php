<?php

declare(strict_types=1);

use Modules\UniversitySis\Domain\Enums\PrerequisiteRule;
use Modules\UniversitySis\Domain\Services\ExamEligibilityEvaluator;
use Modules\UniversitySis\Domain\Services\FeqSealer;
use Modules\UniversitySis\Domain\Services\PrerequisiteRuleEngine;
use Modules\UniversitySis\Domain\Services\StudyPlanValidator;

const UNI_EDGES = [
    ['course' => 'C', 'prerequisite' => 'B', 'rule' => PrerequisiteRule::BlockingPass],
    ['course' => 'B', 'prerequisite' => 'A', 'rule' => PrerequisiteRule::BlockingPass],
    ['course' => 'D', 'prerequisite' => 'A', 'rule' => PrerequisiteRule::AttendanceOnly],
];

test('a blocking prerequisite is met only when the exam is passed', function (): void {
    $engine = new PrerequisiteRuleEngine;

    expect($engine->unmet('C', UNI_EDGES, [], []))->toBe([['prerequisite' => 'B', 'rule' => PrerequisiteRule::BlockingPass]])
        ->and($engine->unmet('C', UNI_EDGES, ['B' => true], []))->toBe([])
        ->and($engine->unmet('C', UNI_EDGES, [], ['B' => true]))->toHaveCount(1)
        ->and($engine->unmet('A', UNI_EDGES, [], []))->toBe([]);
});

test('an attendance prerequisite is met by attending or passing', function (): void {
    $engine = new PrerequisiteRuleEngine;

    expect($engine->unmet('D', UNI_EDGES, [], []))->toHaveCount(1)
        ->and($engine->unmet('D', UNI_EDGES, [], ['A' => true]))->toBe([])
        ->and($engine->unmet('D', UNI_EDGES, ['A' => true], []))->toBe([]);
});

test('the locks list every course with an unmet prerequisite', function (): void {
    $locks = (new PrerequisiteRuleEngine)->locks(['A', 'B', 'C', 'D'], UNI_EDGES, ['A' => true], []);

    expect(array_keys($locks))->toBe(['C'])
        ->and($locks['C'][0]['prerequisite'])->toBe('B');
});

test('an edge that closes a cycle is detected', function (): void {
    $engine = new PrerequisiteRuleEngine;

    expect($engine->wouldCreateCycle(UNI_EDGES, 'A', 'C'))->toBeTrue()
        ->and($engine->wouldCreateCycle(UNI_EDGES, 'A', 'A'))->toBeTrue()
        ->and($engine->wouldCreateCycle(UNI_EDGES, 'E', 'C'))->toBeFalse()
        ->and($engine->wouldCreateCycle(UNI_EDGES, 'D', 'B'))->toBeFalse();
});

/**
 * @return array{0: list<array<string, mixed>>, 1: list<array<string, mixed>>, 2: list<array<string, mixed>>}
 */
function uniPlanFixture(): array
{
    $catalog = [
        ['id' => 'M1', 'code' => 'MAT01', 'credits' => 12, 'category' => 'TAF_A', 'mandatory' => true, 'year' => 1],
        ['id' => 'M2', 'code' => 'MAT02', 'credits' => 9, 'category' => 'TAF_A', 'mandatory' => true, 'year' => 2],
        ['id' => 'F1', 'code' => 'TIR01', 'credits' => 3, 'category' => 'TAF_F', 'mandatory' => true, 'year' => 1],
    ];
    $rules = [['category' => 'TAF_A', 'min' => 21, 'max' => 24], ['category' => 'TAF_F', 'min' => 3, 'max' => null]];
    $edges = [['course' => 'M2', 'prerequisite' => 'M1', 'rule' => PrerequisiteRule::BlockingPass]];

    return [$catalog, $rules, $edges];
}

test('a complete study plan is valid and reports the progress of every rule group', function (): void {
    [$catalog, $rules, $edges] = uniPlanFixture();
    $result = (new StudyPlanValidator)->validate($catalog, $rules, $edges, 24, 0.0, ['M1', 'M2', 'F1'], []);

    expect($result['valid'])->toBeTrue()
        ->and($result['total_credits'])->toBe(24)
        ->and($result['diagnostics'])->toBe([])
        ->and($result['categories'][0])->toBe(['category' => 'TAF_A', 'credits' => 21, 'min' => 21, 'max' => 24, 'status' => 'ok']);
});

test('an incomplete plan reports credits, groups, mandatory courses and prerequisites', function (): void {
    [$catalog, $rules, $edges] = uniPlanFixture();
    $result = (new StudyPlanValidator)->validate($catalog, $rules, $edges, 24, 0.0, ['M2', 'F1', 'GHOST'], []);
    $codes = array_column($result['diagnostics'], 'code');

    expect($result['valid'])->toBeFalse()
        ->and($codes)->toContain('unknown_course', 'total_credits_below_required', 'category_below_minimum', 'mandatory_course_missing', 'prerequisite_not_in_plan');
});

test('the credits already passed count for the plan', function (): void {
    [$catalog, $rules, $edges] = uniPlanFixture();
    $result = (new StudyPlanValidator)->validate($catalog, $rules, $edges, 24, 0.0, ['M2', 'F1'], ['M1' => true]);

    expect($result['valid'])->toBeTrue()->and($result['total_credits'])->toBe(24);
});

test('a plan above the allowed excess and a group above its maximum are refused', function (): void {
    [$catalog, , $edges] = uniPlanFixture();
    $result = (new StudyPlanValidator)->validate($catalog, [['category' => 'TAF_A', 'min' => 0, 'max' => 12]], $edges, 12, 0.1, ['M1', 'M2', 'F1'], []);
    $codes = array_column($result['diagnostics'], 'code');

    expect($codes)->toContain('total_credits_exceeds_limit', 'category_above_maximum');
});

test('a prerequisite planned for a later year is a warning, not an error', function (): void {
    $catalog = [
        ['id' => 'M1', 'code' => 'MAT01', 'credits' => 12, 'category' => 'TAF_A', 'mandatory' => false, 'year' => 3],
        ['id' => 'M2', 'code' => 'MAT02', 'credits' => 12, 'category' => 'TAF_A', 'mandatory' => false, 'year' => 1],
    ];
    $result = (new StudyPlanValidator)->validate($catalog, [], [['course' => 'M2', 'prerequisite' => 'M1', 'rule' => PrerequisiteRule::BlockingPass]], 24, 0.0, ['M1', 'M2'], []);

    expect($result['valid'])->toBeTrue()
        ->and($result['diagnostics'][0])->toMatchArray(['code' => 'prerequisite_scheduled_later', 'severity' => 'warning']);
});

test('the booking gate lists the four conditions with a stable reason code', function (): void {
    $evaluator = new ExamEligibilityEvaluator;
    $ok = $evaluator->evaluate(true, [], 0, true);

    expect($ok['eligible'])->toBeTrue()
        ->and(array_column($ok['checks'], 'check'))->toBe(['study_plan', 'prerequisites', 'tuition_regularity', 'anvur_survey']);

    $blocked = $evaluator->evaluate(false, ['MAT01', 'INF02'], 2, false);
    $reasons = array_column($blocked['checks'], 'reason', 'check');

    expect($blocked['eligible'])->toBeFalse()
        ->and($reasons)->toBe(['study_plan' => 'course_not_in_approved_plan', 'prerequisites' => 'prerequisites_not_passed', 'tuition_regularity' => 'overdue_installments', 'anvur_survey' => 'survey_not_completed'])
        ->and($blocked['checks'][1]['params'])->toBe(['courses' => 'MAT01, INF02'])
        ->and($blocked['checks'][2]['params'])->toBe(['count' => 2]);

    expect($evaluator->evaluate(true, [], 1, true)['eligible'])->toBeFalse();
});

test('the FEQ seal is stable, order independent and detects any change', function (): void {
    $sealer = new FeqSealer;
    $minutes = ['session_id' => 's1', 'lines' => [['career_id' => 'c1', 'grade' => '28'], ['career_id' => 'c2', 'grade' => '30L']]];
    $signer = ['name' => 'Prof. Neri', 'certificate_serial' => 'ABC123', 'standard' => 'FEQ'];
    $hash = $sealer->seal($minutes, $signer);

    expect($hash)->toMatch('/^[0-9a-f]{64}$/')
        ->and($sealer->seal(['lines' => $minutes['lines'], 'session_id' => 's1'], array_reverse($signer, true)))->toBe($hash)
        ->and($sealer->verify($hash, $minutes, $signer))->toBeTrue();

    $tampered = $minutes;
    $tampered['lines'][0]['grade'] = '30';

    expect($sealer->verify($hash, $tampered, $signer))->toBeFalse()
        ->and($sealer->verify($hash, $minutes, ['name' => 'Someone else'] + $signer))->toBeFalse();
});
