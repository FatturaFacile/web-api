<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\WarehouseLocationService;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierRatingService;
use Modules\SupplierMaster\Models\RatingSettings;
use Modules\SupplierMaster\Services\VendorRatingCalculator;

require_once __DIR__.'/../Procurement/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = procTenant('Entrata Alfa');
    $this->otherTenant = procTenant('Entrata Beta');
    $this->buyer = procMember($this->tenant, 'admin');
    $this->receiver = procMember($this->tenant, 'procurement_manager');
    procActAs($this->buyer, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An approved purchase order (created by the buyer) for the catalogue entry; returns the order id.
 */
function grvOrder(string $supplierId, string $catalogId, string $quantity, string $price = '2.50'): string
{
    $order = procOrder($supplierId, [['quantity_ordered' => $quantity, 'unit_price' => $price, 'supplier_catalog_id' => $catalogId, 'tax_rate' => '22']]);
    test()->postJson("/api/v1/procurement/purchase-orders/{$order}/submit-approval")->assertOk()->assertJsonPath('status', 'approved');

    return $order;
}

/**
 * Quantity on hand of the item in the bins of a zone type.
 */
function grvOnHand(StockItem $item, string $zoneType): string
{
    $value = DB::table('stock_quants as q')
        ->join('warehouse_bins as b', 'b.id', '=', 'q.warehouse_bin_id')
        ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
        ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
        ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
        ->where('q.stock_item_id', $item->id)->where('z.zone_type', $zoneType)->whereNull('q.deleted_at')
        ->sum('q.quantity_on_hand');

    return number_format((float) $value, 4, '.', '');
}

function grvLineId(string $orderId, int $index = 0): string
{
    return (string) PurchaseOrder::find($orderId)->lines()->get()->values()->get($index)->id;
}

/**
 * The body of a goods receipt draft with one line.
 *
 * @param  array<string, mixed>  $line
 * @param  array<string, mixed>  $header
 * @return array<string, mixed>
 */
function grvPayload(string $orderId, Warehouse $warehouse, string $quantity, array $line = [], array $header = []): array
{
    return [
        'purchase_order_id' => $orderId,
        'warehouse_id' => (string) $warehouse->id,
        'supplier_ddt_number' => 'DDT-'.strtoupper(Str::random(5)),
        'supplier_ddt_date' => now()->subDay()->toDateString(),
        'physical_arrival_date' => now()->toDateString(),
        'carrier_name' => 'BRT',
        'package_count' => 2,
        'package_condition' => 'intact',
        'lines' => [['purchase_order_line_id' => grvLineId($orderId), 'received_quantity' => $quantity, ...$line]],
        ...$header,
    ];
}

/**
 * The tenant default tolerance, set by the buyer.
 */
function grvTolerance(string $over, string $under, string $mode): void
{
    test()->putJson('/api/v1/goods-receipts/tolerance-settings', [
        'scope_type' => 'tenant', 'over_delivery_tolerance_pct' => $over, 'under_delivery_tolerance_pct' => $under, 'enforcement_mode' => $mode,
    ])->assertOk();
}

/**
 * Creates a draft as the receiver; returns the id.
 *
 * @param  array<string, mixed>  $payload
 */
function grvDraft(array $payload): string
{
    return (string) test()->postJson('/api/v1/goods-receipts', $payload)->assertCreated()->json('data.id');
}

/**
 * A stocked item with its supplier, catalogue entry and order, the buyer signed in.
 *
 * @return array{supplier: string, item: StockItem, warehouse: Warehouse, catalog: string}
 */
function grvStocked(string $sku, string $tracking = 'none'): array
{
    $tenant = app(TenantContext::class)->getTenant();
    $supplier = procSupplier('Fornitore '.$sku);
    ['item' => $item, 'warehouse' => $warehouse, 'catalog_id' => $catalog] = procStockedCatalog($tenant, $supplier, $sku, $tracking);

    return ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog];
}

test('partial receipts accumulate on the order and move it to partially received and received', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-PART');
    $order = grvOrder($supplier, $catalog, '10');

    procActAs($this->receiver, $this->tenant);
    $first = grvDraft(grvPayload($order, $warehouse, '4'));
    $this->getJson("/api/v1/goods-receipts/{$first}")->assertOk()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.receipt_number', 'EM-'.now()->year.'-0001')
        ->assertJsonPath('data.lines.0.ordered_quantity', '10.0000')
        ->assertJsonPath('data.lines.0.previously_received_quantity', '0.0000')
        ->assertJsonPath('data.lines.0.remaining_quantity', '6.0000')
        ->assertJsonPath('data.abilities.post', true);

    $this->postJson("/api/v1/goods-receipts/{$first}/post")->assertOk()->assertJsonPath('data.status', 'posted');
    expect(PurchaseOrder::find($order)->status)->toBe('partially_received')
        ->and(grvOnHand($item, 'receiving'))->toBe('4.0000')
        ->and(PurchaseOrder::find($order)->lines()->sole()->quantity_received)->toBe('4.0000');

    $second = grvDraft(grvPayload($order, $warehouse, '6', ['is_final_delivery' => true]));
    $this->getJson("/api/v1/goods-receipts/{$second}")->assertOk()
        ->assertJsonPath('data.receipt_number', 'EM-'.now()->year.'-0002')
        ->assertJsonPath('data.lines.0.previously_received_quantity', '4.0000')
        ->assertJsonPath('data.lines.0.remaining_quantity', '0.0000');
    $this->postJson("/api/v1/goods-receipts/{$second}/post")->assertOk()->assertJsonPath('data.status', 'posted');

    expect(PurchaseOrder::find($order)->status)->toBe('received')
        ->and(grvOnHand($item, 'receiving'))->toBe('10.0000')
        ->and(PurchaseReceipt::query()->count())->toBe(2);

    // A received order takes no more goods.
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '1'))->assertStatus(409)->assertJsonPath('code', 'po_not_receivable');
});

