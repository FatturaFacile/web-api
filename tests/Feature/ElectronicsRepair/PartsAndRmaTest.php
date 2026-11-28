<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ElectronicsRepair\Models\RmaClaim;
use Modules\ElectronicsRepair\Models\TicketPart;

require_once __DIR__.'/ElectronicsRepairSupport.php';

uses(RefreshDatabase::class);

test('a part variant is kept per device model and quality tier with its drawer stock and prices', function (): void {
    erSetUp($this);

    $this->postJson(ER_API.'/parts', [
        'sku' => 'OEM-IP13', 'part_name' => 'Display OEM', 'device_model' => 'iPhone 13', 'quality_tier' => 'OEM_ServicePack', 'drawer_bin' => 'A1',
        'stock_quantity' => 2, 'reorder_level' => 1, 'retail_price' => 149, 'b2b_price' => 120, 'supplier_warranty_months' => 24,
    ])->assertCreated()
        ->assertJsonPath('data.quality_tier', 'OEM_ServicePack')
        ->assertJsonPath('data.retail_price', '149.00')
        ->assertJsonPath('data.low_stock', false)
        ->assertJsonPath('data.supplier_warranty_months', 24);
    erVariant($this, ['sku' => 'INC-IP13', 'barcode' => '333', 'quality_tier' => 'InCell_Aftermarket', 'stock_quantity' => 1, 'reorder_level' => 2]);

    $this->getJson(ER_API.'/parts?quality_tier=InCell_Aftermarket')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.low_stock', true);
    $this->getJson(ER_API.'/parts?low_stock=1')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(ER_API.'/parts?search=oem')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.sku', 'OEM-IP13');
});

test('a quality tier outside the five grades and a duplicate SKU are refused', function (): void {
    erSetUp($this);
    erVariant($this);

    $this->postJson(ER_API.'/parts', ['sku' => 'X', 'part_name' => 'X', 'device_model' => 'M', 'quality_tier' => 'Cheap', 'retail_price' => 1, 'b2b_price' => 1])
        ->assertUnprocessable()->assertJsonValidationErrors(['quality_tier']);
    $this->postJson(ER_API.'/parts', ['sku' => 'OLED-IP13', 'part_name' => 'X', 'device_model' => 'M', 'quality_tier' => 'SoftOLED', 'retail_price' => 1, 'b2b_price' => 1])
        ->assertUnprocessable()->assertJsonValidationErrors(['sku']);
});

test('the drawer stock is received and corrected but never below zero', function (): void {
    erSetUp($this);
    $variant = erVariant($this, ['stock_quantity' => 2]);

    $this->postJson(ER_API.'/parts/'.$variant->id.'/stock', ['delta' => 5])->assertOk()->assertJsonPath('data.stock_quantity', 7);
    $this->postJson(ER_API.'/parts/'.$variant->id.'/stock', ['delta' => -8])->assertUnprocessable()->assertJsonPath('code', 'stock_below_zero');
    $this->postJson(ER_API.'/parts/'.$variant->id.'/stock', ['delta' => 0])->assertUnprocessable()->assertJsonValidationErrors(['delta']);
});

test('a part is fitted by its scanned barcode with the B2B price for a dealer ticket', function (): void {
    erSetUp($this);
    erVariant($this);
    $dealerId = (string) $this->postJson(ER_API.'/dealers', ['name' => 'Phone Point'])->assertCreated()->json('data.id');
    $retail = erTicket($this);
    $b2b = erTicket($this, ['b2b_dealer_account_id' => $dealerId]);

    $this->postJson(ER_API.'/tickets/'.$retail->id.'/parts', ['barcode' => '8001234567890', 'quantity' => 2])
        ->assertCreated()->assertJsonPath('data.unit_price', '89.00')->assertJsonPath('data.line_total', '178.00')->assertJsonPath('data.quality_tier', 'SoftOLED');
    $this->postJson(ER_API.'/tickets/'.$b2b->id.'/parts', ['barcode' => '8001234567890'])->assertCreated()->assertJsonPath('data.unit_price', '70.00');
    $this->postJson(ER_API.'/tickets/'.$retail->id.'/parts', ['barcode' => 'unknown'])->assertNotFound()->assertJsonPath('code', 'part_not_found');
    $this->postJson(ER_API.'/tickets/'.$retail->id.'/parts', ['barcode' => '8001234567890', 'quantity' => 9])->assertUnprocessable()->assertJsonPath('code', 'insufficient_stock');
    $this->postJson(ER_API.'/tickets/'.$retail->id.'/parts', [])->assertUnprocessable()->assertJsonValidationErrors(['barcode']);
});

