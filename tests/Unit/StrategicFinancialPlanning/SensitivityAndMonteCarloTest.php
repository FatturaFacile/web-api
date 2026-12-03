<?php

declare(strict_types=1);

use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;
use Modules\StrategicFinancialPlanning\Domain\Services\MonteCarloSimulator;
use Modules\StrategicFinancialPlanning\Domain\Services\SensitivityAnalyzer;
use Modules\StrategicFinancialPlanning\Domain\Services\ThreeStatementEngine;

require_once __DIR__.'/PlanningFixtures.php';

/**
 * @param  array<string, mixed>  $result
 * @return array<string, mixed>
 */
function sfpTornadoRow(array $result, string $driver): array
{
    foreach ($result['drivers'] as $row) {
        if ($row['driver'] === $driver) {
            return $row;
        }
    }

    throw new RuntimeException("No tornado row for {$driver}");
}

test('the tornado shocks every catalog driver down and up and ranks them by the swing of the ending cash', function (): void {
    $result = (new SensitivityAnalyzer(new ThreeStatementEngine))->analyze(sfpInput(Jurisdiction::CH_FER));
    $swings = array_column($result['drivers'], 'swing_ending_cash');

    expect(array_column($result['drivers'], 'driver'))->toEqualCanonicalizing(array_keys(DriverCatalog::sensitivityShocks()))
        ->and($swings)->toBe(array_values(collect($swings)->sortDesc()->all()))
        ->and($result['baseline'])->toHaveKeys(['ending_cash', 'min_dscr_12m', 'total_ebitda']);
});

test('each driver moves the ending cash in the expected direction', function (): void {
    $result = (new SensitivityAnalyzer(new ThreeStatementEngine))->analyze(sfpInput(Jurisdiction::CH_FER));

    foreach (['volume_growth_pct', 'price_index_pct'] as $driver) {
        $row = sfpTornadoRow($result, $driver);
        expect($row['high']['ending_cash'])->toBeGreaterThan($row['low']['ending_cash']);
    }

    foreach (['cogs_inflation_pct', 'dso', 'dio', 'interest_shock_bps'] as $driver) {
        $row = sfpTornadoRow($result, $driver);
        expect($row['high']['ending_cash'])->toBeLessThan($row['low']['ending_cash']);
    }

    $dpo = sfpTornadoRow($result, 'dpo');

    expect($dpo['high']['ending_cash'])->toBeGreaterThan($dpo['low']['ending_cash']);
});

test('the deltas are the differences against the unshocked scenario and working capital does not touch the EBITDA', function (): void {
    $result = (new SensitivityAnalyzer(new ThreeStatementEngine))->analyze(sfpInput(Jurisdiction::IT_OIC));
    $dso = sfpTornadoRow($result, 'dso');
    $price = sfpTornadoRow($result, 'price_index_pct');

    expect($dso['delta_high']['ending_cash'])->toBe(round($dso['high']['ending_cash'] - $result['baseline']['ending_cash'], 4))
        ->and($dso['delta_low']['total_ebitda'])->toBe(0.0)->and($dso['delta_high']['total_ebitda'])->toBe(0.0)
        ->and($price['delta_high']['total_ebitda'])->toBeGreaterThan(0.0)->and($price['delta_low']['total_ebitda'])->toBeLessThan(0.0)
        ->and($dso['swing_ending_cash'])->toBe(round(abs($dso['high']['ending_cash'] - $dso['low']['ending_cash']), 2))
        ->and($dso['shock'])->toBe(DriverCatalog::sensitivityShocks()['dso']);
});

test('the exchange rate only matters when part of the business is in a foreign currency', function (): void {
    $domestic = (new SensitivityAnalyzer(new ThreeStatementEngine))->analyze(sfpInput(Jurisdiction::CH_FER));
    $exposed = (new SensitivityAnalyzer(new ThreeStatementEngine))->analyze(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 36, ['foreign_revenue_share_pct' => 40.0]));

    expect(sfpTornadoRow($domestic, 'fx_delta_pct')['swing_ending_cash'])->toBe(0.0)->and(sfpTornadoRow($exposed, 'fx_delta_pct')['swing_ending_cash'])->toBeGreaterThan(100000.0);
});