test('the creator of the order cannot post the receipt and a draft needs notes for damaged packages', function (): void {
    ['supplier' => $supplier, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-SOD');
    $order = grvOrder($supplier, $catalog, '5');

    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '5', [], ['package_condition' => 'damaged']))
        ->assertUnprocessable()->assertJsonValidationErrors('package_condition_notes');

    $draft = grvDraft(grvPayload($order, $warehouse, '5', [], ['package_condition' => 'wet', 'package_condition_notes' => 'Colli bagnati dalla pioggia']));
    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()->assertJsonPath('data.package_condition', 'wet')->assertJsonPath('data.abilities.post', false);
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertForbidden();
});

test('a draft can be changed and deleted, a posted receipt cannot', function (): void {
    ['supplier' => $supplier, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-EDIT');
    $order = grvOrder($supplier, $catalog, '10');

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '3'));

    $this->putJson("/api/v1/goods-receipts/{$draft}", grvPayload($order, $warehouse, '7', [], ['carrier_name' => 'DHL']))->assertOk()
        ->assertJsonPath('data.lines.0.received_quantity', '7.0000')->assertJsonPath('data.carrier_name', 'DHL')->assertJsonPath('data.lines_count', 1);

    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk();
    $this->putJson("/api/v1/goods-receipts/{$draft}", grvPayload($order, $warehouse, '2'))->assertForbidden();
    $this->deleteJson("/api/v1/goods-receipts/{$draft}")->assertForbidden();

    $other = grvDraft(grvPayload($order, $warehouse, '1'));
    $this->deleteJson("/api/v1/goods-receipts/{$other}")->assertOk();
    $this->getJson("/api/v1/goods-receipts/{$other}")->assertNotFound();

    // The rejected quantity cannot exceed the received one and a line of another order is refused.
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '2', ['rejected_quantity' => '3']))->assertUnprocessable()->assertJsonPath('code', 'quantity_invalid');
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '2', ['purchase_order_line_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonPath('code', 'line_not_in_order');
});

test('an over delivery in warn mode is posted with a structured warning', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-WARN');
    $order = grvOrder($supplier, $catalog, '10');
    grvTolerance('5', '0', 'warn');

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '12'));
    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()
        ->assertJsonPath('data.lines.0.tolerance_status', 'over_tolerance_warning')
        ->assertJsonPath('data.lines.0.variance_pct', '20.0000')
        ->assertJsonPath('data.tolerance_warnings.0.status', 'over_tolerance_warning')
        ->assertJsonPath('data.tolerance_warnings.0.allowed_pct', '5.00');

    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted');
    // The accepted quantity reaches the ordered one: the order line closes.
    expect(grvOnHand($item, 'receiving'))->toBe('12.0000')->and(PurchaseOrder::find($order)->status)->toBe('received');
});

test('an over delivery in buyer approval mode is held until a buyer authorises it', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-BLOCK');
    $order = grvOrder($supplier, $catalog, '10');
    grvTolerance('5', '0', 'block_require_buyer_approval');

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '12'));

    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()
        ->assertJsonPath('data.status', 'pending_tolerance_approval')
        ->assertJsonPath('data.lines.0.tolerance_status', 'over_tolerance_blocked');
    expect(grvOnHand($item, 'receiving'))->toBe('0.0000')->and(PurchaseOrder::find($order)->status)->toBe('approved');

    // The creator of the receipt does not authorise it, and a justification is mandatory.
    $this->postJson("/api/v1/goods-receipts/{$draft}/approve-tolerance", ['notes' => 'Ok'])->assertForbidden();
    procActAs($this->buyer, $this->tenant);
    $this->postJson("/api/v1/goods-receipts/{$draft}/approve-tolerance", [])->assertUnprocessable()->assertJsonValidationErrors('notes');

    $this->postJson("/api/v1/goods-receipts/{$draft}/approve-tolerance", ['notes' => 'Il fornitore ha consegnato un bancale intero, accettato.'])->assertOk()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.tolerance_decision', 'approved')
        ->assertJsonPath('data.tolerance_approved_by_name', 'admin')
        ->assertJsonPath('data.tolerance_approval_notes', 'Il fornitore ha consegnato un bancale intero, accettato.')
        ->assertJsonPath('data.lines.0.tolerance_status', 'approved_override');
    // Approving twice is refused: the receipt no longer waits.
    $this->postJson("/api/v1/goods-receipts/{$draft}/approve-tolerance", ['notes' => 'Ancora'])->assertForbidden();

    procActAs($this->receiver, $this->tenant);
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted');
    expect(grvOnHand($item, 'receiving'))->toBe('12.0000');
});

test('a buyer can refuse the delivery: the receiver corrects the quantity and posts', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-REJ');
    $order = grvOrder($supplier, $catalog, '10');
    grvTolerance('0', '0', 'block_require_buyer_approval');

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '14'));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'pending_tolerance_approval');

    procActAs($this->buyer, $this->tenant);
    $this->postJson("/api/v1/goods-receipts/{$draft}/reject-tolerance", ['notes' => 'Restituire il surplus al corriere.'])->assertOk()
        ->assertJsonPath('data.status', 'draft')->assertJsonPath('data.tolerance_decision', 'rejected')
        ->assertJsonPath('data.tolerance_rejection_notes', 'Restituire il surplus al corriere.');

    procActAs($this->receiver, $this->tenant);
    $this->putJson("/api/v1/goods-receipts/{$draft}", grvPayload($order, $warehouse, '10'))->assertOk()->assertJsonPath('data.tolerance_decision', null)->assertJsonPath('data.status', 'draft');
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted');
    expect(grvOnHand($item, 'receiving'))->toBe('10.0000');
});

