<?php

declare(strict_types=1);

use Modules\SolarOm\Domain\Services\SoilingAnalyzer;
use Modules\SolarOm\Domain\Services\StringAnomalyDetector;

/**
 * @param  list<float>  $ratios
 * @return list<array{date: string, pr_corr: float, h_poa: float}>
 */
function soilingSeries(array $ratios, float $h = 5.0): array
{
    $series = [];

    foreach ($ratios as $index => $ratio) {
        $series[] = ['date' => sprintf('2026-11-%02d', $index + 1), 'pr_corr' => $ratio, 'h_poa' => $h];
    }

    return $series;
}

it('triggers the washing when the accumulated soiling loss exceeds the washing cost', function (): void {
    $result = (new SoilingAnalyzer)->analyse(soilingSeries([84, 84, 84, 83, 82, 81, 80, 79, 78, 77]), 1000.0, 0.1, 100.0);

    expect($result['baseline_pr'])->toBe(84.0)
        ->and($result['current_pr'])->toBe(77.0)
        ->and($result['cumulative_loss_kwh'])->toBe(1400.0)
        ->and($result['cumulative_loss_cost'])->toBe(140.0)
        ->and($result['daily_loss_cost'])->toBe(30.0)
        ->and($result['soiling_index_percent'])->toBe(8.333)
        ->and($result['break_even'])->toBeTrue()
        ->and($result['days_to_break_even'])->toBe(0)
        ->and($result['slope_pr_per_day'])->toBeLessThan(0.0);
});

it('projects the days left to the economic break-even while washing is not yet worth it', function (): void {
    $result = (new SoilingAnalyzer)->analyse(soilingSeries([84, 84, 84, 83, 82, 81, 80, 79, 78, 77]), 1000.0, 0.1, 500.0);

    expect($result['break_even'])->toBeFalse()->and($result['days_to_break_even'])->toBe(12);
});

it('reports nothing with fewer than three comparable days', function (): void {
    $result = (new SoilingAnalyzer)->analyse(soilingSeries([84, 83]), 1000.0, 0.1, 100.0);

    expect($result['baseline_pr'])->toBeNull()->and($result['break_even'])->toBeFalse()->and($result['cumulative_loss_cost'])->toBe(0.0);
});

it('measures the slope of the performance ratio by least squares', function (): void {
    $analyzer = new SoilingAnalyzer;

    expect($analyzer->slope([1.0, 2.0, 3.0, 4.0]))->toEqualWithDelta(1.0, 0.00001)
        ->and($analyzer->slope([4.0, 3.0, 2.0, 1.0]))->toEqualWithDelta(-1.0, 0.00001)
        ->and($analyzer->slope([5.0]))->toBe(0.0);
});

it('flags the string that runs below the median of its MPPT siblings and prices its loss', function (): void {
    $strings = [
        ['id' => 's1', 'code' => 'S1', 'mppt_id' => 'm1', 'inverter_id' => 'i1', 'current' => 9.0, 'kwp' => 5.0],
        ['id' => 's2', 'code' => 'S2', 'mppt_id' => 'm1', 'inverter_id' => 'i1', 'current' => 9.1, 'kwp' => 5.0],
        ['id' => 's3', 'code' => 'S3', 'mppt_id' => 'm1', 'inverter_id' => 'i1', 'current' => 6.0, 'kwp' => 5.0],
    ];

    $anomalies = (new StringAnomalyDetector)->detect($strings, ['i1' => 'operational'], 10.0, 1.0);

    expect($anomalies)->toHaveCount(1)
        ->and($anomalies[0]['string_id'])->toBe('s3')
        ->and($anomalies[0]['reason'])->toBe('current_deviation')
        ->and($anomalies[0]['deviation_percent'])->toBe(33.33)
        ->and($anomalies[0]['lost_kw'])->toBe(1.667);
});

it('takes the strings of a faulty inverter as lost in full and an open string as an open circuit', function (): void {
    $strings = [
        ['id' => 'a1', 'code' => 'A1', 'mppt_id' => 'ma', 'inverter_id' => 'i-fault', 'current' => 9.0, 'kwp' => 4.0],
        ['id' => 'b1', 'code' => 'B1', 'mppt_id' => 'mb', 'inverter_id' => 'i-ok', 'current' => 9.0, 'kwp' => 4.0],
        ['id' => 'b2', 'code' => 'B2', 'mppt_id' => 'mb', 'inverter_id' => 'i-ok', 'current' => 9.0, 'kwp' => 4.0],
        ['id' => 'b3', 'code' => 'B3', 'mppt_id' => 'mb', 'inverter_id' => 'i-ok', 'current' => 0.0, 'kwp' => 4.0],
    ];

    $anomalies = collect((new StringAnomalyDetector)->detect($strings, ['i-fault' => 'fault', 'i-ok' => 'operational'], 10.0, 0.5))->keyBy('string_id');

    expect($anomalies->keys()->all())->toBe(['a1', 'b3'])
        ->and($anomalies['a1']['reason'])->toBe('inverter_outage')
        ->and($anomalies['a1']['lost_kw'])->toBe(2.0)
        ->and($anomalies['b3']['reason'])->toBe('open_string')
        ->and($anomalies['b3']['deviation_percent'])->toBe(100.0);
});

it('ignores curtailed and maintained inverters and lone strings and takes the mean of an even median', function (): void {
    $detector = new StringAnomalyDetector;
    $strings = [
        ['id' => 'c1', 'code' => 'C1', 'mppt_id' => 'mc', 'inverter_id' => 'i-cut', 'current' => 1.0, 'kwp' => 4.0],
        ['id' => 'c2', 'code' => 'C2', 'mppt_id' => 'mc', 'inverter_id' => 'i-cut', 'current' => 9.0, 'kwp' => 4.0],
        ['id' => 'd1', 'code' => 'D1', 'mppt_id' => 'md', 'inverter_id' => 'i-ok', 'current' => 2.0, 'kwp' => 4.0],
    ];

    expect($detector->detect($strings, ['i-cut' => 'curtailed_dso', 'i-ok' => 'operational'], 10.0, 1.0))->toBe([])
        ->and($detector->median([1.0, 3.0]))->toBe(2.0)
        ->and($detector->median([]))->toBe(0.0);
});
