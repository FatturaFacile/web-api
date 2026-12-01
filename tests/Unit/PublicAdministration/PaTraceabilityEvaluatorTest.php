<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\Services\PaTraceabilityEvaluator;
use Modules\PublicAdministration\Domain\ValueObjects\PaIssue;

const PA_TEST_CIG = 'Z1A2B3C4D5';
const PA_TEST_CUP = 'J12F20000230001';

/**
 * @param  list<PaIssue>  $issues
 * @return list<string>
 */
function paIssueCodes(array $issues): array
{
    return array_map(static fn (PaIssue $issue): string => $issue->code, $issues);
}

it('accepts the CIG and the CUP stated on the header only', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate(PA_TEST_CIG, PA_TEST_CUP, null, [
        ['cig' => null, 'cup' => null],
        ['cig' => null, 'cup' => null],
    ]);

    expect($issues)->toBe([]);
});

it('accepts the CIG and the CUP stated on every line only', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate(null, null, null, [
        ['cig' => PA_TEST_CIG, 'cup' => PA_TEST_CUP],
        ['cig' => '8123456789', 'cup' => 'B11A20000100001'],
    ]);

    expect($issues)->toBe([]);
});

it('accepts a CIG on the header and the CUP on the lines', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate(PA_TEST_CIG, null, null, [
        ['cig' => null, 'cup' => PA_TEST_CUP],
        ['cig' => null, 'cup' => 'B11A20000100001'],
    ]);

    expect($issues)->toBe([]);
});

it('reports a missing CIG and CUP with the first line that lacks them', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate(null, null, null, [
        ['cig' => PA_TEST_CIG, 'cup' => PA_TEST_CUP],
        ['cig' => null, 'cup' => null],
    ]);

    expect(paIssueCodes($issues))->toBe(['cig_missing', 'cup_missing'])
        ->and($issues[0]->field)->toBe('pa_cig')
        ->and($issues[0]->line)->toBe(2)
        ->and($issues[1]->field)->toBe('pa_cup')
        ->and($issues[1]->line)->toBe(2);
});

it('reports the codes as missing, without a line, when the document has no lines', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate(null, null, null, []);

    expect(paIssueCodes($issues))->toBe(['cig_missing', 'cup_missing'])
        ->and($issues[0]->line)->toBeNull();
});

it('rejects a stated code that is not formally valid, on the header and on a line', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate('bad', '123', null, [
        ['cig' => PA_TEST_CIG, 'cup' => 'x'],
    ]);

    expect(paIssueCodes($issues))->toBe(['cig_invalid', 'cup_invalid', 'cup_invalid'])
        ->and($issues[0]->toArray())->toBe(['code' => 'cig_invalid', 'field' => 'pa_cig', 'line' => null, 'params' => ['code' => 'BAD']])
        ->and($issues[1]->field)->toBe('pa_cup')
        ->and($issues[2]->field)->toBe('items.0.pa_cup')
        ->and($issues[2]->line)->toBe(1);
});

it('does not report a missing code when the stated one is invalid', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate('bad', PA_TEST_CUP, null, [['cig' => null, 'cup' => null]]);

    expect(paIssueCodes($issues))->toBe(['cig_invalid']);
});

it('waives the missing codes when a statutory exemption reason is recorded', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate(null, null, 'in_house', [['cig' => null, 'cup' => null]]);

    expect($issues)->toBe([]);
});

it('still checks the codes that are stated under an exemption', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate('bad', null, 'petty_cash', []);

    expect(paIssueCodes($issues))->toBe(['cig_invalid']);
});

it('refuses an unknown exemption reason and keeps the codes required', function (): void {
    $issues = (new PaTraceabilityEvaluator)->evaluate(null, null, 'because', [['cig' => null, 'cup' => null]]);

    expect(paIssueCodes($issues))->toBe(['cig_exemption_invalid', 'cig_missing', 'cup_missing'])
        ->and($issues[0]->field)->toBe('pa_cig_exemption_reason');
});

it('does not require the CUP when the supplier turned it off', function (): void {
    $evaluator = new PaTraceabilityEvaluator;

    expect($evaluator->evaluate(PA_TEST_CIG, null, null, [['cig' => null, 'cup' => null]], false))->toBe([])
        ->and(paIssueCodes($evaluator->evaluate(null, null, null, [['cig' => null, 'cup' => null]], false)))->toBe(['cig_missing']);
});
