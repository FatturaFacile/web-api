<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\Inventory\Models\Warehouse;
use Modules\Invoicing\Models\SalesDeliveryNote;

require_once __DIR__.'/ConsignmentStockSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => csSetUp($this));

test('an agreement is created for the fiscal jurisdiction of the company with the statutory defaults', function (): void {
    $id = csAgreement($this);

    $this->getJson(CS_API.'/agreements/'.$id)->assertOk()
        ->assertJsonPath('data.fiscal_jurisdiction', 'IT_EU')
        ->assertJsonPath('data.statutory_max_days_limit', 365)
        ->assertJsonPath('data.auto_invoice_on_expiry', true)
        ->assertJsonPath('data.status', 'active')
        ->assertJsonPath('data.virtual_logical_warehouse_id', null);
});

test('the maximum stock cannot be below the minimum', function (): void {
    $this->postJson(CS_API.'/agreements', [
        'partner_id' => (string) $this->customer->id, 'direction' => 'outbound_at_customer', 'agreement_type' => 'goods_on_approval',
        'min_stock_threshold' => 10, 'max_stock_threshold' => 5,
    ])->assertStatus(422)->assertJsonPath('code', 'MAX_BELOW_MIN');
});

test('dispatching provisions the virtual warehouse and issues a DDT that does not transfer the ownership', function (): void {
    $agreementId = csAgreement($this);
    $result = csDispatch($this, $agreementId, 30, now()->toDateString());

    $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($agreementId);
    $warehouse = Warehouse::query()->findOrFail($agreement->virtual_logical_warehouse_id);
    $note = SalesDeliveryNote::query()->findOrFail($result['delivery_note_id']);

    expect($warehouse->warehouse_type)->toBe('customer_consignment')
        ->and($warehouse->legal_owner_type)->toBe('company')
        ->and($warehouse->linked_partner_id)->toBe((string) $this->customer->id)
        ->and($warehouse->name)->toContain('Cliente Deposito')
        ->and($note->type)->toBe('customer_consignment')
        ->and($note->transport_reason_code)->toBe('consignment_delivery')
        ->and($note->status)->toBe('issued')
        ->and($result['ddt_number'])->toBe($note->ddt_number)
        ->and(csOnHand($this, $this->main))->toBe(70.0)
        ->and(csOnHand($this, $warehouse))->toBe(30.0);
});

test('the dispatch creates the lot position with the 365 day deadline and quotes the DDT', function (): void {
    $agreementId = csAgreement($this);
    $result = csDispatch($this, $agreementId, 30, '2027-03-01', ['lines' => [['product_id' => (string) $this->product->id, 'quantity' => 30, 'batch_or_serial_number' => 'LOT-77', 'unit_price' => 28.5]]]);

    $lot = ConsignmentStockLotPosition::query()->where('agreement_id', $agreementId)->firstOrFail();

    expect($lot->source_ddt_number)->toBe($result['ddt_number'])
        ->and($lot->source_delivery_note_ddt_id)->toBe($result['delivery_note_id'])
        ->and($lot->delivery_date->toDateString())->toBe('2027-03-01')
        ->and($lot->statutory_1year_deadline_date->toDateString())->toBe('2028-02-29')
        ->and($lot->batch_or_serial_number)->toBe('LOT-77')
        ->and($lot->initial_delivered_qty)->toBe(30.0)
        ->and($lot->remaining_open_qty_at_partner)->toBe(30.0)
        ->and($lot->agreed_unit_price_at_delivery)->toBe(28.5)
        ->and($lot->status->value)->toBe('open');
});

test('the agreement limit of days shortens the deadline in Italy but never beyond 365', function (): void {
    $short = csAgreement($this, null, ['statutory_max_days_limit' => 90]);
    csDispatch($this, $short, 1, '2027-03-01');

    expect(ConsignmentStockLotPosition::query()->where('agreement_id', $short)->firstOrFail()->statutory_1year_deadline_date->toDateString())->toBe('2027-05-30');
});

