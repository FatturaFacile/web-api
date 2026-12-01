<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SolarOm\Models\Campaign;

require_once __DIR__.'/SolarOmSupport.php';

uses(RefreshDatabase::class);

/**
 * Thirty days of telemetry with a washing 14 days ago: the temperature corrected PR is 78 percent on the 16 days before it and 83
 * percent on the 14 days after it.
 *
 * @return list<array<string, mixed>>
 */
function soWashingDays(): array
{
    return soDays([...array_fill(0, 16, 78), ...array_fill(0, 14, 83)]);
}

beforeEach(function (): void {
    soSetUp($this);
    $this->plant = soPlant($this);
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soWashingDays()])->assertOk();
});

/**
 * A washing executed `$daysAgo` days ago, with the rinse water conductivity.
 */
function soExecutedWashing(object $test, int $daysAgo = 14, float $conductivity = 12.5): string
{
    $id = (string) $test->postJson(SO_API.'/plants/'.$test->plant->id.'/campaigns', [
        'campaign_type' => 'panel_washing', 'scheduled_date' => now()->subDays($daysAgo)->toDateString(), 'cost' => 100,
    ])->assertCreated()->json('data.id');

    $test->postJson(SO_API.'/campaigns/'.$id.'/execute', ['executed_on' => now()->subDays($daysAgo)->toDateString(), 'water_conductivity_us_cm' => $conductivity])->assertOk();

    return $id;
}

it('schedules a washing with the default method and the cost of the plant', function (): void {
    $campaign = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/campaigns', ['campaign_type' => 'panel_washing', 'scheduled_date' => '2026-12-05'])->assertCreated()->json('data');

    expect($campaign['status'])->toBe('scheduled')
        ->and($campaign['cleaning_method'])->toBe('ro_water_rotating_brushes')
        ->and($campaign['cost'])->toEqual(10000.0)
        ->and($campaign['code'])->toStartWith('WSH-')
        ->and($campaign['currency'])->toBe('EUR');

    $mowing = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/campaigns', ['campaign_type' => 'vegetation_mowing', 'scheduled_date' => '2026-12-06', 'cost' => 1800])->assertCreated()->json('data');

    expect($mowing['code'])->toStartWith('MOW-')->and($mowing['cleaning_method'])->toBeNull()->and($mowing['cost'])->toEqual(1800.0);
});

it('logs the execution with the demineralised water conductivity check', function (): void {
    $id = soExecutedWashing($this, 14, 12.5);
    $bad = (string) $this->postJson(SO_API.'/plants/'.$this->plant->id.'/campaigns', ['campaign_type' => 'panel_washing', 'scheduled_date' => '2026-11-20'])->assertCreated()->json('data.id');

    $good = $this->getJson(SO_API.'/campaigns?plant_id='.$this->plant->id.'&status=executed')->assertOk()->json('data.0');

    expect($good['id'])->toBe($id)->and($good['status'])->toBe('executed')->and($good['water_quality_ok'])->toBeTrue()->and($good['water_conductivity_us_cm'])->toBe(12.5);

    $this->postJson(SO_API.'/campaigns/'.$bad.'/execute', ['executed_on' => '2026-11-20', 'water_conductivity_us_cm' => 120])->assertOk()->assertJsonPath('data.water_quality_ok', false);
    $this->postJson(SO_API.'/campaigns/'.$bad.'/execute', ['executed_on' => '2026-11-20'])->assertUnprocessable()->assertJsonPath('code', 'campaign_invalid_transition');
    $this->postJson(SO_API.'/campaigns/'.$bad.'/execute', ['executed_on' => '2027-01-01'])->assertUnprocessable()->assertJsonValidationErrors(['executed_on']);
});

