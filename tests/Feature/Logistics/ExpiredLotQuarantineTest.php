<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\Inventory\DTOs\StockReservationDTO;
use Modules\Inventory\Jobs\CheckExpiringLotsAlertJob;
use Modules\Inventory\Jobs\QuarantineExpiredLotsJob;
use Modules\Inventory\Models\StockMovement;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockReservation;
use Modules\Inventory\Models\WarehouseZone;
use Modules\Inventory\Notifications\LotExpiryAlertNotification;
use Modules\Inventory\Services\ExpiredLotQuarantineService;
use Modules\Inventory\Services\ExpiringLotAlertService;
use Modules\Inventory\Services\StockReservationService;

require_once __DIR__.'/fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse();
    $this->sweep = app(ExpiredLotQuarantineService::class);
});

test('the sweep moves the stock of an expired lot to the scrap area and marks the lot expired', function (): void {
    $item = logisticsItem();
    $expired = logisticsLot($item, ['expiration_date' => now()->subDays(2)]);
    $fresh = logisticsLot($item, ['expiration_date' => now()->addDays(100)]);
    $expiredQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '7', $expired);
    $freshQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '3', $fresh);

    $summary = $this->sweep->sweepCurrentTenant(CarbonImmutable::today());

    $expired->refresh();
    $scrap = $expired->quarantine_location_id;
    $movement = StockMovement::query()->where('movement_type', 'expired_auto_quarantine')->firstOrFail();

    expect($summary['lots'])->toBe(1)
        ->and($summary['quantity_moved'])->toBe('7.0000')
        ->and($expired->compliance_status)->toBe('expired')
        ->and($expired->is_quarantined)->toBeTrue()
        ->and($expired->quarantined_at)->not->toBeNull()
        ->and((string) $expiredQuant->fresh()->quantity_on_hand)->toBe('0.0000')
        ->and((float) $movement->quantity)->toBe(7.0)
        ->and((string) StockQuant::query()->where('warehouse_bin_id', $scrap)->where('lot_id', $expired->id)->value('quantity_on_hand'))->toBe('7.0000')
        ->and((string) $freshQuant->fresh()->quantity_on_hand)->toBe('3.0000')
        ->and($fresh->fresh()->compliance_status)->toBe('released');
});

test('the sweep creates the scrap location when the warehouse has none and reuses it afterwards', function (): void {
    $item = logisticsItem();
    $first = logisticsLot($item, ['expiration_date' => now()->subDay()]);
    $second = logisticsLot($item, ['expiration_date' => now()->subDays(5)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '1', $first);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '1', $second);

    $this->sweep->sweepCurrentTenant(CarbonImmutable::today());

    expect($first->fresh()->quarantine_location_id)->not->toBeNull()
        ->and($first->fresh()->quarantine_location_id)->toBe($second->fresh()->quarantine_location_id)
        ->and(WarehouseZone::query()->where('warehouse_id', $this->warehouse->id)->where('zone_type', 'scrap_expired')->count())->toBe(1);
});

test('the sweep releases the unpicked reservations and pending pick stops of the lot', function (): void {
    $item = logisticsItem();
    $lot = logisticsLot($item, ['expiration_date' => now()->addDays(3)]);
    $quant = logisticsQuant(logisticsBin($this->warehouse), $item, '10', $lot);
    $reservation = app(StockReservationService::class)->allocate(new StockReservationDTO($item->id, $this->warehouse->id, 'sales_orders', (string) Str::uuid7(), 4.0, lotId: $lot->id));

    expect((string) $quant->fresh()->quantity_reserved)->toBe('4.0000');

    $summary = $this->sweep->sweepCurrentTenant(CarbonImmutable::today()->addDays(10));

    expect($summary['reservations_released'])->toBe(1)
        ->and($summary['quantity_moved'])->toBe('10.0000')
        ->and(StockReservation::query()->findOrFail($reservation->id)->status)->toBe('released')
        ->and((string) $quant->fresh()->quantity_reserved)->toBe('0.0000')
        ->and((string) $quant->fresh()->quantity_on_hand)->toBe('0.0000');
});

test('running the sweep again finds nothing left to do', function (): void {
    $item = logisticsItem();
    $lot = logisticsLot($item, ['expiration_date' => now()->subDay()]);
    logisticsQuant(logisticsBin($this->warehouse), $item, '2', $lot);

    $this->sweep->sweepCurrentTenant(CarbonImmutable::today());
    $again = $this->sweep->sweepCurrentTenant(CarbonImmutable::today());

    expect($again['lots'])->toBe(0)
        ->and(StockMovement::query()->where('movement_type', 'expired_auto_quarantine')->count())->toBe(1);
});

