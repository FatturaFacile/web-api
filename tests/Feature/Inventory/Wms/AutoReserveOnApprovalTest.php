<?php

declare(strict_types=1);

use App\Models\SalesOrder;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Queue\ShouldQueueAfterCommit;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Str;
use Modules\Inventory\Listeners\ReserveStockOnSalesOrderApprovedListener;
use Modules\Inventory\Models\CustomerShelfLifeRule;
use Modules\Inventory\Models\SalesOrderAutoReservation;
use Modules\Inventory\Models\StockReservation;
use Modules\Invoicing\Events\SalesOrderApprovedEvent;

require_once __DIR__.'/wms_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse(['is_primary' => true]);
    $this->storage = logisticsBin($this->warehouse, bin: 'B1');
});

function approvedEvent(SalesOrder $order, ?string $tenantId = null): SalesOrderApprovedEvent
{
    return new SalesOrderApprovedEvent(
        salesOrderId: (string) $order->id,
        approvedBy: (string) Str::uuid(),
        tenantId: $tenantId ?? (string) $order->tenant_id,
        companyId: $tenantId ?? (string) $order->tenant_id,
    );
}

test('the approval of a sales order is wired to a queued after-commit reservation listener', function (): void {
    expect(ReserveStockOnSalesOrderApprovedListener::class)->toImplement(ShouldQueueAfterCommit::class);

    $listeners = collect(Event::getRawListeners()[SalesOrderApprovedEvent::class] ?? []);
    expect($listeners->contains(ReserveStockOnSalesOrderApprovedListener::class))->toBeTrue();
});

test('an approved order reserves everything the primary warehouse has and marks the order reserved', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('AUTO-1');
    wmsReceive($this->storage, $item, '10');
    $order = wmsSalesOrder([[$product, '4']], 'approved');

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($order));

    $record = SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->sole();
    expect($record->status)->toBe('reserved')
        ->and($record->warehouse_id)->toBe($this->warehouse->id)
        ->and($record->short_lines)->toBe(0)
        ->and($record->lines[0]['reserved'])->toBe('4.0000')
        ->and(SalesOrder::query()->findOrFail($order->id)->inventory_status)->toBe('reserved')
        ->and((float) StockReservation::query()->where('reserved_for_id', $order->items()->sole()->id)->sum('quantity_reserved'))->toBe(4.0);
});

test('partial availability reserves what exists and records the shortfall without failing', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('AUTO-2');
    wmsReceive($this->storage, $item, '3');
    $order = wmsSalesOrder([[$product, '5']], 'approved');

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($order));

    $record = SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->sole();
    expect($record->status)->toBe('partial')
        ->and($record->short_lines)->toBe(1)
        ->and((float) $record->short_quantity)->toBe(2.0)
        ->and($record->lines[0]['short'])->toBe('2.0000')
        ->and(SalesOrder::query()->findOrFail($order->id)->inventory_status)->toBe('partially_reserved')
        ->and(SalesOrder::query()->findOrFail($order->id)->status)->toBe('approved');

    $this->getJson('/api/v1/inventory/sales-order-auto-reservations?status=partial')
        ->assertOk()
        ->assertJsonPath('data.0.sales_order_id', $order->id)
        ->assertJsonPath('data.0.short_quantity', '2.0000');
});

test('no stock at all records none and an order without stock lines records not_required', function (): void {
    ['product' => $product] = wmsProduct('AUTO-3');
    $empty = wmsSalesOrder([[$product, '2']], 'approved');
    $noStockLines = wmsSalesOrder([], 'approved');

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($empty));
    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($noStockLines));

    expect(SalesOrderAutoReservation::query()->where('sales_order_id', $empty->id)->value('status'))->toBe('none')
        ->and(SalesOrder::query()->findOrFail($empty->id)->inventory_status)->toBe('not_reserved')
        ->and(SalesOrderAutoReservation::query()->where('sales_order_id', $noStockLines->id)->value('status'))->toBe('not_required');
});

test('a redelivered event does nothing the second time', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('AUTO-4');
    wmsReceive($this->storage, $item, '10');
    $order = wmsSalesOrder([[$product, '4']], 'approved');
    $event = approvedEvent($order);

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle($event);
    app(ReserveStockOnSalesOrderApprovedListener::class)->handle($event);

    expect(SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->count())->toBe(1)
        ->and(SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->value('attempts'))->toBe(1)
        ->and((float) StockReservation::query()->where('reserved_for_id', $order->items()->sole()->id)->sum('quantity_reserved'))->toBe(4.0);
});

test('the minimum shelf life of the customer keeps short-dated lots out of the automatic reservation', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('AUTO-5');
    $item->update(['shelf_life_tracking_mode' => 'fefo']);
    $short = logisticsLot($item, ['expiration_date' => now()->addDays(10)]);
    $long = logisticsLot($item, ['expiration_date' => now()->addDays(200)]);
    wmsReceive($this->storage, $item, '5', $short->id);
    wmsReceive($this->storage, $item, '5', $long->id);
    $order = wmsSalesOrder([[$product, '8']], 'approved');
    CustomerShelfLifeRule::create(['customer_id' => $order->contact_id, 'min_residual_days' => 30, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'shipment_date']);

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($order));

    $record = SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->sole();
    expect($record->status)->toBe('partial')
        ->and($record->lines[0]['reserved'])->toBe('5.0000')
        ->and($record->lines[0]['short'])->toBe('3.0000');
});

test('an order that left the reservable statuses before the listener ran is skipped', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('AUTO-6');
    wmsReceive($this->storage, $item, '5');
    $order = wmsSalesOrder([[$product, '2']], 'cancelled');

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($order));

    expect(SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->value('status'))->toBe('skipped')
        ->and(StockReservation::query()->count())->toBe(0);
});

test('without a warehouse the outcome is recorded and the approval is left alone', function (): void {
    $this->warehouse->update(['is_active' => false]);
    ['product' => $product] = wmsProduct('AUTO-7');
    $order = wmsSalesOrder([[$product, '2']], 'approved');

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($order));

    expect(SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->value('status'))->toBe('no_warehouse');
});

test('the reservation can be switched off by configuration', function (): void {
    config(['inventory.auto_reserve_on_approval' => false]);
    ['product' => $product, 'item' => $item] = wmsProduct('AUTO-8');
    wmsReceive($this->storage, $item, '5');
    $order = wmsSalesOrder([[$product, '2']], 'approved');

    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($order));

    expect(SalesOrderAutoReservation::query()->count())->toBe(0);
});

test('the listener works inside the tenant of the event and never reserves for another company', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('AUTO-9');
    wmsReceive($this->storage, $item, '5');
    $order = wmsSalesOrder([[$product, '2']], 'approved');
    $ownerTenant = app(TenantContext::class)->getTenant();

    // The order belongs to the first company, the event claims another one: the order is invisible there.
    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    app(ReserveStockOnSalesOrderApprovedListener::class)->handle(approvedEvent($order, (string) $other->id));
    app(TenantContext::class)->setTenant($ownerTenant);

    expect(SalesOrderAutoReservation::withoutGlobalScopes()->where('tenant_id', $other->id)->value('status'))->toBe('skipped')
        ->and(SalesOrderAutoReservation::query()->where('sales_order_id', $order->id)->count())->toBe(0)
        ->and(StockReservation::query()->count())->toBe(0);
});
