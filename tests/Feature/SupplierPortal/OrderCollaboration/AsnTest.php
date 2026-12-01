<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\AsnLogisticUnit;
use Modules\SupplierPortal\Notifications\AsnSubmittedNotification;
use Modules\SupplierPortal\Services\AsnReceivingBridge;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2027-06-10 08:00:00');
    $this->tenant = ocTenant();
    $this->buyer = ocMember($this->tenant, 'purchasing', 'it');
    $this->warehouse = ocMember($this->tenant, 'warehouse', 'fr');
    $this->supplier = ocSupplier($this->tenant);
    $this->token = ocToken($this->tenant, $this->buyer, $this->supplier);
    Notification::fake();
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An order with one plain line of 100 pieces.
 *
 * @param  array<string, mixed>  $attributes
 */
function ocAsnOrder(string $status = 'sent', array $attributes = []): PurchaseOrder
{
    return ocOrder(test()->supplier, [['qty' => '100', 'price' => '2.5000']], $status, ['created_by' => test()->buyer->id, ...$attributes]);
}

/**
 * @param  array<string, mixed>  $payload
 */
function ocAsnCreate(array $payload, ?string $token = null): mixed
{
    return ocPortal($token ?? test()->token)->postJson('/api/v1/supplier-self-service/asns', $payload);
}

