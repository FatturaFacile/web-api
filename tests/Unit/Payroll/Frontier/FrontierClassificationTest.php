<?php

declare(strict_types=1);

use Modules\Payroll\Services\Frontier\EligibilityInput;
use Modules\Payroll\Services\Frontier\FrontierRegime;
use Modules\Payroll\Services\Frontier\FrontierRules;
use Modules\Payroll\Services\Frontier\FrontierWorkerClassificationService;

/**
 * @param  array<string, mixed>  $values
 */
function frontierInput(array $values = []): EligibilityInput
{
    return new EligibilityInput(...[
        'residenceCountry' => 'IT',
        'workCanton' => 'TI',
        'permitType' => 'G',
        'returnsDaily' => true,
        'nightsAway' => 0,
        'municipalityInZone' => true,
        'statusValidFrom' => null,
        'continuousSince' => '2019-03-01',
        ...$values,
    ]);
}

function classifyFrontier(array $values = [], ?FrontierRules $rules = null): array
{
    $result = (new FrontierWorkerClassificationService)->classify(frontierInput($values), $rules ?? new FrontierRules);

    return $result->toArray();
}

test('a worker employed before the cut-off of 17 July 2023 is an old frontier worker', function (): void {
    $result = classifyFrontier();

    expect($result['suggested_regime'])->toBe('old')
        ->and($result['effective_regime'])->toBe('old')
        ->and($result['regime_matches'])->toBeTrue()
        ->and($result['issues'])->toBe([]);
});

test('the cut-off day is old and the day after is new', function (string $since, string $regime, array $issues): void {
    $result = classifyFrontier(['continuousSince' => $since]);

    expect($result['suggested_regime'])->toBe($regime)
        ->and($result['issues'])->toBe($issues);
})->with([
    'on the cut-off' => ['2023-07-17', 'old', []],
    'the day after' => ['2023-07-18', 'new', ['hired_after_transition']],
    'hired in 2024' => ['2024-02-01', 'new', ['hired_after_transition']],
]);

test('the date of the status stands in for the continuity date', function (): void {
    expect(classifyFrontier(['continuousSince' => null, 'statusValidFrom' => '2021-02-01'])['suggested_regime'])->toBe('old')
        ->and(classifyFrontier(['continuousSince' => null, 'statusValidFrom' => '2024-03-01'])['suggested_regime'])->toBe('new');
});

test('without any date the worker is new and the missing date is reported', function (): void {
    $result = classifyFrontier(['continuousSince' => null, 'statusValidFrom' => null]);

    expect($result['suggested_regime'])->toBe('new')
        ->and($result['issues'])->toContain('status_date_missing');
});

test('an interrupted employment loses the transitional regime', function (): void {
    $result = classifyFrontier(['employmentInterrupted' => true]);

    expect($result['suggested_regime'])->toBe('new')
        ->and($result['issues'])->toContain('continuity_interrupted');
});

test('outside the requirements the worker is not covered and the reason is a code', function (array $values, string $code): void {
    $result = classifyFrontier($values);

    expect($result['suggested_regime'])->toBe('not_covered')
        ->and($result['issues'])->toContain($code);
})->with([
    'resident in Switzerland' => [['residenceCountry' => 'CH'], 'residence_not_italy'],
    'canton without border' => [['workCanton' => 'ZH'], 'canton_not_border'],
    'permit B' => [['permitType' => 'B'], 'permit_not_g'],
    'commune outside the 20 km zone' => [['municipalityInZone' => false], 'municipality_outside_zone'],
    'no daily return' => [['returnsDaily' => false], 'not_daily_return'],
    'one night above the limit' => [['nightsAway' => 46], 'nights_away_exceeded'],
]);

test('the border cantons are Ticino, Grisons and Valais and 45 nights away are still allowed', function (string $canton): void {
    expect(classifyFrontier(['workCanton' => $canton, 'nightsAway' => 45])['suggested_regime'])->toBe('old');
})->with(['TI', 'GR', 'VS', 'ti']);

test('an unverified municipality does not exclude the worker but is reported', function (): void {
    $result = classifyFrontier(['municipalityInZone' => null]);

    expect($result['suggested_regime'])->toBe('old')
        ->and($result['issues'])->toBe(['municipality_unverified']);
});

test('a stored regime that differs from the data is reported and stays in force', function (): void {
    $result = classifyFrontier(['continuousSince' => '2024-02-01', 'storedRegime' => FrontierRegime::Old]);

    expect($result['effective_regime'])->toBe('old')
        ->and($result['suggested_regime'])->toBe('new')
        ->and($result['regime_matches'])->toBeFalse()
        ->and($result['issues'])->toContain('regime_mismatch');
});

test('the tariff letter is checked against the regime in force', function (string $tariff, FrontierRegime $stored, bool $mismatch): void {
    $issues = classifyFrontier(['continuousSince' => '2024-02-01', 'storedRegime' => $stored, 'tariffLetter' => $tariff])['issues'];

    expect(in_array('tariff_mismatch', $issues, true))->toBe($mismatch);
})->with([
    'new regime with R' => ['R', FrontierRegime::New, false],
    'new regime with U' => ['u', FrontierRegime::New, false],
    'new regime with A' => ['A', FrontierRegime::New, true],
    'old regime with H' => ['H', FrontierRegime::Old, false],
    'old regime with S' => ['S', FrontierRegime::Old, true],
]);

test('the rules of the year can move the border cantons and the cut-off', function (): void {
    $rules = new FrontierRules(borderCantons: ['TI'], transitionalTo: '2023-12-31', maximumNightsAway: 10);

    expect(classifyFrontier(['workCanton' => 'GR'], $rules)['suggested_regime'])->toBe('not_covered')
        ->and(classifyFrontier(['continuousSince' => '2023-12-31'], $rules)['suggested_regime'])->toBe('old')
        ->and(classifyFrontier(['nightsAway' => 11], $rules)['suggested_regime'])->toBe('not_covered');
});
