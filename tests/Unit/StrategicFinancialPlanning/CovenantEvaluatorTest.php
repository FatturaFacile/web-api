<?php

declare(strict_types=1);

use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\CovenantEvaluator;

require_once __DIR__.'/PlanningFixtures.php';

/**
 * Synthetic months with only the figures the evaluator reads.
 *
 * @param  array<string, float>  $each  operating, service, pfn, liquidity, equity, assets, liabilities, ebitda, buffer
 * @param  array<int, array<string, float>>  $perMonth  overrides of single months (0-based index)
 * @return list<array<string, mixed>>
 */
function sfpSynthetic(int $count, array $each = [], array $perMonth = []): array
{
    $months = [];

    for ($i = 0; $i < $count; $i++) {
        $v = array_merge(['operating' => 100.0, 'service' => 50.0, 'pfn' => 0.0, 'liquidity' => 100000.0, 'equity' => 500000.0, 'assets' => 1000000.0, 'liabilities' => 500000.0, 'ebitda' => 100000.0, 'buffer' => 0.0], $each, $perMonth[$i] ?? []);
        $months[] = [
            'index' => $i + 1,
            'period' => sprintf('2027-%02d', ($i % 12) + 1),
            'income' => ['ebitda' => $v['ebitda']],
            'balance' => ['total_equity' => $v['equity'], 'total_assets' => $v['assets'], 'total_liabilities' => $v['liabilities']],
            'cashflow' => ['operating' => $v['operating']],
            'debt' => ['debt_service' => $v['service'], 'net_financial_position' => $v['pfn'], 'liquidity' => $v['liquidity'], 'min_cash_buffer' => $v['buffer']],
        ];
    }

    return $months;
}

/**
 * @param  array<string, mixed>  $evaluation
 * @return array<string, mixed>
 */
function sfpAssessment(array $evaluation, string $code): array
{
    foreach ($evaluation['assessments'] as $assessment) {
        if ($assessment['code'] === $code) {
            return $assessment;
        }
    }

    throw new RuntimeException("No assessment {$code}");
}

/**
 * @param  array<string, float>  $opening
 * @return array<string, float>
 */
function sfpLegalOpening(array $opening = []): array
{
    return array_merge(['share_capital' => 100000.0, 'legal_reserves' => 20000.0, 'legal_minimum_capital' => 0.0, 'overdue_fiscal_social_debt' => 0.0], $opening);
}

test('the forward DSCR divides the operating cash flow by the debt service of the next n months and is empty where the window does not fit or there is no debt service', function (): void {
    $months = sfpSynthetic(12);

    expect(CovenantEvaluator::dscrSeries($months, 6))->toBe([2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, null, null, null, null, null])
        ->and(CovenantEvaluator::dscrSeries($months, 12))->toBe([2.0, null, null, null, null, null, null, null, null, null, null, null])
        ->and(CovenantEvaluator::dscrSeries(sfpSynthetic(8, ['service' => 0.0]), 6))->toBe(array_fill(0, 8, null));
});

