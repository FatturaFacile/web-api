<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\DailyMetric;

require_once __DIR__.'/SolarOmSupport.php';

uses(RefreshDatabase::class);

/**
 * Ten days: the temperature corrected PR decays from 84 to 77 percent; day 9 loses two hours to a DSO curtailment (teledistacco)
 * and day 10 one hour to a forced outage.
 *
 * @return list<array<string, mixed>>
 */
function soSoilingDays(): array
{
    return soDays([84, 84, 84, 83, 82, 81, 80, 79, 78, 77], [8 => ['dso_curtailment_hours' => 2], 9 => ['forced_outage_hours' => 1]]);
}

beforeEach(function (): void {
    soSetUp($this);
    $this->plant = soPlant($this, ['washing_cost_per_kwp' => 0.1]);
});

it('computes the IEC 61724-1 performance ratio and the temperature corrected performance ratio', function (): void {
    $result = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soSoilingDays()])->assertOk()->json('data');

    expect($result['ingested_days'])->toBe(10)
        ->and($result['days'])->toBe(10)
        ->and($result['performance_ratio'])->toEqualWithDelta(75.516, 0.001)
        ->and($result['temperature_corrected_pr'])->toEqualWithDelta(81.2, 0.001);

    $first = treasuryInTenant($this->tenant, fn (): DailyMetric => DailyMetric::query()->orderBy('metric_date')->firstOrFail());

    expect((float) $first->performance_ratio_pr)->toEqualWithDelta(78.12, 0.001)
        ->and((float) $first->temperature_corrected_pr)->toEqualWithDelta(84.0, 0.001)
        ->and((float) $first->expected_energy_kwh)->toEqualWithDelta(4100.0, 0.01)
        ->and((float) $first->temperature_corrected_expected_energy_kwh)->toEqualWithDelta(3813.0, 0.01);
});

it('counts the contractual availability without the DSO curtailment hours', function (): void {
    $result = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soSoilingDays()])->assertOk()->json('data');

    // 8 normal days of 8 h, one day of 6 h (2 h curtailed) and one day of 8 h with 1 h of outage: 77 h available over 78 h.
    expect($result['availability'])->toEqualWithDelta(98.718, 0.001)
        ->and($result['sla']['kind'])->toBe('bonus')
        ->and($result['sla']['points'])->toEqualWithDelta(0.218, 0.001);

    $curtailed = treasuryInTenant($this->tenant, fn (): DailyMetric => DailyMetric::query()->whereDate('metric_date', now()->subDay()->toDateString())->firstOrFail());

    expect((float) $curtailed->contractual_availability_percent)->toEqual(100.0)->and((float) $curtailed->available_hours)->toEqual(6.0);
});

it('prices the lost production against the temperature corrected budget and the opportunity cost', function (): void {
    $result = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soSoilingDays()])->assertOk()->json('data');

    // 46.5 + 93 + 139.5 kWh on days 6-8, nothing on the curtailed day 9 (the curtailed share is excluded) and 232.5 kWh on day 10.
    expect($result['lost_production_kwh'])->toEqualWithDelta(511.5, 0.05)
        ->and($result['lost_production_opportunity_cost'])->toEqualWithDelta(51.15, 0.01);
});

it('proposes a washing campaign once the soiling loss exceeds the washing cost, once', function (): void {
    $first = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soSoilingDays()])->assertOk()->json('data.soiling');

    expect($first['break_even'])->toBeTrue()
        ->and($first['baseline_pr'])->toEqual(84.0)
        ->and($first['cumulative_loss_cost'])->toEqual(140.0)
        ->and($first['washing_cost'])->toEqual(100.0)
        ->and($first['proposed_campaign_id'])->not->toBeNull();

    $campaign = treasuryInTenant($this->tenant, fn (): Campaign => Campaign::query()->findOrFail($first['proposed_campaign_id']));

    expect($campaign->campaign_type)->toBe('panel_washing')
        ->and($campaign->status)->toBe('proposed')
        ->and($campaign->proposal_reason)->toBe('soiling_break_even')
        ->and($campaign->cost)->toEqual(100.0);

    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/compute', [])->assertOk()->assertJsonPath('data.soiling.proposed_campaign_id', null);
    expect(treasuryInTenant($this->tenant, fn (): int => Campaign::query()->count()))->toBe(1);
});