test('a short final delivery is held by the under delivery tolerance and a held receipt can be cancelled', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-UNDER');
    $order = grvOrder($supplier, $catalog, '10');
    grvTolerance('0', '5', 'block_require_buyer_approval');

    procActAs($this->receiver, $this->tenant);
    // A partial delivery is not short: the rest is still to come.
    $partial = grvDraft(grvPayload($order, $warehouse, '8'));
    $this->postJson("/api/v1/goods-receipts/{$partial}/post")->assertOk()->assertJsonPath('data.status', 'posted');

    $final = grvDraft(grvPayload($order, $warehouse, '1', ['is_final_delivery' => true]));
    $this->postJson("/api/v1/goods-receipts/{$final}/post")->assertOk()
        ->assertJsonPath('data.status', 'pending_tolerance_approval')
        ->assertJsonPath('data.lines.0.tolerance_status', 'under_tolerance_blocked')
        ->assertJsonPath('data.tolerance_warnings.0.variance_pct', '-10.00');

    $this->postJson("/api/v1/goods-receipts/{$final}/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->postJson("/api/v1/goods-receipts/{$final}/post")->assertStatus(403);
    expect(grvOnHand($item, 'receiving'))->toBe('8.0000')->and(PurchaseOrder::find($order)->status)->toBe('partially_received');
});

test('a lot tracked item needs a lot whose quantities reconcile with the accepted quantity', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-LOT', 'lot');
    $order = grvOrder($supplier, $catalog, '10');

    procActAs($this->receiver, $this->tenant);
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '10'))->assertUnprocessable()->assertJsonPath('code', 'lot_required');
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '10', ['tracking' => [['quantity' => '9']]]))->assertUnprocessable()->assertJsonPath('code', 'lot_required');
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '10', ['tracking' => [['lot_number' => 'L1', 'quantity' => '9']]]))
        ->assertUnprocessable()->assertJsonPath('code', 'tracking_quantity_mismatch');

    // 2 rejected at the dock: the lots add up to the 8 accepted units, in two lots.
    $draft = grvDraft(grvPayload($order, $warehouse, '10', ['rejected_quantity' => '2', 'tracking' => [
        ['lot_number' => 'L1', 'quantity' => '5', 'expiration_date' => '2030-06-30'],
        ['lot_number' => 'L2', 'quantity' => '3', 'manufacturing_date' => '2026-01-15'],
    ]]));
    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()
        ->assertJsonPath('data.lines.0.tracking_requirements.lot_required', true)
        ->assertJsonCount(2, 'data.lines.0.tracking');

    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted');

    expect(grvOnHand($item, 'receiving'))->toBe('8.0000')
        ->and(StockLot::query()->where('stock_item_id', $item->id)->where('lot_number', 'L1')->first()->expiration_date->toDateString())->toBe('2030-06-30')
        ->and(StockLot::query()->where('stock_item_id', $item->id)->where('lot_number', 'L2')->first()->manufacturing_date->toDateString())->toBe('2026-01-15')
        ->and(PurchaseReceipt::query()->sole()->lines()->count())->toBe(2);

    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()->assertJsonPath('data.lines.0.accepted_quantity', '8.0000')->assertJsonPath('data.lines.0.rejected_quantity', '2.0000')
        ->assertJsonPath('data.lines.0.tracking.0.storage_location_code', 'B1');
});

test('a serial tracked item needs one unique serial number per unit', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-SER', 'serial');
    $order = grvOrder($supplier, $catalog, '3');

    procActAs($this->receiver, $this->tenant);
    $serials = static fn (array $numbers): array => array_map(static fn (string $serial): array => ['serial_number' => $serial, 'quantity' => '1'], $numbers);

    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '3'))->assertUnprocessable()->assertJsonPath('code', 'serial_required');
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '3', ['tracking' => $serials(['S1', 'S2', 'S2'])]))->assertUnprocessable()->assertJsonPath('code', 'serial_duplicate');
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '3', ['tracking' => $serials(['S1', 'S2'])]))->assertUnprocessable()->assertJsonPath('code', 'tracking_quantity_mismatch');
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '3', ['tracking' => [['serial_number' => 'S1', 'quantity' => '3']]]))->assertUnprocessable()->assertJsonPath('code', 'serial_quantity_must_be_one');

    $draft = grvDraft(grvPayload($order, $warehouse, '3', ['tracking' => $serials(['S1', 'S2', 'S3'])]));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted');
    expect(StockSerialNumber::query()->where('stock_item_id', $item->id)->count())->toBe(3);

    // A serial number already in stock is refused on the next receipt.
    procActAs($this->buyer, $this->tenant);
    $next = grvOrder($supplier, $catalog, '1');
    procActAs($this->receiver, $this->tenant);
    $this->postJson('/api/v1/goods-receipts', grvPayload($next, $warehouse, '1', ['tracking' => $serials(['S2'])]))->assertUnprocessable()->assertJsonPath('code', 'serial_duplicate');
});

test('an item with a shelf life needs the expiration date and the date reaches the stock lot', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-EXP', 'lot');
    $item->update(['shelf_life_days' => 365]);
    $order = grvOrder($supplier, $catalog, '6');

    procActAs($this->receiver, $this->tenant);
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '6', ['tracking' => [['lot_number' => 'E1', 'quantity' => '6']]]))->assertUnprocessable()->assertJsonPath('code', 'expiry_required');

    $draft = grvDraft(grvPayload($order, $warehouse, '6', ['tracking' => [['lot_number' => 'E1', 'quantity' => '6', 'expiration_date' => '2031-01-31']]]));
    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()->assertJsonPath('data.lines.0.tracking_requirements.expiry_required', true);
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk();

    expect(StockLot::query()->where('stock_item_id', $item->id)->where('lot_number', 'E1')->first()->expiration_date->toDateString())->toBe('2031-01-31');
});