/**
 * A payload with one line of the given quantity on the first order line, without logistic units unless given.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ocAsnSimple(PurchaseOrder $order, string $quantity = '10', array $overrides = []): array
{
    return ocAsnPayload($order, [
        'lines' => [['purchase_order_line_id' => ocLines($order)[0]->id, 'quantity_shipped' => $quantity]],
        'logistic_units' => [],
        ...$overrides,
    ]);
}

function ocAsnSubmit(string $id, ?string $token = null): mixed
{
    return ocPortal($token ?? test()->token)->postJson("/api/v1/supplier-self-service/asns/{$id}/submit");
}

test('a draft shipping notice is created with the next number, its lines and its logistic units', function (): void {
    $order = ocAsnOrder();

    $data = ocAsnCreate(ocAsnPayload($order, ['supplier_ddt_number' => 'DDT-2027-15']))->assertCreated()->json('data');

    expect($data['status'])->toBe('DRAFT')
        ->and($data['asn_number'])->toBe('ASN-2027-0001')
        ->and($data['supplier_ddt_number'])->toBe('DDT-2027-15')
        ->and($data['can_edit'])->toBeTrue()
        ->and($data['lines'])->toHaveCount(1)
        ->and($data['lines'][0]['quantity_shipped'])->toBe('10.0000')
        ->and($data['lines'][0]['quantity_received'])->toBe('0.0000')
        ->and($data['logistic_units'])->toHaveCount(1)
        ->and($data['logistic_units'][0]['sscc'])->toBe(ocSscc('000000001'))
        ->and($data['logistic_units'][0]['lines'][0]['line_number'])->toBe(1)
        ->and($data['logistic_units'][0]['lines'][0]['quantity'])->toBe('10.0000');

    expect(ocAsnCreate(ocAsnSimple($order, '5'))->assertCreated()->json('data.asn_number'))->toBe('ASN-2027-0002');
});

test('the shipped quantity cannot exceed what is still open, and the supplier tolerance extends the limit', function (): void {
    $order = ocAsnOrder();

    ocAsnCreate(ocAsnSimple($order, '100.0001'))->assertStatus(422)->assertJsonPath('code', 'ASN_QUANTITY_EXCEEDS_OPEN')->assertJsonPath('params.allowed', '100.0000');
    ocAsnCreate(ocAsnSimple($order, '100'))->assertCreated();

    app(TenantContext::class)->runWithTenant($this->tenant, fn () => Supplier::query()->whereKey($this->supplier->id)->update(['over_receipt_tolerance_percent' => '10.00']));
    ocAsnCreate(ocAsnSimple($order, '110'))->assertCreated();
    ocAsnCreate(ocAsnSimple($order, '110.5'))->assertStatus(422)->assertJsonPath('code', 'ASN_QUANTITY_EXCEEDS_OPEN');
});

test('what was received and what other submitted notices announce reduces the open quantity, drafts do not', function (): void {
    $order = ocOrder($this->supplier, [['qty' => '100', 'price' => '2.5000', 'received' => '30']], 'partially_received', ['created_by' => $this->buyer->id]);

    ocAsnCreate(ocAsnSimple($order, '71'))->assertStatus(422)->assertJsonPath('code', 'ASN_QUANTITY_EXCEEDS_OPEN')->assertJsonPath('params.allowed', '70.0000');

    $first = ocAsnCreate(ocAsnSimple($order, '50'))->assertCreated()->json('data.id');
    $second = ocAsnCreate(ocAsnSimple($order, '50'))->assertCreated()->json('data.id');

    ocAsnSubmit($first)->assertOk()->assertJsonPath('data.status', 'SUBMITTED');
    ocAsnSubmit($second)->assertStatus(422)->assertJsonPath('code', 'ASN_QUANTITY_EXCEEDS_OPEN')->assertJsonPath('params.allowed', '20.0000');

    $workspace = ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/workspace")->assertOk()->json('data.lines.0');
    expect($workspace['open_quantity'])->toBe('70.0000')->and($workspace['quantity_on_shipping_notices'])->toBe('50.0000')->and($workspace['shippable_quantity'])->toBe('20.0000');
});

test('a notice is only possible on orders that are open to receiving', function (): void {
    ocAsnCreate(ocAsnSimple(ocAsnOrder('closed')))->assertStatus(422)->assertJsonPath('code', 'ORDER_NOT_RECEIVABLE');
    ocAsnCreate(ocAsnSimple(ocAsnOrder('confirmed')))->assertCreated();
    ocAsnCreate(ocAsnSimple(ocAsnOrder('partially_received')))->assertCreated();
    ocAsnCreate(ocAsnSimple(ocAsnOrder('draft')))->assertNotFound();
});

test('lot tracked items need the supplier lot, items with a shelf life need the expiry date', function (): void {
    $catalog = ocTrackedCatalog($this->supplier, true);
    $order = ocOrder($this->supplier, [['qty' => '100', 'price' => '2.5000', 'catalog' => $catalog]], 'sent', ['created_by' => $this->buyer->id]);
    [$line] = ocLines($order);
    $payload = static fn (array $extra): array => ocAsnSimple($order, '10', ['lines' => [['purchase_order_line_id' => $line->id, 'quantity_shipped' => '10', ...$extra]]]);

    ocAsnCreate($payload([]))->assertStatus(422)->assertJsonPath('code', 'ASN_LOT_REQUIRED')->assertJsonPath('params.line', 1);
    ocAsnCreate($payload(['supplier_lot_number' => 'L-1']))->assertStatus(422)->assertJsonPath('code', 'ASN_EXPIRY_REQUIRED');
    ocAsnCreate($payload(['supplier_lot_number' => 'L-1', 'production_date' => '2027-06-05', 'lot_expiry_date' => '2027-06-01']))->assertStatus(422)->assertJsonPath('code', 'ASN_EXPIRY_BEFORE_PRODUCTION');
    ocAsnCreate($payload(['supplier_lot_number' => 'L-1', 'lot_expiry_date' => '2027-06-09']))->assertStatus(422)->assertJsonPath('code', 'ASN_EXPIRY_IN_PAST');
    ocAsnCreate($payload(['supplier_lot_number' => 'L-1', 'production_date' => '2027-06-01', 'lot_expiry_date' => '2028-06-01']))->assertCreated()->assertJsonPath('data.lines.0.supplier_lot_number', 'L-1');
});

test('an item without lot tracking or shelf life needs neither lot nor expiry', function (): void {
    $catalog = ocTrackedCatalog($this->supplier, false, 'none');
    $order = ocOrder($this->supplier, [['qty' => '100', 'price' => '2.5000', 'catalog' => $catalog]], 'sent', ['created_by' => $this->buyer->id]);

    ocAsnCreate(ocAsnSimple($order))->assertCreated();
});

test('the workspace tells which lines need lot and expiry on a notice', function (): void {
    $catalog = ocTrackedCatalog($this->supplier, true);
    $order = ocOrder($this->supplier, [['qty' => '10', 'price' => '1.0000', 'catalog' => $catalog], ['qty' => '10', 'price' => '1.0000']], 'sent', ['created_by' => $this->buyer->id]);

    $lines = ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/workspace")->assertOk()->json('data.lines');

    expect($lines[0]['lot_required'])->toBeTrue()->and($lines[0]['expiry_required'])->toBeTrue()->and($lines[1]['lot_required'])->toBeFalse()->and($lines[1]['expiry_required'])->toBeFalse();
});

test('SSCC codes must be valid, unique in the payload and unique in the company', function (): void {
    $order = ocAsnOrder();
    $unit = static fn (string $sscc, string $quantity = '5'): array => ['sscc' => $sscc, 'unit_type' => 'pallet', 'lines' => [['line_number' => 1, 'quantity' => $quantity]]];
    $valid = ocSscc('000000007');
    $wrong = substr($valid, 0, 17).(((int) $valid[17] + 1) % 10);

    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => [$unit($wrong)]]))->assertStatus(422)->assertJsonPath('code', 'ASN_SSCC_INVALID');
    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => [$unit(substr($valid, 0, 17))]]))->assertStatus(422)->assertJsonPath('code', 'ASN_SSCC_INVALID');
    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => [$unit('ABCDEFGHIJKLMNOPQR')]]))->assertStatus(422)->assertJsonPath('code', 'ASN_SSCC_INVALID');
    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => [$unit($valid), $unit($valid)]]))->assertStatus(422)->assertJsonPath('code', 'ASN_SSCC_DUPLICATE');

    $created = ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => [$unit('(00) '.chunk_split($valid, 4, ' ')), $unit(ocSscc('000000008'))]]))->assertCreated()->json('data');
    expect(collect($created['logistic_units'])->pluck('sscc')->all())->toBe([$valid, ocSscc('000000008')]);

    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => [$unit($valid)]]))->assertStatus(422)->assertJsonPath('code', 'ASN_SSCC_DUPLICATE');
});

test('the quantity packed in logistic units cannot exceed the shipped one and the unit must refer to a real line', function (): void {
    $order = ocAsnOrder();
    $units = static fn (array $lines): array => [['sscc' => ocSscc('000000021'), 'unit_type' => 'box', 'lines' => $lines]];

    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => $units([['line_number' => 1, 'quantity' => '11']])]))->assertStatus(422)->assertJsonPath('code', 'ASN_UNIT_QUANTITY_EXCEEDS_LINE');
    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => $units([['line_number' => 2, 'quantity' => '1']])]))->assertStatus(422)->assertJsonPath('code', 'ASN_UNIT_LINE_UNKNOWN');
    ocAsnCreate(ocAsnSimple($order, '10', ['logistic_units' => [['sscc' => ocSscc('000000021'), 'unit_type' => 'crate']]]))->assertStatus(422)->assertJsonValidationErrors('logistic_units.0.unit_type');
});

test('the supplier delivery note is unique among the live notices of the supplier but free for another supplier', function (): void {
    $order = ocAsnOrder();
    $first = ocAsnCreate(ocAsnSimple($order, '5', ['supplier_ddt_number' => 'DDT-100']))->assertCreated()->json('data.id');

    ocAsnCreate(ocAsnSimple($order, '5', ['supplier_ddt_number' => 'DDT-100']))->assertStatus(422)->assertJsonPath('code', 'ASN_DDT_DUPLICATE');

    $otherSupplier = ocSupplier($this->tenant);
    $otherToken = ocToken($this->tenant, $this->buyer, $otherSupplier);
    $otherOrder = ocOrder($otherSupplier, [['qty' => '100', 'price' => '1.0000']]);
    ocAsnCreate(ocAsnSimple($otherOrder, '5', ['supplier_ddt_number' => 'DDT-100']), $otherToken)->assertCreated();

    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/asns/{$first}/cancel")->assertOk();
    ocAsnCreate(ocAsnSimple($order, '5', ['supplier_ddt_number' => 'DDT-100']))->assertCreated();
});

test('only a draft can be edited, and an edit replaces lines and units', function (): void {
    $order = ocAsnOrder();
    $id = ocAsnCreate(ocAsnPayload($order))->assertCreated()->json('data.id');

    $payload = ocAsnSimple($order, '25', ['supplier_ddt_number' => 'DDT-EDIT', 'logistic_units' => [['sscc' => ocSscc('000000001'), 'unit_type' => 'box', 'lines' => [['line_number' => 1, 'quantity' => '25']]]]]);
    unset($payload['purchase_order_id']);
    $updated = ocPortal($this->token)->putJson("/api/v1/supplier-self-service/asns/{$id}", $payload)->assertOk()->json('data');

    expect($updated['supplier_ddt_number'])->toBe('DDT-EDIT')->and($updated['lines'][0]['quantity_shipped'])->toBe('25.0000')->and($updated['logistic_units'])->toHaveCount(1)->and($updated['logistic_units'][0]['unit_type'])->toBe('box');
    expect(AsnLogisticUnit::query()->withoutGlobalScopes()->count())->toBe(1);

    ocPortal($this->token)->putJson("/api/v1/supplier-self-service/asns/{$id}", [...$payload, 'purchase_order_id' => $order->id])->assertStatus(422)->assertJsonValidationErrors('purchase_order_id');

    ocAsnSubmit($id)->assertOk();
    ocPortal($this->token)->putJson("/api/v1/supplier-self-service/asns/{$id}", $payload)->assertStatus(422)->assertJsonPath('code', 'ASN_NOT_EDITABLE');
});

test('submitting moves the draft forward, tells buyer and warehouse in their language and cannot be repeated', function (): void {
    $order = ocAsnOrder();
    $id = ocAsnCreate(ocAsnPayload($order))->assertCreated()->json('data.id');

    $submitted = ocAsnSubmit($id)->assertOk()->json('data');

    expect($submitted['status'])->toBe('SUBMITTED')->and($submitted['can_edit'])->toBeFalse()->and($submitted['can_cancel'])->toBeTrue()->and($submitted['submitted_at'])->not->toBeNull();
    Notification::assertSentTo($this->buyer, AsnSubmittedNotification::class, static fn (AsnSubmittedNotification $notification): bool => $notification->locale === 'it' && $notification->asnNumber === 'ASN-2027-0001');
    Notification::assertSentTo($this->warehouse, AsnSubmittedNotification::class, static fn (AsnSubmittedNotification $notification): bool => $notification->locale === 'fr');

    ocAsnSubmit($id)->assertStatus(422)->assertJsonPath('code', 'ASN_NOT_SUBMITTABLE');
});

test('submitting checks the notice again against the order as it is now', function (): void {
    $order = ocAsnOrder();
    $id = ocAsnCreate(ocAsnSimple($order, '80'))->assertCreated()->json('data.id');

    app(TenantContext::class)->runWithTenant($this->tenant, fn () => PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->update(['quantity_received' => '50']));

    ocAsnSubmit($id)->assertStatus(422)->assertJsonPath('code', 'ASN_QUANTITY_EXCEEDS_OPEN')->assertJsonPath('params.allowed', '50.0000');

    app(TenantContext::class)->runWithTenant($this->tenant, fn () => PurchaseOrder::query()->whereKey($order->id)->update(['status' => 'cancelled']));
    ocAsnSubmit($id)->assertStatus(422)->assertJsonPath('code', 'ORDER_NOT_RECEIVABLE');
});

test('a notice is cancelled until the warehouse starts receiving and its SSCC codes become reusable', function (): void {
    $order = ocAsnOrder();
    $payload = ocAsnPayload($order);
    $id = ocAsnCreate($payload)->assertCreated()->json('data.id');
    ocAsnSubmit($id)->assertOk();

    $cancelled = ocPortal($this->token)->postJson("/api/v1/supplier-self-service/asns/{$id}/cancel", ['reason' => 'Shipment postponed'])->assertOk()->json('data');
    expect($cancelled['status'])->toBe('CANCELLED')->and($cancelled['cancel_reason'])->toBe('Shipment postponed')->and($cancelled['logistic_units'])->toHaveCount(0);

    ocAsnCreate([...$payload, 'supplier_ddt_number' => 'DDT-NEW'])->assertCreated();
    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/asns/{$id}/cancel")->assertStatus(422)->assertJsonPath('code', 'ASN_NOT_CANCELLABLE');
});

test('a notice already being received cannot be cancelled', function (): void {
    $order = ocAsnOrder();
    $id = ocAsnCreate(ocAsnPayload($order))->assertCreated()->json('data.id');
    ocAsnSubmit($id)->assertOk();
    ocActAs($this->warehouse, $this->tenant)->postJson("/api/v1/supplier-portal/asns/{$id}/start-receiving")->assertOk()->assertJsonPath('data.status', 'RECEIVING');

    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/asns/{$id}/cancel")->assertStatus(422)->assertJsonPath('code', 'ASN_NOT_CANCELLABLE');
    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/asns/{$id}/submit")->assertStatus(422)->assertJsonPath('code', 'ASN_NOT_SUBMITTABLE');
});

test('a supplier never reaches the notices or orders of another supplier', function (): void {
    $order = ocAsnOrder();
    $id = ocAsnCreate(ocAsnPayload($order))->assertCreated()->json('data.id');

    $otherSupplier = ocSupplier($this->tenant);
    $otherToken = ocToken($this->tenant, $this->buyer, $otherSupplier);

    ocPortal($otherToken)->getJson('/api/v1/supplier-self-service/asns')->assertOk()->assertJsonCount(0, 'data');
    ocPortal($otherToken)->getJson("/api/v1/supplier-self-service/asns/{$id}")->assertNotFound();
    ocPortal($otherToken)->putJson("/api/v1/supplier-self-service/asns/{$id}", array_diff_key(ocAsnPayload($order), ['purchase_order_id' => 1]))->assertNotFound();
    ocAsnSubmit($id, $otherToken)->assertNotFound();
    ocPortal($otherToken)->postJson("/api/v1/supplier-self-service/asns/{$id}/cancel")->assertNotFound();
    ocAsnCreate(ocAsnPayload($order), $otherToken)->assertNotFound();

    ocPortal($this->token)->getJson('/api/v1/supplier-self-service/asns')->assertOk()->assertJsonCount(1, 'data');
    ocPortal($this->token)->getJson('/api/v1/supplier-self-service/asns?status=DRAFT')->assertOk()->assertJsonCount(1, 'data');
    ocPortal($this->token)->getJson('/api/v1/supplier-self-service/asns?status=RECEIVED')->assertOk()->assertJsonCount(0, 'data');
});

test('the buyer sees incoming notices but never drafts, and another company sees nothing', function (): void {
    $order = ocAsnOrder();
    $draft = ocAsnCreate(ocAsnPayload($order))->assertCreated()->json('data.id');
    $sent = ocAsnCreate(ocAsnPayload($order, ['supplier_ddt_number' => 'DDT-SENT-1', 'logistic_units' => [['sscc' => ocSscc('000000044'), 'unit_type' => 'pallet']]]))->assertCreated()->json('data.id');
    ocAsnSubmit($sent)->assertOk();

    $list = ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/asns')->assertOk()->assertJsonCount(1, 'data')->json('data');
    expect($list[0]['id'])->toBe($sent)->and($list[0]['supplier_name'])->toBe($this->supplier->company_name);

    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/asns?status=SUBMITTED')->assertOk()->assertJsonCount(1, 'data');
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/asns?status=DRAFT')->assertStatus(422);
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/asns?ddt=sent-1')->assertOk()->assertJsonCount(1, 'data');
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/asns?ddt=nothing')->assertOk()->assertJsonCount(0, 'data');
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/asns?sscc='.ocSscc('000000044'))->assertOk()->assertJsonCount(1, 'data');
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/asns?supplier_id='.$this->supplier->id.'&purchase_order_id='.$order->id)->assertOk()->assertJsonCount(1, 'data');
    ocActAs($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/asns/{$sent}")->assertOk()->assertJsonPath('data.logistic_units.0.sscc', ocSscc('000000044'));
    ocActAs($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/asns/{$draft}")->assertNotFound();

    $otherTenant = ocTenant('Altra Azienda');
    $stranger = ocMember($otherTenant, 'admin');
    ocActAs($stranger, $otherTenant)->getJson('/api/v1/supplier-portal/asns')->assertOk()->assertJsonCount(0, 'data');
    ocActAs($stranger, $otherTenant)->getJson("/api/v1/supplier-portal/asns/{$sent}")->assertNotFound();
    ocActAs($stranger, $otherTenant)->getJson('/api/v1/supplier-portal/asns/lookup?code='.ocSscc('000000044'))->assertNotFound();
});

test('the warehouse looks a notice up by SSCC, notice number or delivery note and gets the receipt ready', function (): void {
    $catalog = ocTrackedCatalog($this->supplier, true);
    $order = ocOrder($this->supplier, [['qty' => '100', 'price' => '2.5000', 'catalog' => $catalog]], 'sent', ['created_by' => $this->buyer->id]);
    [$line] = ocLines($order);
    $payload = ocAsnSimple($order, '60', [
        'supplier_ddt_number' => 'DDT-LOOK-1',
        'lines' => [['purchase_order_line_id' => $line->id, 'quantity_shipped' => '60', 'supplier_lot_number' => 'LOT-77', 'production_date' => '2027-06-01', 'lot_expiry_date' => '2028-06-01']],
        'logistic_units' => [
            ['sscc' => ocSscc('000000051'), 'unit_type' => 'pallet', 'lines' => [['line_number' => 1, 'quantity' => '40']]],
            ['sscc' => ocSscc('000000052'), 'unit_type' => 'box', 'lines' => [['line_number' => 1, 'quantity' => '20']]],
        ],
    ]);
    $id = ocAsnCreate($payload)->assertCreated()->json('data.id');
    ocAsnSubmit($id)->assertOk();

    foreach ([ocSscc('000000051'), '00'.ocSscc('000000051'), '(00)'.ocSscc('000000051'), 'ASN-2027-0001', 'DDT-LOOK-1'] as $code) {
        $found = ocActAs($this->warehouse, $this->tenant)->getJson('/api/v1/supplier-portal/asns/lookup?code='.urlencode($code))->assertOk()->json('data');
        expect($found['asn']['id'])->toBe($id)->and($found['receivable'])->toBeTrue();
    }

    $bySscc = ocActAs($this->warehouse, $this->tenant)->getJson('/api/v1/supplier-portal/asns/lookup?code='.ocSscc('000000051'))->json('data');
    expect($bySscc['logistic_unit']['sscc'])->toBe(ocSscc('000000051'))
        ->and($bySscc['lines'])->toHaveCount(1)
        ->and($bySscc['lines'][0]['quantity_expected'])->toBe('40.0000')
        ->and($bySscc['lines'][0]['lot_number'])->toBe('LOT-77')
        ->and($bySscc['lines'][0]['expiration_date'])->toBe('2028-06-01')
        ->and($bySscc['receipt']['purchase_order_id'])->toBe($order->id)
        ->and($bySscc['receipt']['supplier_delivery_note_ref'])->toBe('DDT-LOOK-1')
        ->and($bySscc['receipt']['lines'][0])->toBe(['purchase_order_line_id' => $line->id, 'quantity_received' => '40.0000', 'lot_number' => 'LOT-77', 'expiration_date' => '2028-06-01']);

    $byDdt = ocActAs($this->warehouse, $this->tenant)->getJson('/api/v1/supplier-portal/asns/lookup?code=DDT-LOOK-1')->json('data');
    expect($byDdt['lines'][0]['quantity_expected'])->toBe('60.0000')->and($byDdt['logistic_units'])->toHaveCount(2);

    ocActAs($this->warehouse, $this->tenant)->getJson('/api/v1/supplier-portal/asns/lookup?code=UNKNOWN-1')->assertNotFound()->assertJsonPath('code', 'ASN_NOT_FOUND');
    ocActAs($this->warehouse, $this->tenant)->getJson('/api/v1/supplier-portal/asns/lookup')->assertStatus(422);
    ocActAs($this->warehouse, $this->tenant)->getJson("/api/v1/supplier-portal/asns/{$id}/receiving?sscc=".ocSscc('000000999'))->assertNotFound()->assertJsonPath('code', 'ASN_SSCC_NOT_ON_NOTICE');
});

test('a draft cannot be looked up for receiving', function (): void {
    $order = ocAsnOrder();
    ocAsnCreate(ocAsnPayload($order, ['supplier_ddt_number' => 'DDT-DRAFT-1']))->assertCreated();

    ocActAs($this->warehouse, $this->tenant)->getJson('/api/v1/supplier-portal/asns/lookup?code=DDT-DRAFT-1')->assertNotFound();
});

test('goods receipts that quote the delivery note move the notice to receiving and then received', function (): void {
    $order = ocAsnOrder();
    [$line] = ocLines($order);
    $id = ocAsnCreate(ocAsnSimple($order, '60', ['supplier_ddt_number' => 'DDT-EVT-1', 'lines' => [['purchase_order_line_id' => $line->id, 'quantity_shipped' => '60', 'supplier_lot_number' => 'LOT-A']]]))->assertCreated()->json('data.id');
    ocAsnSubmit($id)->assertOk();

    // The bridge is registered on the goods receipt event; it is called directly here so that the other listeners of the
    // event (accounting, assets, budgets), which need a real receipt, do not run.
    expect(Event::hasListeners(GoodsReceivedEvent::class))->toBeTrue();

    $receive = function (string $quantity, string $reference) use ($order, $line): void {
        app(TenantContext::class)->runWithTenant($this->tenant, static fn () => app(AsnReceivingBridge::class)->handle(new GoodsReceivedEvent(
            receiptId: (string) Str::uuid(),
            receiptNumber: 'GR-1',
            purchaseOrderId: $order->id,
            supplierDeliveryNoteRef: $reference,
            receivedLines: [['purchase_order_line_id' => $line->id, 'quantity_received' => (float) $quantity, 'quantity_accepted' => (float) $quantity, 'lot_number' => 'LOT-A']],
            tenantId: (string) $order->tenant_id,
            companyId: (string) $order->tenant_id,
        )));
    };

    $receive('10', 'SOMETHING-ELSE');
    expect(ocActAs($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/asns/{$id}")->json('data.status'))->toBe('SUBMITTED');

    $receive('25', 'ddt-evt-1');
    $partial = ocActAs($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/asns/{$id}")->json('data');
    expect($partial['status'])->toBe('RECEIVING')->and($partial['lines'][0]['quantity_received'])->toBe('25.0000')->and($partial['receiving_started_at'])->not->toBeNull();

    $receive('35', 'DDT-EVT-1');
    $done = ocActAs($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/asns/{$id}")->json('data');
    expect($done['status'])->toBe('RECEIVED')->and($done['lines'][0]['quantity_received'])->toBe('60.0000')->and($done['received_at'])->not->toBeNull();

    $workspace = ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/workspace")->json('data.lines.0');
    expect($workspace['quantity_on_shipping_notices'])->toBe('0.0000');
});

test('a posted goods receipt can be linked to the notice explicitly', function (): void {
    $order = ocAsnOrder();
    [$line] = ocLines($order);
    $id = ocAsnCreate(ocAsnSimple($order, '30', ['lines' => [['purchase_order_line_id' => $line->id, 'quantity_shipped' => '30']]]))->assertCreated()->json('data.id');
    ocAsnSubmit($id)->assertOk();

    $receipt = app(TenantContext::class)->runWithTenant($this->tenant, static function () use ($order, $line): PurchaseReceipt {
        $receipt = PurchaseReceipt::factory()->create(['tenant_id' => $order->tenant_id, 'purchase_order_id' => $order->id]);
        PurchaseReceiptLine::factory()->create(['tenant_id' => $order->tenant_id, 'purchase_receipt_id' => $receipt->id, 'purchase_order_line_id' => $line->id, 'quantity_received' => '30', 'quantity_accepted' => '30']);

        return $receipt;
    });

    $other = app(TenantContext::class)->runWithTenant($this->tenant, fn (): PurchaseReceipt => PurchaseReceipt::factory()->create(['tenant_id' => $this->tenant->id, 'purchase_order_id' => ocAsnOrder()->id]));
    ocActAs($this->warehouse, $this->tenant)->postJson("/api/v1/supplier-portal/asns/{$id}/receipts", ['purchase_receipt_id' => $other->id])->assertStatus(422)->assertJsonPath('code', 'ASN_RECEIPT_NOT_MATCHING');
    ocActAs($this->warehouse, $this->tenant)->postJson("/api/v1/supplier-portal/asns/{$id}/receipts", [])->assertStatus(422)->assertJsonValidationErrors('purchase_receipt_id');

    ocActAs($this->warehouse, $this->tenant)->postJson("/api/v1/supplier-portal/asns/{$id}/receipts", ['purchase_receipt_id' => $receipt->id])->assertOk()->assertJsonPath('data.status', 'RECEIVED')->assertJsonPath('data.last_purchase_receipt_id', $receipt->id);
    ocActAs($this->warehouse, $this->tenant)->postJson("/api/v1/supplier-portal/asns/{$id}/receipts", ['purchase_receipt_id' => $receipt->id])->assertStatus(422)->assertJsonPath('code', 'ASN_NOT_RECEIVABLE');
});

test('a draft cannot be received', function (): void {
    $order = ocAsnOrder();
    $id = ocAsnCreate(ocAsnPayload($order))->assertCreated()->json('data.id');

    ocActAs($this->warehouse, $this->tenant)->postJson("/api/v1/supplier-portal/asns/{$id}/start-receiving")->assertNotFound();
    expect(Asn::query()->withoutGlobalScopes()->findOrFail($id)->status->value)->toBe('DRAFT');
});