it('does not propose a washing while the soiling costs less than it', function (): void {
    $plant = soPlant($this, ['code' => 'CHEAP', 'washing_cost_per_kwp' => 10]);

    $result = $this->postJson(SO_API.'/plants/'.$plant->id.'/telemetry', ['days' => soSoilingDays()])->assertOk()->json('data.soiling');

    expect($result['break_even'])->toBeFalse()->and($result['proposed_campaign_id'])->toBeNull()->and($result['days_to_break_even'])->toBeGreaterThan(0);
});

it('reports the soiling curve of the plant without creating anything', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soSoilingDays()])->assertOk();
    $before = treasuryInTenant($this->tenant, fn (): int => Campaign::query()->count());

    $soiling = $this->getJson(SO_API.'/plants/'.$this->plant->id.'/soiling')->assertOk()->json('data');

    expect($soiling['curve'])->toHaveCount(10)
        ->and($soiling['soiling_index_percent'])->toBe(8.333)
        ->and($soiling['last_washing'])->toBeNull()
        ->and(treasuryInTenant($this->tenant, fn (): int => Campaign::query()->count()))->toBe($before);
});

it('simulates the SLA of a period as a bonus above the guarantee and as liquidated damages below it', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soSoilingDays()])->assertOk();
    $query = '?from='.now()->subDays(9)->toDateString().'&to='.now()->toDateString();

    $bonus = $this->getJson(SO_API.'/plants/'.$this->plant->id.'/sla'.$query)->assertOk()->json('data');

    expect($bonus['kind'])->toBe('bonus')
        ->and($bonus['contractual_hours'])->toEqual(78.0)
        ->and($bonus['available_hours'])->toEqual(77.0)
        ->and($bonus['dso_curtailment_hours'])->toEqual(2.0)
        ->and($bonus['amount'])->toBeGreaterThan(0.0);

    $this->putJson(SO_API.'/plants/'.$this->plant->id, ['guaranteed_availability_percent' => 99.5])->assertOk();
    $penalty = $this->getJson(SO_API.'/plants/'.$this->plant->id.'/sla'.$query)->assertOk()->json('data');

    // 0.782 points x 38,130 kWh x 0.1 EUR/kWh / 100.
    expect($penalty['kind'])->toBe('penalty')->and($penalty['points'])->toEqualWithDelta(0.782, 0.001)->and($penalty['amount'])->toEqualWithDelta(29.82, 0.05);
});

it('is idempotent by date and keeps the series ordered', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soDays([80, 80])])->assertOk();
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soDays([82, 82])])->assertOk();

    $series = $this->getJson(SO_API.'/plants/'.$this->plant->id.'/series?from='.now()->subDays(5)->toDateString().'&to='.now()->toDateString())->assertOk()->json('data.series');

    expect($series)->toHaveCount(2)
        ->and((float) $series[0]['temperature_corrected_pr'])->toEqualWithDelta(82.0, 0.001)
        ->and($series[0]['date'] < $series[1]['date'])->toBeTrue();
});

it('validates the telemetry', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => [['metric_date' => 'nope', 'h_poa_kwh_m2' => 40, 'actual_ac_energy_kwh' => -1, 'total_sunlight_hours' => 30]]])
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['days.0.metric_date', 'days.0.h_poa_kwh_m2', 'days.0.actual_ac_energy_kwh', 'days.0.total_sunlight_hours']);
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/compute', ['from' => '2026-11-10', 'to' => '2026-11-01'])->assertUnprocessable()->assertJsonValidationErrors(['to']);
});

it('fills the grid injection from the production and the self consumption', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soDays([80], [0 => ['self_consumed_kwh' => 1000]])])->assertOk();

    $metric = treasuryInTenant($this->tenant, fn (): DailyMetric => DailyMetric::query()->firstOrFail());

    expect((float) $metric->grid_injected_kwh)->toEqualWithDelta(3720.0 - 1000.0, 0.01);
});