test('a storage location must be a bin of the receiving warehouse and defaults to the receiving bin', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-LOC');
    $order = grvOrder($supplier, $catalog, '10');
    $bin = app(WarehouseLocationService::class)->addBin($warehouse, ['zone_code' => 'STO', 'zone_type' => 'storage', 'aisle_code' => 'A', 'rack_code' => 'R', 'bin_code' => 'S1', 'barcode' => 'STO-'.Str::random(8)]);

    $foreign = Warehouse::create(['tenant_id' => $this->tenant->id, 'code' => 'WH-'.Str::random(5), 'name' => 'Secondario', 'warehouse_type' => 'standard', 'is_active' => true]);
    $foreignBin = app(WarehouseLocationService::class)->addBin($foreign, ['zone_code' => 'STO', 'zone_type' => 'storage', 'aisle_code' => 'A', 'rack_code' => 'R', 'bin_code' => 'F1', 'barcode' => 'FOR-'.Str::random(8)]);

    procActAs($this->receiver, $this->tenant);
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '10', ['destination_location_id' => (string) $foreignBin->id]))->assertUnprocessable()->assertJsonPath('code', 'location_wrong_warehouse');

    $draft = grvDraft(grvPayload($order, $warehouse, '10', ['destination_location_id' => (string) $bin->id]));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk();
    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()->assertJsonPath('data.lines.0.destination_location_code', 'S1');
    expect(grvOnHand($item, 'storage'))->toBe('10.0000')->and(grvOnHand($item, 'receiving'))->toBe('0.0000');

    $this->getJson('/api/v1/goods-receipts/lookups/locations?warehouse_id='.$warehouse->id)->assertOk()->assertJsonFragment(['code' => 'S1', 'zone_type' => 'storage', 'is_quarantine' => false]);
    $this->getJson('/api/v1/goods-receipts/lookups/warehouses')->assertOk()->assertJsonFragment(['id' => (string) $warehouse->id]);
});

test('goods of an item with an incoming quality protocol go to quarantine until the inspection is resolved', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-QC');
    $order = grvOrder($supplier, $catalog, '10');
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'item', 'scope_id' => (string) $item->id, 'is_required' => true])->assertOk();

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '10'));
    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()
        ->assertJsonPath('data.has_quality_control', true)
        ->assertJsonPath('data.lines.0.requires_quality_control', true)
        ->assertJsonPath('data.lines.0.quality_status', 'pending_inspection')
        ->assertJsonPath('data.lines.0.quarantined_quantity', '10.0000')
        ->assertJsonPath('data.lines.0.accepted_quantity', '0.0000');

    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'in_quality_inspection');
    expect(grvOnHand($item, 'quarantine'))->toBe('10.0000')->and(grvOnHand($item, 'receiving'))->toBe('0.0000')
        ->and(PurchaseReceipt::query()->sole()->inspection_required)->toBeTrue();

    $detail = $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()
        ->assertJsonPath('data.lines.0.destination_location_code', 'QA')
        ->assertJsonPath('data.abilities.resolve_quality', true);
    $lineId = (string) $detail->json('data.lines.0.id');

    $this->postJson("/api/v1/goods-receipts/{$draft}/lines/{$lineId}/quality-resolution", ['outcome' => 'approve'])->assertOk()
        ->assertJsonPath('data.status', 'posted')
        ->assertJsonPath('data.lines.0.quality_status', 'passed')
        ->assertJsonPath('data.lines.0.accepted_quantity', '10.0000')
        ->assertJsonPath('data.lines.0.quarantined_quantity', '0.0000');
    expect(grvOnHand($item, 'receiving'))->toBe('10.0000')->and(grvOnHand($item, 'quarantine'))->toBe('0.0000');

    $this->postJson("/api/v1/goods-receipts/{$draft}/lines/{$lineId}/quality-resolution", ['outcome' => 'approve'])->assertStatus(403);
});

test('a downgrade moves the released quantity to the chosen location and flags the rest for return', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-DOWN');
    $order = grvOrder($supplier, $catalog, '10');
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'item', 'scope_id' => (string) $item->id, 'is_required' => true])->assertOk();
    $bin = app(WarehouseLocationService::class)->addBin($warehouse, ['zone_code' => 'DWN', 'zone_type' => 'storage', 'aisle_code' => 'A', 'rack_code' => 'R', 'bin_code' => 'D1', 'barcode' => 'DWN-'.Str::random(8)]);

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '10'));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk();
    $lineId = (string) $this->getJson("/api/v1/goods-receipts/{$draft}")->json('data.lines.0.id');

    $this->postJson("/api/v1/goods-receipts/{$draft}/lines/{$lineId}/quality-resolution", ['outcome' => 'downgrade', 'quantity' => '6'])->assertUnprocessable()->assertJsonPath('code', 'destination_required_for_downgrade');
    $this->postJson("/api/v1/goods-receipts/{$draft}/lines/{$lineId}/quality-resolution", ['outcome' => 'approve', 'quantity' => '11'])->assertUnprocessable()->assertJsonPath('code', 'resolution_quantity_invalid');

    $this->postJson("/api/v1/goods-receipts/{$draft}/lines/{$lineId}/quality-resolution", ['outcome' => 'downgrade', 'quantity' => '6', 'destination_location_id' => (string) $bin->id, 'notes' => 'Graffi sul contenitore'])->assertOk()
        ->assertJsonPath('data.status', 'posted')
        ->assertJsonPath('data.lines.0.quality_status', 'downgraded')
        ->assertJsonPath('data.lines.0.accepted_quantity', '6.0000')
        ->assertJsonPath('data.lines.0.rejected_quantity', '4.0000')
        ->assertJsonPath('data.lines.0.destination_location_code', 'D1');

    expect(grvOnHand($item, 'storage'))->toBe('6.0000')->and(grvOnHand($item, 'quarantine'))->toBe('4.0000')->and(grvOnHand($item, 'receiving'))->toBe('0.0000');
});

test('a rejection keeps the goods in quarantine and flags them for the supplier return', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-RET');
    $order = grvOrder($supplier, $catalog, '10');
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'supplier', 'scope_id' => $supplier, 'is_required' => true])->assertOk();

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '10'));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'in_quality_inspection');
    $lineId = (string) $this->getJson("/api/v1/goods-receipts/{$draft}")->json('data.lines.0.id');

    $this->postJson("/api/v1/goods-receipts/{$draft}/lines/{$lineId}/quality-resolution", ['outcome' => 'reject_return', 'notes' => 'Non conforme al disegno'])->assertOk()
        ->assertJsonPath('data.status', 'posted')
        ->assertJsonPath('data.lines.0.quality_status', 'rejected_to_return')
        ->assertJsonPath('data.lines.0.rejected_quantity', '10.0000')
        ->assertJsonPath('data.lines.0.accepted_quantity', '0.0000')
        ->assertJsonPath('data.lines.0.quality_resolution_notes', 'Non conforme al disegno');

    expect(grvOnHand($item, 'quarantine'))->toBe('10.0000')->and(grvOnHand($item, 'receiving'))->toBe('0.0000');
});

