<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\ServiceVisit;

require_once __DIR__.'/PoolSupport.php';

uses(RefreshDatabase::class);

/**
 * Three installations: two with an active contract (zones "Como Nord" and "Lago") and one without any contract.
 *
 * @param  array<string, mixed>  $contract
 * @return array{0: Installation, 1: Installation, 2: Installation}
 */
function poolFleet(object $test, array $contract = []): array
{
    $villa = poolInstallation($test, ['name' => 'Villa Rossi', 'zone' => 'Como Nord', 'postal_code' => '22100']);
    $hotel = poolInstallation($test, ['name' => 'Hotel Lago', 'zone' => 'Lago', 'postal_code' => '22021', 'installation_type' => 'PUBLIC_HOTEL_POOL']);
    $orphan = poolInstallation($test, ['name' => 'Senza contratto', 'zone' => 'Como Nord', 'postal_code' => '22100']);
    poolContract($test, $villa, $contract);
    poolContract($test, $hotel, array_merge(['contract_tier' => 'PREMIUM'], $contract));

    return [$villa, $hotel, $orphan];
}

test('the opening campaign previews the visits and skips the installations without an active contract', function (): void {
    poolSetUp($this);
    [, , $orphan] = poolFleet($this);

    $preview = $this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertOk();

    expect($preview->json('data.total'))->toBe(2)
        ->and(collect($preview->json('data.visits'))->pluck('visit_type')->unique()->all())->toBe(['OPENING'])
        ->and(collect($preview->json('data.visits'))->pluck('scheduled_date')->unique()->all())->toBe(['2027-03-01'])
        ->and($preview->json('data.skipped.0.installation_id'))->toBe((string) $orphan->id)
        ->and($preview->json('data.skipped.0.reason_code'))->toBe('NO_ACTIVE_CONTRACT')
        ->and(ServiceVisit::query()->count())->toBe(0);
});

test('creating the campaign schedules the visits with the checklist, numbers and the default technician and a second run skips them', function (): void {
    poolSetUp($this);
    poolFleet($this);

    $created = $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31', 'assign_crew_label' => 'Squadra A'])
        ->assertCreated()->assertJsonPath('data.created', 2);
    $visits = ServiceVisit::query()->orderBy('number')->get();

    expect($created->json('data.zones'))->toBe([['zone' => 'Como Nord', 'visits' => 1], ['zone' => 'Lago', 'visits' => 1]])
        ->and($visits->pluck('number')->all())->toBe(['PWV-2027-000001', 'PWV-2027-000002'])
        ->and($visits->pluck('crew_label')->unique()->all())->toBe(['Squadra A'])
        ->and(collect($visits->first()->checklist)->pluck('code')->all())->toContain('COVER_REMOVAL', 'PUMP_CONTROLLER_REASSEMBLY', 'FILTER_BACKWASH', 'BALANCE_TANK_CLEANING', 'BOTTOM_VACUUMING', 'WATERLINE_BRUSHING', 'CHEMICAL_DOSING');

    $again = $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertCreated();

    expect($again->json('data.created'))->toBe(0)
        ->and(collect($again->json('data.skipped'))->pluck('reason_code')->unique()->sort()->values()->all())->toBe(['ALREADY_SCHEDULED', 'NO_ACTIVE_CONTRACT']);
});

test('a crew serves a limited number of installations a day and the rest of the window is used', function (): void {
    poolSetUp($this);
    poolFleet($this);
    config(['pool_wellness.campaign.visits_per_day' => 1]);

    $dates = collect($this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'OPENING', 'from' => '2027-03-05', 'to' => '2027-03-31'])->assertOk()->json('data.visits'))->pluck('scheduled_date')->all();
    $short = $this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'OPENING', 'from' => '2027-03-05', 'to' => '2027-03-05'])->assertOk();

    // 5 March 2027 is a Friday: the second visit goes to Monday the 8th
    expect($dates)->toBe(['2027-03-05', '2027-03-08'])
        ->and($short->json('data.total'))->toBe(1)
        ->and(collect($short->json('data.skipped'))->pluck('reason_code')->all())->toContain('WINDOW_TOO_SHORT');
});