test('custom shocks replace the default ones and the analysis leaves the input untouched', function (): void {
    $input = sfpInput(Jurisdiction::CH_FER);
    $before = $input->drivers->values;
    $result = (new SensitivityAnalyzer(new ThreeStatementEngine))->analyze($input, ['dso' => 5.0]);

    expect($result['drivers'])->toHaveCount(1)->and($result['drivers'][0]['shock'])->toBe(5.0)->and($input->drivers->values)->toBe($before);
});

test('the Monte Carlo run is reproducible for a seed and different for another', function (): void {
    $simulator = new MonteCarloSimulator(new ThreeStatementEngine);
    $input = sfpInput(Jurisdiction::CH_FER);

    $first = $simulator->simulate($input, 50, 99);
    $again = (new MonteCarloSimulator(new ThreeStatementEngine))->simulate($input, 50, 99);
    $other = $simulator->simulate($input, 50, 100);

    expect($again)->toBe($first)->and($other['ending_cash'])->not->toBe($first['ending_cash'])->and($first['seed'])->toBe(99);
});

test('the Monte Carlo bands are ordered, cover the whole horizon and the DSCR bands stop where no full window is left', function (): void {
    $result = (new MonteCarloSimulator(new ThreeStatementEngine))->simulate(sfpInput(Jurisdiction::CH_FER), 50, 5);

    expect($result['months'])->toHaveCount(36)->and($result['iterations'])->toBe(50);

    foreach ($result['months'] as $i => $month) {
        expect($month['index'])->toBe($i + 1)->and($month['cash']['p10'])->toBeLessThanOrEqual($month['cash']['p50'])->and($month['cash']['p50'])->toBeLessThanOrEqual($month['cash']['p90']);

        if ($month['dscr'] !== null) {
            expect($month['dscr']['p10'])->toBeLessThanOrEqual($month['dscr']['p50'])->and($month['dscr']['p50'])->toBeLessThanOrEqual($month['dscr']['p90']);
        }
    }

    expect($result['months'][24]['dscr'])->not->toBeNull()->and($result['months'][25]['dscr'])->toBeNull()->and($result['months'][35]['dscr'])->toBeNull()
        ->and($result['ending_cash']['p10'])->toBeLessThan($result['ending_cash']['p90'])
        ->and($result['probability_liquidity_shortfall'])->toBeGreaterThanOrEqual(0.0)->and($result['probability_liquidity_shortfall'])->toBeLessThanOrEqual(1.0)
        ->and($result['probability_dscr_below_one'])->toBeGreaterThanOrEqual(0.0)->and($result['probability_dscr_below_one'])->toBeLessThanOrEqual(1.0)
        ->and($result['min_dscr'])->toHaveKeys(['p10', 'p50', 'p90']);
});

test('the iterations are kept between 50 and 500', function (): void {
    $simulator = new MonteCarloSimulator(new ThreeStatementEngine);

    expect($simulator->simulate(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 12), 10, 1)['iterations'])->toBe(MonteCarloSimulator::MIN_ITERATIONS)
        ->and(MonteCarloSimulator::MAX_ITERATIONS)->toBe(500);
});

test('a stress scenario is far more likely to run out of liquidity than an optimistic one', function (): void {
    $simulator = new MonteCarloSimulator(new ThreeStatementEngine);
    $stress = $simulator->simulate(sfpInput(Jurisdiction::CH_FER, ScenarioKind::STRESS), 50, 7);
    $optimistic = $simulator->simulate(sfpInput(Jurisdiction::CH_FER, ScenarioKind::OPTIMISTIC), 50, 7);

    expect($stress['probability_liquidity_shortfall'])->toBeGreaterThan($optimistic['probability_liquidity_shortfall'])
        ->and($stress['ending_cash']['p50'])->toBeLessThan($optimistic['ending_cash']['p50']);
});

test('a zero seed is accepted', function (): void {
    expect((new MonteCarloSimulator(new ThreeStatementEngine))->simulate(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 12), 50, 0)['months'])->toHaveCount(12);
});