test('a receipt with a quarantined and a free line posts two procurement receipts and waits for the inspection of the first only', function (): void {
    $tenant = $this->tenant;
    $supplier = procSupplier('Fornitore Misto');
    ['item' => $itemA, 'warehouse' => $warehouse, 'catalog_id' => $catalogA] = procStockedCatalog($tenant, $supplier, 'GR-MIX-A');
    ['item' => $itemB, 'catalog_id' => $catalogB] = procStockedCatalog($tenant, $supplier, 'GR-MIX-B');
    $order = procOrder($supplier, [
        ['quantity_ordered' => '5', 'unit_price' => '1.00', 'supplier_catalog_id' => $catalogA, 'tax_rate' => '22'],
        ['quantity_ordered' => '7', 'unit_price' => '1.00', 'supplier_catalog_id' => $catalogB, 'tax_rate' => '22'],
    ]);
    $this->postJson("/api/v1/procurement/purchase-orders/{$order}/submit-approval")->assertOk();
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'item', 'scope_id' => (string) $itemA->id, 'is_required' => true])->assertOk();

    procActAs($this->receiver, $this->tenant);
    $payload = grvPayload($order, $warehouse, '5');
    $payload['lines'][] = ['purchase_order_line_id' => grvLineId($order, 1), 'received_quantity' => '7'];
    $draft = grvDraft($payload);

    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'in_quality_inspection');
    expect(PurchaseReceipt::query()->count())->toBe(2)
        ->and(grvOnHand($itemA, 'quarantine'))->toBe('5.0000')
        ->and(grvOnHand($itemB, 'receiving'))->toBe('7.0000')
        ->and(PurchaseOrder::find($order)->status)->toBe('received');
});

test('a quarantine rule of the item overrides the one of the supplier', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-RULE');
    $order = grvOrder($supplier, $catalog, '4');
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'supplier', 'scope_id' => $supplier, 'is_required' => true])->assertOk();
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'item', 'scope_id' => (string) $item->id, 'is_required' => false])->assertOk();

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '4'));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted');
    expect(grvOnHand($item, 'receiving'))->toBe('4.0000');

    $this->getJson('/api/v1/goods-receipts/qc-rules')->assertOk()->assertJsonCount(2, 'data');
});

test('tenant A cannot read, approve, post or list the receipts of tenant B', function (): void {
    ['supplier' => $supplier, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-ISO');
    $order = grvOrder($supplier, $catalog, '10');
    grvTolerance('0', '0', 'block_require_buyer_approval');

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '15'));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'pending_tolerance_approval');

    $intruder = procMember($this->otherTenant, 'admin');
    procActAs($intruder, $this->otherTenant);

    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertNotFound();
    $this->postJson("/api/v1/goods-receipts/{$draft}/approve-tolerance", ['notes' => 'Via libera'])->assertNotFound();
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertNotFound();
    $this->deleteJson("/api/v1/goods-receipts/{$draft}")->assertNotFound();
    $this->getJson("/api/v1/goods-receipts/{$draft}/voucher-pdf")->assertNotFound();
    $this->getJson('/api/v1/goods-receipts')->assertOk()->assertJsonPath('meta.total', 0);
    $this->postJson('/api/v1/goods-receipts', grvPayload($order, $warehouse, '1'))->assertUnprocessable();
    $this->getJson('/api/v1/goods-receipts/po-lookup?q='.PurchaseOrder::query()->withoutGlobalScopes()->find($order)->po_number)->assertOk()->assertJsonCount(0, 'data');
});

test('the internal voucher is available as data and as a PDF once the receipt is posted', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-PDF', 'lot');
    $order = grvOrder($supplier, $catalog, '10');

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '10', ['tracking' => [['lot_number' => 'PDF1', 'quantity' => '10', 'expiration_date' => '2030-01-01']]], ['carrier_name' => 'Bartolini', 'package_count' => 4]));

    $this->getJson("/api/v1/goods-receipts/{$draft}/voucher")->assertForbidden();
    $this->getJson("/api/v1/goods-receipts/{$draft}/voucher-pdf")->assertForbidden();
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted')->assertJsonPath('data.abilities.download_voucher', true);

    $this->getJson("/api/v1/goods-receipts/{$draft}/voucher")->assertOk()
        ->assertJsonPath('data.receipt_number', 'EM-'.now()->year.'-0001')
        ->assertJsonPath('data.carrier_name', 'Bartolini')
        ->assertJsonPath('data.package_count', 4)
        ->assertJsonPath('data.lines.0.sku', 'GR-PDF')
        ->assertJsonPath('data.lines.0.tracking.0.lot_number', 'PDF1')
        ->assertJsonPath('data.lines.0.tracking.0.expiration_date', '2030-01-01')
        ->assertJsonPath('data.lines.0.tracking.0.storage_location', 'B1');

    $response = $this->get("/api/v1/goods-receipts/{$draft}/voucher-pdf", ['Accept' => 'application/pdf'])->assertOk();
    expect($response->headers->get('Content-Type'))->toContain('application/pdf')
        ->and(str_starts_with((string) $response->getContent(), '%PDF'))->toBeTrue()
        ->and(PurchaseReceipt::query()->count())->toBe(1)
        ->and($item->sku)->toBe('GR-PDF');
});