test('the winterizing campaign respects what the contract includes', function (): void {
    poolSetUp($this);
    $villa = poolInstallation($this, ['name' => 'Villa Rossi', 'zone' => 'Como Nord']);
    $hotel = poolInstallation($this, ['name' => 'Hotel Lago', 'zone' => 'Lago']);
    poolContract($this, $villa, ['includes_winterizing' => false]);
    poolContract($this, $hotel);

    $preview = $this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'WINTERIZING', 'from' => '2027-09-01', 'to' => '2027-11-15'])->assertOk();

    expect($preview->json('data.total'))->toBe(1)
        ->and(collect($preview->json('data.skipped'))->pluck('reason_code')->all())->toContain('CONTRACT_EXCLUDES_VISIT')
        ->and($preview->json('data.visits.0.installation_name'))->toBe('Hotel Lago')
        ->and($preview->json('data.visits.0.visit_type'))->toBe('WINTERIZING');
});

test('the campaign is filtered by zone, postal code, contract tier and technician or crew', function (): void {
    poolSetUp($this);
    poolFleet($this);
    $base = ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'];

    expect($this->postJson(POOL_API.'/campaigns/preview', $base + ['zones' => ['Lago']])->json('data.total'))->toBe(1)
        ->and($this->postJson(POOL_API.'/campaigns/preview', $base + ['postal_codes' => ['22100']])->json('data.total'))->toBe(1)
        ->and($this->postJson(POOL_API.'/campaigns/preview', $base + ['contract_tiers' => ['PREMIUM']])->json('data.visits.0.installation_name'))->toBe('Hotel Lago')
        ->and($this->postJson(POOL_API.'/campaigns/preview', $base + ['crew_label' => 'Nobody'])->json('data.total'))->toBe(0);
});

test('the weekly route repeats on the weekday of the zone up to the visits sold by the contract and is grouped by zone', function (): void {
    poolSetUp($this);
    poolFleet($this, ['weekly_visits_count' => 3]);

    $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'WEEKLY_ROUTE', 'from' => '2027-03-01', 'to' => '2027-04-30'])->assertCreated()->assertJsonPath('data.created', 6);
    $dates = ServiceVisit::query()->with('installation')->orderBy('scheduled_date')->get()->groupBy(fn (ServiceVisit $v): string => $v->installation->zone)->map(fn ($g) => $g->map(fn (ServiceVisit $v): string => $v->scheduled_date->toDateString())->all());

    // zones are sorted ("Como Nord", "Lago") and take Monday and Tuesday
    expect($dates['Como Nord'])->toBe(['2027-03-01', '2027-03-08', '2027-03-15'])
        ->and($dates['Lago'])->toBe(['2027-03-02', '2027-03-09', '2027-03-16']);

    $week = $this->getJson(POOL_API.'/routes/weekly?week_start=2027-03-03')->assertOk();

    expect($week->json('data.week_start'))->toBe('2027-03-01')
        ->and($week->json('data.week_end'))->toBe('2027-03-07')
        ->and($week->json('data.totals.planned'))->toBe(2)
        ->and(collect($week->json('data.zones'))->pluck('zone')->all())->toBe(['Como Nord', 'Lago'])
        ->and($week->json('data.zones.0.visits.0.visit_type'))->toBe('WEEKLY');

    $again = $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'WEEKLY_ROUTE', 'from' => '2027-03-01', 'to' => '2027-04-30'])->assertCreated();
    expect($again->json('data.created'))->toBe(0);
});

test('a biweekly contract is visited every second week', function (): void {
    poolSetUp($this);
    poolFleet($this, ['weekly_visits_count' => 10, 'visit_frequency' => 'BIWEEKLY']);

    $visits = collect($this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'WEEKLY_ROUTE', 'from' => '2027-03-01', 'to' => '2027-03-31', 'zones' => ['Como Nord']])->assertOk()->json('data.visits'));

    expect($visits->pluck('scheduled_date')->all())->toBe(['2027-03-01', '2027-03-15', '2027-03-29'])
        ->and($visits->pluck('visit_type')->unique()->all())->toBe(['BIWEEKLY']);
});

test('a planned visit is rescheduled, reassigned and cancelled, a completed one is final', function (): void {
    poolSetUp($this);
    poolFleet($this);
    $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertCreated();
    $id = (string) $this->getJson(POOL_API.'/visits?zone=Lago')->assertOk()->json('data.0.id');

    $this->patchJson(POOL_API.'/visits/'.$id, ['scheduled_date' => '2027-03-10', 'technician_id' => (string) $this->actor->id, 'crew_label' => 'Squadra B'])
        ->assertOk()->assertJsonPath('data.scheduled_date', '2027-03-10')->assertJsonPath('data.crew_label', 'Squadra B')->assertJsonPath('data.technician_name', 'Accountant');
    $this->getJson(POOL_API.'/visits?from=2027-03-09&to=2027-03-11')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(POOL_API.'/visits?visit_type=WINTERIZING')->assertOk()->assertJsonCount(0, 'data');
    $this->patchJson(POOL_API.'/visits/'.$id, ['status' => 'CANCELLED'])->assertOk()->assertJsonPath('data.status', 'CANCELLED');
    $this->patchJson(POOL_API.'/visits/'.$id, ['scheduled_date' => '2027-03-12'])->assertUnprocessable()->assertJsonPath('code', 'visit_not_open');
});