it('certifies the 7 day pre against post performance ratio gain and the yield recovery', function (): void {
    $id = soExecutedWashing($this);

    $campaign = $this->postJson(SO_API.'/campaigns/'.$id.'/certify', [])->assertOk()->json('data');

    expect($campaign['status'])->toBe('certified')
        ->and($campaign['pr_7d_pre_cleaning'])->toEqual(78.0)
        ->and($campaign['pr_7d_post_cleaning'])->toEqual(83.0)
        ->and($campaign['pr_gain_percent'])->toBe(6.41)
        ->and($campaign['recovered_kwh'])->toEqual(7500.0)
        ->and($campaign['roi_payback_days'])->toEqual(4.0)
        ->and($campaign['certified_at'])->not->toBeNull()
        ->and($campaign['certification']['pr_gain_percent'])->toBe(6.41)
        ->and($campaign['certification']['water']['compliant'])->toBeTrue()
        ->and($campaign['certification']['water']['limit_us_cm'])->toEqual(50.0)
        ->and($campaign['certification']['days_pre'])->toBe(7)
        ->and($campaign['certification']['days_post'])->toBe(7)
        ->and($campaign['certification']['plant']['code'])->toBe('IT-PV-001')
        ->and($campaign['certification']['projection_days'])->toBe(30);
});

it('refuses to certify a campaign that was not executed, is not a washing or has no data around it', function (): void {
    $pending = (string) $this->postJson(SO_API.'/plants/'.$this->plant->id.'/campaigns', ['campaign_type' => 'panel_washing', 'scheduled_date' => '2026-12-05'])->assertCreated()->json('data.id');
    $mowing = (string) $this->postJson(SO_API.'/plants/'.$this->plant->id.'/campaigns', ['campaign_type' => 'vegetation_mowing', 'scheduled_date' => '2026-12-06'])->assertCreated()->json('data.id');
    $today = soExecutedWashing($this, 0);

    $this->postJson(SO_API.'/campaigns/'.$pending.'/certify', [])->assertUnprocessable()->assertJsonPath('code', 'campaign_not_executed');
    $this->postJson(SO_API.'/campaigns/'.$mowing.'/certify', [])->assertUnprocessable()->assertJsonPath('code', 'campaign_not_washing');
    $this->postJson(SO_API.'/campaigns/'.$today.'/certify', [])->assertUnprocessable()->assertJsonPath('code', 'campaign_insufficient_data');
});

it('confirms the proposal of the soiling engine into the calendar', function (): void {
    $cheap = soPlant($this, ['code' => 'SOILED', 'washing_cost_per_kwp' => 0.1]);
    $this->postJson(SO_API.'/plants/'.$cheap->id.'/telemetry', ['days' => soDays([84, 84, 84, 83, 82, 81, 80, 79, 78, 77])])->assertOk();

    $proposal = collect($this->getJson(SO_API.'/campaigns?plant_id='.$cheap->id.'&status=proposed')->assertOk()->json('data'))->first();

    expect($proposal['proposal_reason'])->toBe('soiling_break_even')->and($proposal['scheduled_date'])->toBeNull();

    $this->postJson(SO_API.'/campaigns/'.$proposal['id'].'/plan', ['scheduled_date' => '2026-12-09', 'cleaning_method' => 'autonomous_robot'])
        ->assertOk()
        ->assertJsonPath('data.status', 'scheduled')
        ->assertJsonPath('data.scheduled_date', '2026-12-09')
        ->assertJsonPath('data.cleaning_method', 'autonomous_robot');
    $this->postJson(SO_API.'/campaigns/'.$proposal['id'].'/plan', [])->assertUnprocessable()->assertJsonValidationErrors(['scheduled_date']);
});

it('does not touch the campaigns of another company', function (): void {
    $id = soExecutedWashing($this);
    $foreign = treasuryActor($this, 'accountant', $this->otherTenant);
    treasuryActAs($this, $foreign, $this->otherTenant);

    $this->postJson(SO_API.'/campaigns/'.$id.'/certify', [])->assertNotFound();
    $this->postJson(SO_API.'/campaigns/'.$id.'/execute', ['executed_on' => '2026-11-20'])->assertNotFound();
    expect($this->getJson(SO_API.'/campaigns')->assertOk()->json('data'))->toBe([]);
    expect(treasuryInTenant($this->tenant, fn (): int => Campaign::query()->count()))->toBe(1);
});