test('the purchase order lookup finds open orders by number, supplier, SKU and scanned barcode and shows the open balance', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-LOOK', 'lot');
    $order = grvOrder($supplier, $catalog, '10');
    $number = (string) PurchaseOrder::find($order)->po_number;
    $number = $number !== '' ? $number : (string) PurchaseOrder::find($order)->order_number;
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'item', 'scope_id' => (string) $item->id, 'is_required' => true])->assertOk();
    grvTolerance('3', '2', 'block_require_buyer_approval');
    $draftOrder = procOrder($supplier, [['quantity_ordered' => '1', 'unit_price' => '1', 'supplier_catalog_id' => $catalog, 'tax_rate' => '22']]);

    procActAs($this->receiver, $this->tenant);

    foreach ([['q', $number], ['q', 'Fornitore GR-LOOK'], ['q', 'GR-LOOK'], ['barcode', $number], ['barcode', 'DDT-'.$number.'-0001']] as [$key, $value]) {
        $this->getJson('/api/v1/goods-receipts/po-lookup?'.http_build_query([$key => $value]))->assertOk()
            ->assertJsonPath('data.0.purchase_order_id', $order)
            ->assertJsonPath('data.0.supplier_name', 'Fornitore GR-LOOK')
            ->assertJsonPath('data.0.lines.0.sku', 'GR-LOOK')
            ->assertJsonPath('data.0.lines.0.remaining_quantity', '10.0000')
            ->assertJsonPath('data.0.lines.0.requires_quality_control', true)
            ->assertJsonPath('data.0.lines.0.tracking_requirements.lot_required', true)
            ->assertJsonPath('data.0.lines.0.over_delivery_tolerance_pct', '3.00')
            ->assertJsonPath('data.0.lines.0.under_delivery_tolerance_pct', '2.00')
            ->assertJsonPath('data.0.lines.0.enforcement_mode', 'block_require_buyer_approval');
    }

    // A draft order is not receivable: it never shows up.
    $this->getJson('/api/v1/goods-receipts/po-lookup?supplier_id='.$supplier)->assertOk()->assertJsonCount(1, 'data');
    expect($draftOrder)->not->toBe($order);

    // Received lines drop out of the lookup.
    $draft = grvDraft(grvPayload($order, $warehouse, '10', ['is_final_delivery' => true, 'tracking' => [['lot_number' => 'LK1', 'quantity' => '10']]]));
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk();
    $this->getJson('/api/v1/goods-receipts/po-lookup?q='.urlencode($number))->assertOk()->assertJsonCount(0, 'data');
});

test('the receipts list filters by number, order, DDT, supplier, warehouse, status, condition and arrival dates', function (): void {
    ['supplier' => $supplier, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-LIST');
    $orderA = grvOrder($supplier, $catalog, '10');
    $orderB = grvOrder($supplier, $catalog, '10');

    procActAs($this->receiver, $this->tenant);
    $early = now()->startOfYear()->addDays(40)->toDateString();
    $late = now()->startOfYear()->addDays(170)->toDateString();
    $first = grvDraft(grvPayload($orderA, $warehouse, '2', [], ['supplier_ddt_number' => 'DDT-AAA-1', 'physical_arrival_date' => $early]));
    $second = grvDraft(grvPayload($orderB, $warehouse, '2', [], ['supplier_ddt_number' => 'DDT-BBB-2', 'physical_arrival_date' => $late, 'package_condition' => 'tampered', 'package_condition_notes' => 'Sigillo rotto']));
    $this->postJson("/api/v1/goods-receipts/{$second}/post")->assertOk();

    $ids = static fn ($response): array => array_column($response->json('data'), 'id');

    expect($ids($this->getJson('/api/v1/goods-receipts')->assertOk()->assertJsonPath('meta.total', 2)))->toBe([$second, $first])
        ->and($ids($this->getJson('/api/v1/goods-receipts?supplier_ddt_number=aaa')))->toBe([$first])
        ->and($ids($this->getJson('/api/v1/goods-receipts?status=posted')))->toBe([$second])
        ->and($ids($this->getJson('/api/v1/goods-receipts?status=draft')))->toBe([$first])
        ->and($ids($this->getJson('/api/v1/goods-receipts?package_condition=tampered')))->toBe([$second])
        ->and($ids($this->getJson('/api/v1/goods-receipts?arrival_from='.now()->startOfYear()->addDays(100)->toDateString().'&arrival_to='.now()->endOfYear()->toDateString())))->toBe([$second])
        ->and($ids($this->getJson('/api/v1/goods-receipts?arrival_to='.now()->startOfYear()->addDays(60)->toDateString())))->toBe([$first])
        ->and($ids($this->getJson('/api/v1/goods-receipts?warehouse_id='.$warehouse->id)))->toHaveCount(2)
        ->and($ids($this->getJson('/api/v1/goods-receipts?supplier_id='.$supplier)))->toHaveCount(2)
        ->and($ids($this->getJson('/api/v1/goods-receipts?supplier_id='.Str::uuid())))->toBe([])
        ->and($ids($this->getJson('/api/v1/goods-receipts?receipt_number=0002')))->toBe([$second])
        ->and($ids($this->getJson('/api/v1/goods-receipts?po_number='.urlencode((string) (PurchaseOrder::find($orderA)->po_number ?? PurchaseOrder::find($orderA)->order_number)))))->toContain($first);

    $this->getJson('/api/v1/goods-receipts?per_page=1&sort=receipt_number')->assertOk()->assertJsonPath('meta.last_page', 2)->assertJsonPath('data.0.id', $first);
});

test('tolerance settings follow the precedence order line, item, supplier, tenant', function (): void {
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-PREC');
    $order = grvOrder($supplier, $catalog, '10');
    $lineId = grvLineId($order);
    $lookup = fn (): array => $this->getJson('/api/v1/goods-receipts/po-lookup?supplier_id='.$supplier)->assertOk()->json('data.0.lines.0');

    // Nothing set: the receipt tolerance of the procurement settings applies, in warn mode.
    expect($lookup()['over_delivery_tolerance_pct'])->toBe('0.00')->and($lookup()['enforcement_mode'])->toBe('warn');
    $this->getJson('/api/v1/goods-receipts/tolerance-settings')->assertOk()->assertJsonPath('meta.effective_tenant_default.source', 'procurement_settings');

    grvTolerance('2', '1', 'warn');
    expect($lookup()['over_delivery_tolerance_pct'])->toBe('2.00');

    $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'supplier', 'scope_id' => $supplier, 'over_delivery_tolerance_pct' => '4', 'under_delivery_tolerance_pct' => '3', 'enforcement_mode' => 'warn'])->assertOk();
    expect($lookup()['over_delivery_tolerance_pct'])->toBe('4.00');

    $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'item', 'scope_id' => (string) $item->id, 'over_delivery_tolerance_pct' => '6', 'under_delivery_tolerance_pct' => '5', 'enforcement_mode' => 'block_require_buyer_approval'])->assertOk();
    expect($lookup()['over_delivery_tolerance_pct'])->toBe('6.00')->and($lookup()['enforcement_mode'])->toBe('block_require_buyer_approval');

    $setting = $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'purchase_order_line', 'scope_id' => $lineId, 'over_delivery_tolerance_pct' => '9', 'under_delivery_tolerance_pct' => '8', 'enforcement_mode' => 'warn'])->assertOk()->json('data.id');
    expect($lookup()['over_delivery_tolerance_pct'])->toBe('9.00')->and($lookup()['enforcement_mode'])->toBe('warn');

    // Saving the same scope again changes it instead of adding a second row.
    $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'purchase_order_line', 'scope_id' => $lineId, 'over_delivery_tolerance_pct' => '10', 'under_delivery_tolerance_pct' => '8', 'enforcement_mode' => 'warn'])->assertOk()->assertJsonPath('data.id', $setting);
    $this->getJson('/api/v1/goods-receipts/tolerance-settings')->assertOk()->assertJsonCount(4, 'data');

    $this->deleteJson("/api/v1/goods-receipts/tolerance-settings/{$setting}")->assertOk();
    expect($lookup()['over_delivery_tolerance_pct'])->toBe('6.00');

    $tenantId = collect($this->getJson('/api/v1/goods-receipts/tolerance-settings')->json('data'))->firstWhere('scope_type', 'tenant')['id'];
    $this->deleteJson("/api/v1/goods-receipts/tolerance-settings/{$tenantId}")->assertUnprocessable()->assertJsonPath('code', 'tenant_default_not_removable');

    $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'supplier', 'scope_id' => (string) Str::uuid(), 'over_delivery_tolerance_pct' => '4', 'under_delivery_tolerance_pct' => '3', 'enforcement_mode' => 'warn'])->assertUnprocessable()->assertJsonPath('code', 'scope_invalid');
    $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'supplier', 'over_delivery_tolerance_pct' => '4', 'under_delivery_tolerance_pct' => '3', 'enforcement_mode' => 'warn'])->assertUnprocessable()->assertJsonValidationErrors('scope_id');
    $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'tenant', 'over_delivery_tolerance_pct' => '101', 'under_delivery_tolerance_pct' => '3', 'enforcement_mode' => 'nope'])->assertUnprocessable()->assertJsonValidationErrors(['over_delivery_tolerance_pct', 'enforcement_mode']);
    expect($warehouse->id)->not->toBeNull();
});