test('a DSCR below the threshold is red from its first month, inside the margin it is amber and above it is green', function (): void {
    $red = (new CovenantEvaluator)->evaluate(sfpSynthetic(8, ['operating' => 90.0, 'service' => 100.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $amber = (new CovenantEvaluator)->evaluate(sfpSynthetic(8, ['operating' => 110.0, 'service' => 100.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $green = (new CovenantEvaluator)->evaluate(sfpSynthetic(8, ['operating' => 150.0, 'service' => 100.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());

    expect(sfpAssessment($red, 'dscr_6m'))->toMatchArray(['status' => 'red', 'first_breach_month' => 1, 'worst_value' => 0.9, 'first_breach_period' => '2027-01'])
        ->and(sfpAssessment($amber, 'dscr_6m'))->toMatchArray(['status' => 'amber', 'first_breach_month' => null, 'first_warning_month' => 1])
        ->and(sfpAssessment($green, 'dscr_6m'))->toMatchArray(['status' => 'green', 'first_warning_month' => null])
        ->and($red['overall'])->toBe('red')
        ->and($amber['overall'])->toBe('amber')
        ->and($green['overall'])->toBe('green');
});

test('the first breach month is the first month the traffic light turns red', function (): void {
    $months = sfpSynthetic(14, ['operating' => 150.0, 'service' => 100.0], [4 => ['operating' => 10.0], 5 => ['operating' => 10.0], 6 => ['operating' => 10.0]]);
    $evaluation = (new CovenantEvaluator)->evaluate($months, Jurisdiction::IT_OIC, [], sfpLegalOpening());

    // The window of month 1 holds two weak months (4 * 150 + 2 * 10 = 620 / 600 = 1.03, amber); the window of month 2 (months 2..7) holds
    // all three weak months: 3 * 150 + 3 * 10 = 480 / 600 = 0.8 -> the first red month is 2.
    expect(sfpAssessment($evaluation, 'dscr_6m')['first_breach_month'])->toBe(2)->and(sfpAssessment($evaluation, 'dscr_6m')['breach_months'])->toBeGreaterThan(1);
});

test('the leverage ratios are unbounded with net debt and no positive EBITDA or equity, and zero with net cash', function (): void {
    $stressed = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['ebitda' => 0.0, 'pfn' => 100000.0, 'equity' => -1000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());
    $cash = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['ebitda' => 0.0, 'pfn' => -100000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());

    expect(sfpAssessment($stressed, 'pfn_ebitda'))->toMatchArray(['status' => 'red', 'unbounded' => true, 'worst_value' => null, 'first_breach_month' => 1])
        ->and(sfpAssessment($stressed, 'pfn_equity'))->toMatchArray(['status' => 'red', 'unbounded' => true])
        ->and($stressed['series']['pfn_ebitda'])->toBe(array_fill(0, 6, null))
        ->and(sfpAssessment($cash, 'pfn_ebitda')['status'])->toBe('green')
        ->and($cash['series']['pfn_ebitda'])->toBe(array_fill(0, 6, 0.0));
});

test('PFN over EBITDA uses the annualised EBITDA of the last twelve months', function (): void {
    $evaluation = (new CovenantEvaluator)->evaluate(sfpSynthetic(14, ['ebitda' => 100000.0, 'pfn' => 600000.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());

    expect($evaluation['series']['pfn_ebitda'][0])->toBe(0.5)->and($evaluation['series']['pfn_ebitda'][13])->toBe(0.5);
});

test('the covenant thresholds can be overridden or switched off and unknown codes are ignored', function (): void {
    $months = sfpSynthetic(8, ['operating' => 150.0, 'service' => 100.0]);
    $evaluation = (new CovenantEvaluator)->evaluate($months, Jurisdiction::IT_OIC, [
        'dscr_6m' => ['comparator' => 'min', 'threshold' => 2.0, 'margin' => 0.0],
        'dscr_12m' => ['comparator' => 'min', 'threshold' => 1.0, 'margin' => 0.0, 'active' => false],
        'made_up' => ['comparator' => 'min', 'threshold' => 1.0, 'margin' => 0.0],
    ], sfpLegalOpening());
    $codes = array_column($evaluation['assessments'], 'code');

    expect(sfpAssessment($evaluation, 'dscr_6m'))->toMatchArray(['status' => 'red', 'threshold' => 2.0])
        ->and($codes)->not->toContain('dscr_12m')->and($codes)->not->toContain('made_up')
        ->and(CovenantEvaluator::defaultThresholds(5000.0)['min_liquidity'])->toBe(['comparator' => 'min', 'threshold' => 0.0, 'margin' => 5000.0])
        ->and(CovenantEvaluator::defaultThresholds()['dscr_6m'])->toBe(['comparator' => 'min', 'threshold' => 1.0, 'margin' => 0.2]);
});

test('Italy: the forward DSCR below one is the Art. 2086 c.c. and CCII warning and the group code is it_art_2086', function (): void {
    $evaluation = (new CovenantEvaluator)->evaluate(sfpSynthetic(14, ['operating' => 80.0, 'service' => 100.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());

    expect($evaluation['governance']['code'])->toBe('it_art_2086')->and($evaluation['governance']['status'])->toBe('red')
        ->and($evaluation['governance']['checks'])->toBe(['it_dscr_6m', 'it_dscr_12m', 'it_art_2446', 'it_art_2447', 'it_fiscal_debt'])
        ->and(sfpAssessment($evaluation, 'it_dscr_6m'))->toMatchArray(['status' => 'red', 'group' => 'governance', 'threshold' => 1.0])
        ->and(sfpAssessment($evaluation, 'it_dscr_12m')['status'])->toBe('red');
});

test('Italy: equity under two thirds of the share capital is an amber Art. 2446 warning and under the legal minimum a red Art. 2447 breach', function (): void {
    $healthy = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 100000.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $lost = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 60000.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $below = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 5000.0], [3 => ['equity' => 4000.0]]), Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $negative = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => -1000.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());

    expect(sfpAssessment($healthy, 'it_art_2446')['status'])->toBe('green')
        ->and(sfpAssessment($healthy, 'it_art_2447')['status'])->toBe('green')
        ->and(sfpAssessment($lost, 'it_art_2446'))->toMatchArray(['status' => 'amber', 'first_breach_month' => null, 'first_warning_month' => 1])
        ->and(sfpAssessment($lost, 'it_art_2447')['status'])->toBe('green')
        ->and(sfpAssessment($below, 'it_art_2446')['status'])->toBe('amber')
        ->and(sfpAssessment($below, 'it_art_2447'))->toMatchArray(['status' => 'red', 'first_breach_month' => 1])
        ->and(sfpAssessment($negative, 'it_art_2447')['status'])->toBe('red');
});

test('Italy: the minimum capital comes from the plan when set and from the S.r.l. default otherwise', function (): void {
    $default = (new CovenantEvaluator)->evaluate(sfpSynthetic(3, ['equity' => 40000.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $spa = (new CovenantEvaluator)->evaluate(sfpSynthetic(3, ['equity' => 40000.0]), Jurisdiction::IT_OIC, [], sfpLegalOpening(['legal_minimum_capital' => 50000.0]));

    expect(sfpAssessment($default, 'it_art_2447')['status'])->toBe('green')->and(sfpAssessment($spa, 'it_art_2447')['status'])->toBe('red');
});

test('Italy: overdue tax and social security debt is amber above zero and red above five percent of the liabilities', function (): void {
    $months = sfpSynthetic(3, ['liabilities' => 100000.0]);
    $none = (new CovenantEvaluator)->evaluate($months, Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $small = (new CovenantEvaluator)->evaluate($months, Jurisdiction::IT_OIC, [], sfpLegalOpening(['overdue_fiscal_social_debt' => 3000.0]));
    $large = (new CovenantEvaluator)->evaluate($months, Jurisdiction::IT_OIC, [], sfpLegalOpening(['overdue_fiscal_social_debt' => 20000.0]));

    expect(sfpAssessment($none, 'it_fiscal_debt')['status'])->toBe('green')
        ->and(sfpAssessment($small, 'it_fiscal_debt')['status'])->toBe('amber')
        ->and(sfpAssessment($large, 'it_fiscal_debt'))->toMatchArray(['status' => 'red', 'worst_value' => 0.2]);
});

test('Switzerland: equity under half of share capital plus legal reserves is the red Art. 725a CO capital loss, with an amber margin', function (): void {
    $healthy = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 200000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());
    $warning = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 70000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());
    $loss = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 50000.0], [2 => ['equity' => 20000.0]]), Jurisdiction::CH_FER, [], sfpLegalOpening());

    expect($healthy['governance']['code'])->toBe('ch_art_716a_725')
        ->and($healthy['governance']['checks'])->toBe(['ch_art_725_liquidity', 'ch_art_725a', 'ch_art_725b'])
        ->and(sfpAssessment($healthy, 'ch_art_725a')['status'])->toBe('green')
        ->and(sfpAssessment($warning, 'ch_art_725a')['status'])->toBe('amber')
        ->and(sfpAssessment($loss, 'ch_art_725a'))->toMatchArray(['status' => 'red', 'first_breach_month' => 1])
        ->and($loss['governance']['status'])->toBe('red');
});

test('Switzerland: negative equity is the red Art. 725b CO over-indebtedness, equity under a tenth of the assets an amber warning', function (): void {
    $over = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => -1000.0, 'assets' => 500000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());
    $thin = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 20000.0, 'assets' => 500000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());
    $solid = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['equity' => 100000.0, 'assets' => 500000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());

    expect(sfpAssessment($over, 'ch_art_725b')['status'])->toBe('red')
        ->and(sfpAssessment($thin, 'ch_art_725b')['status'])->toBe('amber')
        ->and(sfpAssessment($solid, 'ch_art_725b')['status'])->toBe('green');
});

test('Switzerland: the Art. 725 CO liquidity runway looks at the next twelve months only, red below zero and amber under the cash buffer', function (): void {
    $late = (new CovenantEvaluator)->evaluate(sfpSynthetic(18, ['liquidity' => 50000.0], [12 => ['liquidity' => -5.0]]), Jurisdiction::CH_FER, [], sfpLegalOpening());
    $inside = (new CovenantEvaluator)->evaluate(sfpSynthetic(18, ['liquidity' => 50000.0], [11 => ['liquidity' => -5.0]]), Jurisdiction::CH_FER, [], sfpLegalOpening());
    $buffer = (new CovenantEvaluator)->evaluate(sfpSynthetic(18, ['liquidity' => 50000.0, 'buffer' => 1000.0], [4 => ['liquidity' => 500.0]]), Jurisdiction::CH_FER, [], sfpLegalOpening());

    expect(sfpAssessment($late, 'ch_art_725_liquidity')['status'])->toBe('green')
        ->and(sfpAssessment($inside, 'ch_art_725_liquidity'))->toMatchArray(['status' => 'red', 'first_breach_month' => 12, 'first_breach_period' => '2027-12'])
        ->and(sfpAssessment($buffer, 'ch_art_725_liquidity'))->toMatchArray(['status' => 'amber', 'first_warning_month' => 5]);
});

test('each regime carries only its own statutory checks', function (): void {
    $italy = (new CovenantEvaluator)->evaluate(sfpSynthetic(14), Jurisdiction::IT_OIC, [], sfpLegalOpening());
    $switzerland = (new CovenantEvaluator)->evaluate(sfpSynthetic(14), Jurisdiction::CH_FER, [], sfpLegalOpening());

    $codes = static fn (array $evaluation): array => array_column(array_filter($evaluation['assessments'], static fn (array $a): bool => $a['group'] === 'governance'), 'code');

    expect($codes($italy))->each->toStartWith('it_')->and($codes($switzerland))->each->toStartWith('ch_')
        ->and(array_column(array_filter($italy['assessments'], static fn (array $a): bool => $a['group'] === 'covenant'), 'code'))->toBe(['dscr_6m', 'dscr_12m', 'pfn_ebitda', 'pfn_equity', 'min_liquidity']);
});

test('the series are free of infinite values so they can be encoded as JSON', function (): void {
    $evaluation = (new CovenantEvaluator)->evaluate(sfpSynthetic(6, ['ebitda' => 0.0, 'pfn' => 1000.0]), Jurisdiction::CH_FER, [], sfpLegalOpening());

    expect(json_encode($evaluation, JSON_THROW_ON_ERROR))->toBeString();
});

test('end to end: the stress scenario breaches the Italian early warning, the base case of a healthy Swiss company stays green on the statutory checks', function (): void {
    $stress = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::STRESS));
    $base = sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE));
    $opening = sfpOpening()->toAmounts();

    $stressEvaluation = (new CovenantEvaluator)->evaluate($stress['months'], Jurisdiction::IT_OIC, [], $opening);
    $baseEvaluation = (new CovenantEvaluator)->evaluate($base['months'], Jurisdiction::CH_FER, [], $opening);

    expect($stressEvaluation['governance']['status'])->toBe('red')->and($stressEvaluation['overall'])->toBe('red')
        ->and(sfpAssessment($stressEvaluation, 'it_dscr_6m')['first_breach_month'])->not->toBeNull()
        ->and($baseEvaluation['governance']['status'])->toBe('green');
});
