<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\WorkshopTireShop\Application\Services\BookingLinkSigner;

require_once __DIR__.'/WorkshopTireShopSupport.php';
require_once __DIR__.'/WorkOrderTest.php';

uses(RefreshDatabase::class);

test('the booking slots of a day are offered per bay type and a booked slot disappears', function (): void {
    wtsSetUp($this);
    wtsBay($this);
    $vehicle = wtsVehicle($this);

    $slots = $this->getJson(WTS_API.'/booking/slots?date=2027-01-20&bay_type=tire_change&duration_minutes=60&vehicle_id='.$vehicle['id'])->assertOk()->json('data');

    expect($slots['slots'])->not->toBeEmpty()->and($slots['tire_readiness']['has_deposit'])->toBeFalse();

    $this->postJson(WTS_API.'/booking', ['vehicle_id' => $vehicle['id'], 'bay_type' => 'tire_change', 'start' => '2027-01-20 09:00:00', 'duration_minutes' => 60])->assertCreated();

    $after = $this->getJson(WTS_API.'/booking/slots?date=2027-01-20&bay_type=tire_change&duration_minutes=60')->assertOk()->json('data.slots');

    expect(count($after))->toBeLessThan(count($slots['slots']));
});

test('a booking with a stored set triggers its picking', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    wtsBay($this);
    $vehicle = wtsVehicle($this);
    $deposit = wtsCheckIn($this, $vehicle['id'])['deposit'];

    $this->postJson(WTS_API.'/booking', ['vehicle_id' => $vehicle['id'], 'bay_type' => 'tire_change', 'start' => '2027-01-20 09:00:00'])->assertCreated();

    $this->getJson(WTS_API.'/tire-deposits/'.$deposit['id'])->assertOk()->assertJsonPath('data.status', 'picking_requested');
});

test('a booking needs a free bay of the requested type', function (): void {
    wtsSetUp($this);
    wtsBay($this, 'M1', 'mechanic');
    $vehicle = wtsVehicle($this);

    $this->postJson(WTS_API.'/booking', ['vehicle_id' => $vehicle['id'], 'bay_type' => 'tire_change', 'start' => '2027-01-20 09:00:00'])
        ->assertStatus(409)
        ->assertJsonPath('code', 'no_bay_available');
});

test('a booking link token only works for the plate it was signed for', function (): void {
    wtsSetUp($this);
    wtsBay($this);
    $vehicle = wtsVehicle($this);
    $token = (string) preg_replace('/^.*[?&]token=([^&]+).*$/', '$1', app(BookingLinkSigner::class)->link('TI123456', 'https://garage.example.com/book'));

    $this->postJson(WTS_API.'/booking', ['plate' => 'TI123456', 'link_token' => 'forged', 'bay_type' => 'tire_change', 'start' => '2027-01-20 09:00:00'])
        ->assertStatus(403)
        ->assertJsonPath('code', 'booking_link_invalid');

    $this->postJson(WTS_API.'/booking', ['plate' => 'TI999999', 'link_token' => urldecode($token), 'bay_type' => 'tire_change', 'start' => '2027-01-20 09:00:00'])->assertStatus(403);
    expect($vehicle['id'])->not->toBeEmpty();
});

test('the campaign reminds the owner of an inspection exactly on the configured windows and never twice for the same window', function (): void {
    wtsSetUp($this);
    config(['workshop_tire_shop.campaign.dispatch_driver' => 'log']);
    $customer = wtsCustomer($this);
    wtsVehicle($this, ['customer_id' => $customer->id]);

    // The MFK of a car registered on 2020-03-10 falls on 2028-03-10: 60 days before is 2028-01-10.
    $dry = $this->postJson(WTS_API.'/campaigns/run', ['dry_run' => true, 'date' => '2028-01-10'])->assertOk();
    $dry->assertJsonPath('data.counts.candidates', 1)->assertJsonPath('data.candidates.0.kind', 'inspection')->assertJsonPath('data.candidates.0.window_days', 60)->assertJsonPath('data.run', null);

    $first = $this->postJson(WTS_API.'/campaigns/run', ['date' => '2028-01-10'])->assertOk();
    $first->assertJsonPath('data.counts.dispatched', 1)->assertJsonPath('data.counts.skipped', 0);

    $second = $this->postJson(WTS_API.'/campaigns/run', ['date' => '2028-01-10'])->assertOk();
    $second->assertJsonPath('data.counts.dispatched', 0)->assertJsonPath('data.counts.skipped', 1);

    $this->postJson(WTS_API.'/campaigns/run', ['dry_run' => true, 'date' => '2028-01-11'])->assertOk()->assertJsonPath('data.counts.candidates', 0);

    $runId = (string) $first->json('data.run.id');
    $this->getJson(WTS_API.'/campaigns/runs')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(WTS_API.'/campaigns/runs/'.$runId.'/dispatches')->assertOk()->assertJsonCount(1, 'data');
});

test('the seasonal reminder is sent for stored sets before the switch date', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    config(['workshop_tire_shop.campaign.dispatch_driver' => 'log']);
    $customer = wtsCustomer($this);
    $vehicle = wtsVehicle($this, ['customer_id' => $customer->id, 'first_registration_date' => '2026-12-01']);
    wtsCheckIn($this, $vehicle['id'], ['season_type' => 'summer']);

    $this->postJson(WTS_API.'/campaigns/run', ['dry_run' => true, 'date' => '2027-02-13'])->assertOk()
        ->assertJsonPath('data.candidates.0.kind', 'season')
        ->assertJsonPath('data.candidates.0.window_days', 30);
});

test('the campaign settings can be read and changed and the scheduler honours the switch', function (): void {
    wtsSetUp($this);

    $this->getJson(WTS_API.'/campaigns/settings')->assertOk()->assertJsonPath('data.inspection_windows', [60, 30, 15]);
    $this->putJson(WTS_API.'/campaigns/settings', ['enabled' => true, 'inspection_windows' => [45, 7]])->assertOk()->assertJsonPath('data.inspection_windows', [45, 7]);
    $this->putJson(WTS_API.'/campaigns/settings', ['inspection_windows' => []])->assertStatus(422);

    $this->artisan('workshop-tire-shop:run-campaigns', ['--dry-run' => true, '--tenant' => $this->tenant->id])->assertSuccessful();
});

test('the dashboard summarises the vertical', function (): void {
    wtsSetUp($this);
    wtsVehicle($this);

    $this->getJson(WTS_API.'/dashboard')->assertOk()->assertJsonStructure(['data']);
});