test('only a buyer manages the settings and the lookups work for every member', function (): void {
    $clerk = procMember($this->tenant, 'purchasing');
    procActAs($clerk, $this->tenant);

    $this->putJson('/api/v1/goods-receipts/tolerance-settings', ['scope_type' => 'tenant', 'over_delivery_tolerance_pct' => '1', 'under_delivery_tolerance_pct' => '1', 'enforcement_mode' => 'warn'])->assertForbidden();
    $this->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'supplier', 'scope_id' => (string) Str::uuid(), 'is_required' => true])->assertForbidden();
    $this->getJson('/api/v1/goods-receipts/tolerance-settings')->assertOk();
    $this->getJson('/api/v1/goods-receipts/qc-rules')->assertOk();
    $this->getJson('/api/v1/goods-receipts/lookups/suppliers?q=zzz')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/goods-receipts/lookups/items?q=zzz')->assertOk()->assertJsonCount(0, 'data');

    procActAs($this->buyer, $this->tenant);
    $supplier = procSupplier('Fornitore Lookup');
    $this->getJson('/api/v1/goods-receipts/lookups/suppliers?q=lookup')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Fornitore Lookup');
    $item = StockItem::factory()->create(['tenant_id' => $this->tenant->id, 'sku' => 'GR-LKP-1', 'barcode_ean13' => '8012345678905']);
    $this->getJson('/api/v1/goods-receipts/lookups/items?q=8012345678905')->assertOk()->assertJsonPath('data.0.id', (string) $item->id);
    expect($supplier)->not->toBe('');
});

test('a goods receipt line of a service without stock item moves no stock and needs no tracking', function (): void {
    $supplier = procSupplier('Fornitore Servizi');
    ['warehouse' => $warehouse] = procStockedCatalog($this->tenant, $supplier, 'GR-SVC-ANCHOR');
    $catalog = (string) $this->postJson('/api/v1/procurement/catalogs', ['supplier_id' => $supplier, 'supplier_part_number' => 'SVC-1', 'name' => 'Servizio', 'uom' => 'PCE'])->assertCreated()->json('data.id');
    $order = grvOrder($supplier, $catalog, '3');

    procActAs($this->receiver, $this->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '3'));
    $this->getJson("/api/v1/goods-receipts/{$draft}")->assertOk()->assertJsonPath('data.lines.0.item_id', null)->assertJsonPath('data.lines.0.requires_quality_control', false);
    $this->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'posted');

    expect(PurchaseOrder::find($order)->lines()->sole()->quantity_received)->toBe('3.0000')
        ->and(WarehouseBin::query()->count())->toBeGreaterThan(0);
});

/**
 * A posted receipt of 10 pieces waiting for the incoming inspection; returns the receipt and line ids and the supplier.
 *
 * @return array{receipt: string, line: string, supplier: string}
 */