test('the dispatch is written to the register of Art. 50 with the DDT and the partner', function (): void {
    $this->customer->forceFill(['vat_number' => 'IT01234567890'])->save();
    $agreementId = csAgreement($this);
    $result = csDispatch($this, $agreementId, 10, now()->toDateString());

    $entry = ConsignmentRegisterEntry::query()->where('agreement_id', $agreementId)->firstOrFail();

    expect($entry->entry_number)->toBe(1)
        ->and($entry->movement_type->value)->toBe('dispatch')
        ->and($entry->ddt_number)->toBe($result['ddt_number'])
        ->and($entry->quantity_loaded)->toBe(10.0)
        ->and($entry->partner_vat_number)->toBe('IT01234567890')
        ->and($entry->intrastat_section)->toBeNull()
        ->and($entry->fiscal_note)->toBe('IT_EU.DISPATCH_OUT');
});

test('a dispatch above the stock of the origin warehouse is refused and leaves nothing behind', function (): void {
    $agreementId = csAgreement($this);

    $this->postJson(CS_API.'/agreements/'.$agreementId.'/dispatch', [
        'origin_warehouse_id' => (string) $this->main->id,
        'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 500]],
    ])->assertStatus(422)->assertJsonPath('code', 'DISPATCH_REFUSED');

    expect(ConsignmentStockLotPosition::query()->count())->toBe(0)
        ->and(ConsignmentRegisterEntry::query()->count())->toBe(0)
        ->and(csOnHand($this, $this->main))->toBe(100.0);
});

test('goods on approval travel with the conto visione reason', function (): void {
    $agreementId = csAgreement($this, null, ['agreement_type' => 'goods_on_approval']);
    $result = csDispatch($this, $agreementId, 2, now()->toDateString());

    expect(SalesDeliveryNote::query()->findOrFail($result['delivery_note_id'])->transport_reason_code)->toBe('on_approval');
});

test('returning goods sends them back to the main warehouse with a return DDT and lowers the open quantity', function (): void {
    $agreementId = csAgreement($this);
    $dispatch = csDispatch($this, $agreementId, 30, now()->toDateString());
    $lotId = (string) ConsignmentStockLotPosition::query()->firstOrFail()->id;

    $response = $this->postJson(CS_API.'/agreements/'.$agreementId.'/returns', [
        'destination_warehouse_id' => (string) $this->main->id,
        'lines' => [['lot_position_id' => $lotId, 'quantity' => 5]],
    ])->assertCreated();

    $note = SalesDeliveryNote::query()->findOrFail($response->json('data.delivery_note_id'));
    $lot = ConsignmentStockLotPosition::query()->findOrFail($lotId);
    $warehouseId = (string) ConsignmentAndApprovalStockAgreement::query()->findOrFail($agreementId)->virtual_logical_warehouse_id;

    expect($note->type)->toBe('customer_consignment_return')
        ->and($note->transport_reason_code)->toBe('consignment_return')
        ->and($note->ddt_number)->not->toBe($dispatch['ddt_number'])
        ->and($lot->returned_to_main_stock_qty)->toBe(5.0)
        ->and($lot->remaining_open_qty_at_partner)->toBe(25.0)
        ->and($lot->status->value)->toBe('partially_consumed')
        ->and(csOnHand($this, $this->main))->toBe(75.0)
        ->and(csOnHand($this, $warehouseId))->toBe(25.0);

    $entry = ConsignmentRegisterEntry::query()->where('movement_type', 'return')->firstOrFail();
    expect($entry->quantity_returned)->toBe(5.0)->and($entry->ddt_number)->toBe($note->ddt_number);
});