test('a best-before item is swept on its best-before date and an expiry item is not', function (): void {
    $bestBeforeItem = logisticsItem(['expiry_basis' => 'best_before_date']);
    $expiryItem = logisticsItem(['expiry_basis' => 'expiry_date']);
    $bb = logisticsLot($bestBeforeItem, ['best_before_date' => now()->subDay(), 'expiration_date' => now()->addDays(30)]);
    $ex = logisticsLot($expiryItem, ['best_before_date' => now()->subDay(), 'expiration_date' => now()->addDays(30)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $bestBeforeItem, '2', $bb);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $expiryItem, '2', $ex);

    $this->sweep->sweepCurrentTenant(CarbonImmutable::today());

    expect($bb->fresh()->compliance_status)->toBe('expired')
        ->and($ex->fresh()->compliance_status)->toBe('released');
});

test('blocked and recalled lots keep their status', function (): void {
    $item = logisticsItem();
    $blocked = logisticsLot($item, ['expiration_date' => now()->subDay(), 'compliance_status' => 'blocked']);
    $recalled = logisticsLot($item, ['expiration_date' => now()->subDay(), 'compliance_status' => 'recalled']);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '2', $blocked);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '2', $recalled);

    $summary = $this->sweep->sweepCurrentTenant(CarbonImmutable::today());

    expect($summary['lots'])->toBe(0)
        ->and($blocked->fresh()->compliance_status)->toBe('blocked')
        ->and($recalled->fresh()->compliance_status)->toBe('recalled');
});

test('the manual trigger runs the sweep for the active tenant', function (): void {
    $item = logisticsItem();
    $lot = logisticsLot($item, ['expiration_date' => now()->subDay()]);
    logisticsQuant(logisticsBin($this->warehouse), $item, '6', $lot);

    $this->postJson('/api/v1/inventory/shelf-life/run-quarantine-check')
        ->assertOk()
        ->assertJsonPath('lots', 1)
        ->assertJsonPath('quantity_moved', '6.0000');
});

test('the nightly job sweeps its tenant only', function (): void {
    $item = logisticsItem();
    $lot = logisticsLot($item, ['expiration_date' => now()->subDay()]);
    logisticsQuant(logisticsBin($this->warehouse), $item, '2', $lot);

    (new QuarantineExpiredLotsJob((string) $this->tenant->id))->handle($this->sweep);

    expect($lot->fresh()->compliance_status)->toBe('expired');
});

test('lots entering an alert stage notify the warehouse managers once per stage', function (): void {
    Notification::fake();
    $item = logisticsItem(['alert_lead_days' => 14]);
    $yellow = logisticsLot($item, ['expiration_date' => now()->addDays(60)]);
    $green = logisticsLot($item, ['expiration_date' => now()->addDays(300)]);
    $removal = logisticsLot($item, ['expiration_date' => now()->addDays(100), 'removal_alert_date' => now()->subDay()]);
    $red = logisticsLot($item, ['expiration_date' => now()->addDays(10)]);
    foreach ([$yellow, $green, $removal, $red] as $index => $lot) {
        logisticsQuant(logisticsBin($this->warehouse, bin: 'B'.$index), $item, '2', $lot);
    }

    (new CheckExpiringLotsAlertJob((string) $this->tenant->id))->handle(app(ExpiringLotAlertService::class));

    Notification::assertSentTo($this->user, LotExpiryAlertNotification::class, function (LotExpiryAlertNotification $notification): bool {
        $stages = collect($notification->entries)->pluck('stage', 'lot_number')->all();

        return count($stages) === 3 && collect($stages)->sort()->values()->all() === ['red', 'removal', 'yellow'];
    });
    expect($yellow->fresh()->last_alert_stage)->toBe('yellow')
        ->and($removal->fresh()->last_alert_stage)->toBe('removal')
        ->and($red->fresh()->last_alert_stage)->toBe('red')
        ->and($green->fresh()->last_alert_stage)->toBeNull();

    Notification::fake();
    (new CheckExpiringLotsAlertJob((string) $this->tenant->id))->handle(app(ExpiringLotAlertService::class));
    Notification::assertNothingSent();

    (new CheckExpiringLotsAlertJob((string) $this->tenant->id, now()->addDays(40)->toDateString()))->handle(app(ExpiringLotAlertService::class));
    Notification::assertSentTo($this->user, LotExpiryAlertNotification::class);
    expect($yellow->fresh()->last_alert_stage)->toBe('red');
});

test('a lot that already passed an alert stage is not announced for a lower one', function (): void {
    Notification::fake();
    $item = logisticsItem();
    $lot = logisticsLot($item, ['expiration_date' => now()->addDays(10), 'last_alert_stage' => 'red']);
    logisticsQuant(logisticsBin($this->warehouse), $item, '2', $lot);

    app(ExpiringLotAlertService::class)->run((string) $this->tenant->id);

    Notification::assertNothingSent();
});