function grvInspectionReceipt(string $sku): array
{
    ['supplier' => $supplier, 'item' => $item, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked($sku);
    $order = grvOrder($supplier, $catalog, '10');
    test()->putJson('/api/v1/goods-receipts/qc-rules', ['scope_type' => 'item', 'scope_id' => (string) $item->id, 'is_required' => true])->assertOk();

    procActAs(test()->receiver, test()->tenant);
    $draft = grvDraft(grvPayload($order, $warehouse, '10'));
    test()->postJson("/api/v1/goods-receipts/{$draft}/post")->assertOk()->assertJsonPath('data.status', 'in_quality_inspection');

    return ['receipt' => $draft, 'line' => (string) test()->getJson("/api/v1/goods-receipts/{$draft}")->json('data.lines.0.id'), 'supplier' => $supplier];
}

test('a receipt line raises a supplier-defect NCR whose id is stored on the line', function (): void {
    ['receipt' => $receipt, 'line' => $line, 'supplier' => $supplier] = grvInspectionReceipt('GR-NCR');

    test()->getJson("/api/v1/goods-receipts/{$receipt}")->assertOk()->assertJsonPath('data.abilities.raise_ncr', true);

    $response = test()->postJson("/api/v1/goods-receipts/{$receipt}/lines/{$line}/ncr", ['severity' => 'major', 'description' => 'Graffi sugli imballi', 'quantity' => '4'])
        ->assertCreated()
        ->assertJsonPath('data.lines.0.ncr_severity', 'major');

    $ncr = DB::table('qi_ncrs')->where('id', $response->json('data.lines.0.ncr_id'))->first();

    expect($ncr)->not->toBeNull()
        ->and($ncr->source_type)->toBe('supplier_defect')
        ->and($ncr->severity)->toBe('major')
        ->and($ncr->supplier_id)->toBe($supplier)
        ->and((float) $ncr->quantity)->toBe(4.0)
        ->and($response->json('data.lines.0.ncr_number'))->toBe($ncr->number);
});

test('only one NCR can be raised per line and the quantity cannot exceed the received one', function (): void {
    ['receipt' => $receipt, 'line' => $line] = grvInspectionReceipt('GR-NCR2');

    test()->postJson("/api/v1/goods-receipts/{$receipt}/lines/{$line}/ncr", ['severity' => 'minor', 'quantity' => '11'])->assertUnprocessable()->assertJsonPath('code', 'ncr_quantity_invalid');
    test()->postJson("/api/v1/goods-receipts/{$receipt}/lines/{$line}/ncr", ['severity' => 'urgent'])->assertUnprocessable()->assertJsonValidationErrors('severity');
    test()->postJson("/api/v1/goods-receipts/{$receipt}/lines/{$line}/ncr", ['severity' => 'minor'])->assertCreated();
    test()->postJson("/api/v1/goods-receipts/{$receipt}/lines/{$line}/ncr", ['severity' => 'minor'])->assertStatus(409)->assertJsonPath('code', 'ncr_already_raised');
});

test('the NCR of a receipt line lowers the quality component of the supplier rating by severity, with configurable points', function (): void {
    ['receipt' => $receipt, 'line' => $line, 'supplier' => $supplierId] = grvInspectionReceipt('GR-NCR3');
    $supplier = Supplier::query()->findOrFail($supplierId);
    $from = now()->subMonth()->toDateString();
    $to = now()->addDay()->toDateString();
    $ratings = app(SupplierRatingService::class);

    $before = $ratings->rate($supplier, $from, $to);
    test()->postJson("/api/v1/goods-receipts/{$receipt}/lines/{$line}/ncr", ['severity' => 'critical'])->assertCreated();
    $after = $ratings->rate($supplier, $from, $to);

    // Default points: minor 2, major 5, critical 15.
    expect($before['sample']['ncr_count'])->toBe(0)
        ->and($after['sample']['ncr_count'])->toBe(1)
        ->and($after['sample']['ncr_penalty'])->toBe(15.0)
        ->and((float) $after['components']['quality_acceptance_rate'])->toBe(max(0.0, (float) ($before['components']['quality_acceptance_rate'] ?? '100') - 15.0));

    test()->putJson('/api/v1/procurement/settings', ['ncr_penalty_critical' => 40])->assertOk()->assertJsonPath('data.ncr_penalty_critical', 40);
    $weighted = $ratings->rate($supplier, $from, $to);

    expect($weighted['sample']['ncr_penalty'])->toBe(40.0)
        ->and((float) $weighted['components']['quality_acceptance_rate'])->toBeLessThan((float) $after['components']['quality_acceptance_rate'])
        ->and($weighted['score'])->not->toBeNull();
});

test('the NCR also lowers the quality component of the supplier master vendor rating', function (): void {
    ['receipt' => $receipt, 'line' => $line, 'supplier' => $supplierId] = grvInspectionReceipt('GR-NCR4');
    $supplier = Supplier::query()->findOrFail($supplierId);
    $settings = RatingSettings::query()->firstOrNew(['tenant_id' => test()->tenant->id]);
    $settings->fill(['weight_otif' => 25, 'weight_quality' => 25, 'weight_price' => 25, 'weight_compliance' => 25, 'evaluation_months' => 12]);
    $calculator = app(VendorRatingCalculator::class);

    $before = $calculator->calculate($supplier, $settings);
    test()->postJson("/api/v1/goods-receipts/{$receipt}/lines/{$line}/ncr", ['severity' => 'major'])->assertCreated();
    $after = $calculator->calculate($supplier, $settings);

    expect($after['sample']['ncr_count'])->toBe(1)
        ->and($after['components']['quality'])->toBe(round(max(0.0, ($before['components']['quality'] ?? 100.0) - 5.0), 2));
});

test('an NCR cannot be raised on a draft receipt or by another company', function (): void {
    ['supplier' => $supplier, 'warehouse' => $warehouse, 'catalog' => $catalog] = grvStocked('GR-NCR5');
    $order = grvOrder($supplier, $catalog, '3');
    $draft = grvDraft(grvPayload($order, $warehouse, '3'));
    $line = (string) test()->getJson("/api/v1/goods-receipts/{$draft}")->json('data.lines.0.id');

    test()->postJson("/api/v1/goods-receipts/{$draft}/lines/{$line}/ncr", ['severity' => 'minor'])->assertForbidden();

    procActAs(procMember(test()->otherTenant, 'admin'), test()->otherTenant);
    test()->postJson("/api/v1/goods-receipts/{$draft}/lines/{$line}/ncr", ['severity' => 'minor'])->assertNotFound();
});