test('returning everything closes the lot and more than what is open is refused', function (): void {
    $agreementId = csAgreement($this);
    csDispatch($this, $agreementId, 10, now()->toDateString());
    $lotId = (string) ConsignmentStockLotPosition::query()->firstOrFail()->id;

    $this->postJson(CS_API.'/agreements/'.$agreementId.'/returns', [
        'destination_warehouse_id' => (string) $this->main->id,
        'lines' => [['lot_position_id' => $lotId, 'quantity' => 11]],
    ])->assertStatus(422)->assertJsonPath('code', 'INSUFFICIENT_OPEN_QUANTITY');

    $this->postJson(CS_API.'/agreements/'.$agreementId.'/returns', [
        'destination_warehouse_id' => (string) $this->main->id,
        'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 10]],
    ])->assertCreated();

    $lot = ConsignmentStockLotPosition::query()->findOrFail($lotId);
    expect($lot->status->value)->toBe('closed')->and($lot->closed_at)->not->toBeNull()->and(csOnHand($this, $this->main))->toBe(100.0);
});

test('a return needs the destination warehouse of an active consignment', function (): void {
    $agreementId = csAgreement($this);
    csDispatch($this, $agreementId, 10, now()->toDateString());

    $this->postJson(CS_API.'/agreements/'.$agreementId.'/returns', [
        'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 1]],
    ])->assertStatus(422)->assertJsonPath('code', 'DESTINATION_WAREHOUSE_REQUIRED');
});

test('the passive consignment books the supplier goods without a DDT of ours and quotes the DDT of the supplier', function (): void {
    $supplier = csSupplier($this);
    $agreementId = csAgreement($this, $supplier, ['direction' => 'inbound_from_supplier']);

    $this->postJson(CS_API.'/agreements/'.$agreementId.'/dispatch', [
        'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 40]],
    ])->assertStatus(422)->assertJsonPath('code', 'SUPPLIER_DDT_REQUIRED');

    $result = csDispatch($this, $agreementId, 40, now()->toDateString(), ['supplier_ddt_number' => 'FORN-DDT-991']);
    $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($agreementId);
    $warehouse = Warehouse::query()->findOrFail($agreement->virtual_logical_warehouse_id);
    $lot = ConsignmentStockLotPosition::query()->firstOrFail();

    expect($result['delivery_note_id'])->toBeNull()
        ->and($warehouse->warehouse_type)->toBe('vendor_consignment')
        ->and($warehouse->legal_owner_type)->toBe('vendor')
        ->and(csOnHand($this, $warehouse))->toBe(40.0)
        ->and($lot->source_ddt_number)->toBe('FORN-DDT-991')
        ->and($lot->source_delivery_note_ddt_id)->toBeNull()
        ->and(SalesDeliveryNote::query()->count())->toBe(0);
});

test('an agreement with lot positions cannot be deleted or changed structurally', function (): void {
    $agreementId = csAgreement($this);
    csDispatch($this, $agreementId, 5, now()->toDateString());

    $this->deleteJson(CS_API.'/agreements/'.$agreementId)->assertStatus(422)->assertJsonPath('code', 'AGREEMENT_HAS_LOTS');
    $this->putJson(CS_API.'/agreements/'.$agreementId, ['direction' => 'inbound_from_supplier'])->assertStatus(422)->assertJsonPath('code', 'AGREEMENT_HAS_LOTS');
    $this->putJson(CS_API.'/agreements/'.$agreementId, ['status' => 'terminated'])->assertStatus(422)->assertJsonPath('code', 'AGREEMENT_HAS_OPEN_LOTS');
    $this->putJson(CS_API.'/agreements/'.$agreementId, ['auto_invoice_on_expiry' => false, 'min_stock_threshold' => 2])->assertOk()->assertJsonPath('data.auto_invoice_on_expiry', false);
});

test('an agreement without lot positions can be deleted', function (): void {
    $agreementId = csAgreement($this);

    $this->deleteJson(CS_API.'/agreements/'.$agreementId)->assertOk();
    $this->getJson(CS_API.'/agreements/'.$agreementId)->assertNotFound();
});