test('a fitted part can be removed until its stock is deducted', function (): void {
    erSetUp($this);
    erVariant($this);
    $ticket = erTicket($this);
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_progress'])->assertOk();
    $partId = (string) $this->postJson(ER_API.'/tickets/'.$ticket->id.'/parts', ['barcode' => '8001234567890'])->json('data.id');

    $this->deleteJson(ER_API.'/ticket-parts/'.$partId)->assertOk();
    expect(TicketPart::query()->count())->toBe(0);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/parts', ['barcode' => '8001234567890'])->assertCreated();
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => erChecklist()])->assertOk();
    $deducted = TicketPart::query()->firstOrFail();
    $this->deleteJson(ER_API.'/ticket-parts/'.$deducted->id)->assertUnprocessable()->assertJsonPath('code', 'part_deducted');
});

test('a defective part opens the supplier RMA, which moves from open to shipped to credited', function (): void {
    erSetUp($this);
    erVariant($this);
    $ticket = erTicket($this);
    $partId = (string) $this->postJson(ER_API.'/tickets/'.$ticket->id.'/parts', ['barcode' => '8001234567890', 'serial_or_batch' => 'LOT-9'])->json('data.id');

    $claimId = (string) $this->postJson(ER_API.'/ticket-parts/'.$partId.'/defective', ['note' => 'dead pixels'])
        ->assertCreated()
        ->assertJsonPath('data.rma_number', 'RMA-2028-000001')
        ->assertJsonPath('data.supplier_name', 'Parts Srl')
        ->assertJsonPath('data.status', 'OPEN')
        ->assertJsonPath('data.reason', 'dead pixels')
        ->json('data.id');
    $this->postJson(ER_API.'/ticket-parts/'.$partId.'/defective', [])->assertUnprocessable()->assertJsonPath('code', 'rma_exists');
    expect(TicketPart::query()->findOrFail($partId)->is_defective)->toBeTrue();

    $this->putJson(ER_API.'/rma-claims/'.$claimId, ['status' => 'SHIPPED', 'tracking_code' => 'TRK123'])
        ->assertOk()->assertJsonPath('data.status', 'SHIPPED')->assertJsonPath('data.tracking_code', 'TRK123');
    expect(RmaClaim::query()->findOrFail($claimId)->shipped_at)->not->toBeNull();

    $this->putJson(ER_API.'/rma-claims/'.$claimId, ['status' => 'CREDITED', 'credit_note_reference' => 'CN-77', 'credit_amount' => 89])
        ->assertOk()->assertJsonPath('data.status', 'CREDITED')->assertJsonPath('data.credit_amount', '89.00');
    $this->putJson(ER_API.'/rma-claims/'.$claimId, ['status' => 'REJECTED'])->assertUnprocessable()->assertJsonPath('code', 'rma_closed');

    $this->getJson(ER_API.'/rma-claims')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.ticket_number', 'RP-2028-000001');
    $this->getJson(ER_API.'/dashboard/stats')->assertJsonPath('data.open_rma', 0);
});

test('a defective part is not deducted from the stock when the repair is completed', function (): void {
    erSetUp($this);
    $variant = erVariant($this);
    $ticket = erTicket($this);
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_progress'])->assertOk();
    $partId = (string) $this->postJson(ER_API.'/tickets/'.$ticket->id.'/parts', ['barcode' => '8001234567890'])->json('data.id');
    $this->postJson(ER_API.'/ticket-parts/'.$partId.'/defective', [])->assertCreated();

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => erChecklist()])->assertOk();

    expect($variant->refresh()->stock_quantity)->toBe(3);
});

test('the parts and the claims of another company are out of reach', function (): void {
    erSetUp($this);
    $variant = erVariant($this);

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->getJson(ER_API.'/parts')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson(ER_API.'/parts/'.$variant->id.'/stock', ['delta' => 1])->assertNotFound();
    $this->putJson(ER_API.'/parts/'.$variant->id, ['sku' => 'Z', 'part_name' => 'Z', 'device_model' => 'Z', 'quality_tier' => 'SoftOLED', 'retail_price' => 1, 'b2b_price' => 1])->assertNotFound();
});