test('the campaign window is validated', function (): void {
    poolSetUp($this);

    $this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'OPENING', 'from' => '2027-03-31', 'to' => '2027-03-01'])->assertUnprocessable()->assertJsonValidationErrors(['to']);
    $this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'OPENING', 'from' => '2027-01-01', 'to' => '2028-12-31'])->assertUnprocessable()->assertJsonPath('code', 'invalid_window');
    $this->postJson(POOL_API.'/campaigns/preview', ['campaign_type' => 'NOPE', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertUnprocessable()->assertJsonValidationErrors(['campaign_type']);
});

test('the other company schedules nothing for the installations of this company', function (): void {
    poolSetUp($this);
    poolFleet($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertCreated()->assertJsonPath('data.created', 0);
    $this->getJson(POOL_API.'/visits')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(POOL_API.'/dashboard')->assertOk()->assertJsonPath('data.active_contracts', 0);
});

test('the dashboard counts the active contracts, the pending openings and winterizations, the non-compliant pools and the weekly progress', function (): void {
    poolSetUp($this);
    [$villa] = poolFleet($this);
    $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertCreated();
    $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'WINTERIZING', 'from' => '2027-09-01', 'to' => '2027-11-15'])->assertCreated();
    $this->postJson(POOL_API.'/chemistry/logs', ['installation_id' => (string) $villa->id, 'source' => 'MANUAL', 'readings' => poolReadings(['ph' => 8.3])])->assertCreated();

    $dashboard = $this->getJson(POOL_API.'/dashboard')->assertOk();

    expect($dashboard->json('data.active_contracts'))->toBe(2)
        ->and($dashboard->json('data.pending_openings'))->toBe(2)
        ->and($dashboard->json('data.pending_winterizations'))->toBe(2)
        ->and($dashboard->json('data.installations_total'))->toBe(3)
        ->and($dashboard->json('data.non_compliant_count'))->toBe(1)
        ->and($dashboard->json('data.non_compliant_installations.0.installation_name'))->toBe('Villa Rossi')
        ->and($dashboard->json('data.non_compliant_installations.0.compliance_status'))->toBe('NON_COMPLIANT_CRITICAL')
        ->and($dashboard->json('data.weekly_route.week_start'))->toBe('2027-03-01')
        ->and($dashboard->json('data.weekly_route.planned'))->toBe(2)
        ->and($dashboard->json('data.weekly_route.progress_percent'))->toBe(0);
});

test('contracts get a number, the currency and VAT of the country and the all-inclusive price includes the chemicals', function (): void {
    poolSetUp($this);
    $swiss = poolInstallation($this, ['name' => 'Thermalis', 'country' => 'CH', 'standard_profile' => 'SIA_385_9']);
    $italian = poolInstallation($this);

    $ch = poolContract($this, $swiss, ['contract_type' => 'FIXED_ALL_INCLUSIVE', 'chemicals_included' => false]);
    $it = poolContract($this, $italian);

    expect($ch['number'])->toBe('PWC-2027-0001')
        ->and($ch['currency'])->toBe('CHF')
        ->and($ch['vat_rate'])->toBe(8.1)
        ->and($ch['chemicals_included'])->toBeTrue()
        ->and($it['number'])->toBe('PWC-2027-0002')
        ->and($it['currency'])->toBe('EUR')
        ->and($it['vat_rate'])->toEqual(22)
        ->and($it['bills_extra_consumables'])->toBeTrue();

    $this->getJson(POOL_API.'/contracts?contract_tier=STANDARD')->assertOk()->assertJsonCount(2, 'data');
    $this->postJson(POOL_API.'/contracts', ['installation_id' => (string) $italian->id, 'contract_type' => 'BASE_PLUS_USAGE', 'contract_tier' => 'BASIC', 'status' => 'DRAFT', 'season_year' => 2027,
        'starts_on' => '2027-06-01', 'ends_on' => '2027-05-01', 'price_net' => 10])->assertUnprocessable()->assertJsonValidationErrors(['ends_on']);
});
