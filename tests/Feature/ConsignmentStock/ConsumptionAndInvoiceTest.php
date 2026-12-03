<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Procurement\Models\PurchaseOrder;

require_once __DIR__.'/ConsignmentStockSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => csSetUp($this));

/**
 * Two deliveries of 10 pieces: the older (DDT 1) and the newer (DDT 2).
 *
 * @return array{agreement: string, first: array<string, mixed>, second: array<string, mixed>}
 */
function csTwoDeliveries(object $test): array
{
    $agreement = csAgreement($test);

    return [
        'agreement' => $agreement,
        'first' => csDispatch($test, $agreement, 10, now()->subDays(40)->toDateString()),
        'second' => csDispatch($test, $agreement, 10, now()->subDays(10)->toDateString()),
    ];
}

test('a direct consumption is allocated FIFO against the oldest DDT and invoiced citing every DDT on its line', function (): void {
    $set = csTwoDeliveries($this);

    $response = $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 14]],
    ])->assertCreated();

    $response->assertJsonPath('data.declaration_type', 'periodic_declaration')
        ->assertJsonPath('data.generated_document_type', 'sales_invoice')
        ->assertJsonPath('data.lines.0.consumed_qty', 14)
        ->assertJsonCount(2, 'data.lines.0.allocations');

    $lots = ConsignmentStockLotPosition::query()->where('agreement_id', $set['agreement'])->orderBy('delivery_date')->get();
    expect($lots[0]->status->value)->toBe('closed')
        ->and($lots[0]->consumed_invoiced_qty)->toBe(10.0)
        ->and($lots[0]->remaining_open_qty_at_partner)->toBe(0.0)
        ->and($lots[1]->status->value)->toBe('partially_consumed')
        ->and($lots[1]->consumed_invoiced_qty)->toBe(4.0)
        ->and($lots[1]->remaining_open_qty_at_partner)->toBe(6.0);

    $invoice = SalesInvoice::query()->with('items')->findOrFail($response->json('data.generated_document_id'));
    $descriptions = $invoice->items->pluck('description')->implode(' | ');

    expect($invoice->status)->toBe('draft')
        ->and($invoice->contact_id)->toBe((string) $this->customer->id)
        ->and($invoice->items)->toHaveCount(2)
        ->and((float) $invoice->items[0]->quantity)->toBe(10.0)
        ->and((float) $invoice->items[1]->quantity)->toBe(4.0)
        ->and($descriptions)->toContain($set['first']['ddt_number'])->toContain($set['second']['ddt_number'])
        ->and((float) $invoice->total_net)->toBe(420.0);
});

test('the consumption discharges the virtual warehouse and writes the register', function (): void {
    $set = csTwoDeliveries($this);
    $warehouseId = (string) ConsignmentAndApprovalStockAgreement::query()->findOrFail($set['agreement'])->virtual_logical_warehouse_id;

    $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 14]],
    ])->assertCreated();

    $entries = ConsignmentRegisterEntry::query()->where('movement_type', 'consumption')->orderBy('entry_number')->get();

    expect(csOnHand($this, $warehouseId))->toBe(6.0)
        ->and($entries)->toHaveCount(2)
        ->and($entries[0]->ddt_number)->toBe($set['first']['ddt_number'])
        ->and($entries[0]->quantity_unloaded)->toBe(10.0)
        ->and($entries[1]->ddt_number)->toBe($set['second']['ddt_number'])
        ->and($entries[1]->quantity_unloaded)->toBe(4.0)
        ->and($entries[1]->invoice_id)->not->toBeNull()
        ->and($entries[1]->fiscal_note)->toBe('IT_EU.CONSUMPTION');
});

test('consuming more than what is open at the partner is refused without changing anything', function (): void {
    $set = csTwoDeliveries($this);

    $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 21]],
    ])->assertStatus(422)->assertJsonPath('code', 'INSUFFICIENT_OPEN_QUANTITY');

    expect(ConsignmentConsumptionDeclaration::query()->count())->toBe(0)
        ->and(SalesInvoice::query()->count())->toBe(0)
        ->and((float) ConsignmentStockLotPosition::query()->sum('remaining_open_qty_at_partner'))->toBe(20.0);
});

test('the inventory by difference calculates the consumed quantity from the shelf count', function (): void {
    $set = csTwoDeliveries($this);

    $response = $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption', [
        'mode' => 'shelf_difference', 'lines' => [['product_id' => (string) $this->product->id, 'counted_remaining_qty' => 12]],
    ])->assertCreated();

    $response->assertJsonPath('data.declaration_type', 'shelf_difference_inventory')
        ->assertJsonPath('data.lines.0.remaining_open_qty', 20)
        ->assertJsonPath('data.lines.0.counted_remaining_qty', 12)
        ->assertJsonPath('data.lines.0.consumed_qty', 8);

    expect((float) ConsignmentStockLotPosition::query()->sum('remaining_open_qty_at_partner'))->toBe(12.0);

    $invoice = SalesInvoice::query()->with('items')->findOrFail($response->json('data.generated_document_id'));
    expect($invoice->items)->toHaveCount(1)
        ->and((float) $invoice->items[0]->quantity)->toBe(8.0)
        ->and($invoice->items[0]->description)->toContain($set['first']['ddt_number']);
});

test('a shelf count above the book balance is refused', function (): void {
    $set = csTwoDeliveries($this);

    $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption', [
        'mode' => 'shelf_difference', 'lines' => [['product_id' => (string) $this->product->id, 'counted_remaining_qty' => 25]],
    ])->assertStatus(422)->assertJsonPath('code', 'COUNT_EXCEEDS_OPEN_QUANTITY');
});

test('a shelf count equal to the book balance consumes nothing', function (): void {
    $set = csTwoDeliveries($this);

    $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption', [
        'mode' => 'shelf_difference', 'lines' => [['product_id' => (string) $this->product->id, 'counted_remaining_qty' => 20]],
    ])->assertStatus(422)->assertJsonPath('code', 'NOTHING_CONSUMED');
});

test('the preview shows the FIFO attribution without posting anything', function (): void {
    $set = csTwoDeliveries($this);

    $response = $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption/preview', [
        'mode' => 'shelf_difference', 'lines' => [['product_id' => (string) $this->product->id, 'counted_remaining_qty' => 5]],
    ])->assertOk();

    $response->assertJsonPath('data.declaration_id', null)
        ->assertJsonPath('data.generated_document_id', null)
        ->assertJsonPath('data.lines.0.consumed_qty', 15)
        ->assertJsonPath('data.lines.0.allocations.0.ddt_number', $set['first']['ddt_number'])
        ->assertJsonPath('data.lines.0.allocations.0.quantity', 10)
        ->assertJsonPath('data.lines.0.allocations.1.ddt_number', $set['second']['ddt_number'])
        ->assertJsonPath('data.lines.0.allocations.1.quantity', 5)
        ->assertJsonPath('data.total_net', 450);

    expect(ConsignmentConsumptionDeclaration::query()->count())->toBe(0)
        ->and(SalesInvoice::query()->count())->toBe(0)
        ->and((float) ConsignmentStockLotPosition::query()->sum('remaining_open_qty_at_partner'))->toBe(20.0);
});

test('the consumption that takes the stock to the minimum raises a replenishment alert up to the maximum', function (): void {
    $agreement = csAgreement($this, null, ['min_stock_threshold' => 5, 'max_stock_threshold' => 20]);
    csDispatch($this, $agreement, 20, now()->toDateString());

    $this->postJson(CS_API.'/agreements/'.$agreement.'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 16]],
    ])->assertCreated()
        ->assertJsonPath('data.replenishment_alerts.0.remaining_qty', 4)
        ->assertJsonPath('data.replenishment_alerts.0.suggested_qty', 16);

    $this->getJson(CS_API.'/replenishment-suggestions')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.suggested_qty', 16)
        ->assertJsonPath('data.0.agreement_id', $agreement);
});

test('the one-click restock of an active consignment dispatches the suggested quantity with a new DDT', function (): void {
    $agreement = csAgreement($this, null, ['min_stock_threshold' => 5, 'max_stock_threshold' => 20]);
    csDispatch($this, $agreement, 20, now()->toDateString());
    $this->postJson(CS_API.'/agreements/'.$agreement.'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 16]],
    ])->assertCreated();

    $this->postJson(CS_API.'/agreements/'.$agreement.'/replenish', [
        'origin_warehouse_id' => (string) $this->main->id,
        'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 16]],
    ])->assertCreated()->assertJsonPath('data.purchase_order_id', null);

    expect((float) ConsignmentStockLotPosition::query()->where('agreement_id', $agreement)->sum('remaining_open_qty_at_partner'))->toBe(20.0)
        ->and(ConsignmentStockLotPosition::query()->where('agreement_id', $agreement)->count())->toBe(2);

    $this->getJson(CS_API.'/replenishment-suggestions')->assertOk()->assertJsonCount(0, 'data');
});

test('the passive consignment drafts a purchase order citing the DDT of the supplier', function (): void {
    $supplier = csSupplier($this);
    $agreement = csAgreement($this, $supplier, ['direction' => 'inbound_from_supplier']);
    csDispatch($this, $agreement, 40, now()->subDays(5)->toDateString(), ['supplier_ddt_number' => 'FORN-DDT-991']);
    $warehouseId = (string) ConsignmentAndApprovalStockAgreement::query()->findOrFail($agreement)->virtual_logical_warehouse_id;

    $response = $this->postJson(CS_API.'/agreements/'.$agreement.'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 15]],
    ])->assertCreated();

    $response->assertJsonPath('data.generated_document_type', 'purchase_order');
    $order = PurchaseOrder::query()->findOrFail($response->json('data.generated_document_id'));

    expect($order->status)->toBe('draft')
        ->and((string) $order->notes)->toContain('FORN-DDT-991')
        ->and(csOnHand($this, $warehouseId))->toBe(25.0);

    $entry = ConsignmentRegisterEntry::query()->where('movement_type', 'consumption')->firstOrFail();
    expect($entry->ddt_number)->toBe('FORN-DDT-991')->and($entry->direction->value)->toBe('inbound_from_supplier');
});

test('a partner without the supplier record cannot be drafted a purchase order', function (): void {
    $agreement = csAgreement($this, $this->customer, ['direction' => 'inbound_from_supplier']);
    csDispatch($this, $agreement, 10, now()->toDateString(), ['supplier_ddt_number' => 'X-1']);

    $this->postJson(CS_API.'/agreements/'.$agreement.'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 3]],
    ])->assertStatus(422)->assertJsonPath('code', 'NO_SUPPLIER_FOR_PARTNER');

    expect((float) ConsignmentStockLotPosition::query()->sum('remaining_open_qty_at_partner'))->toBe(10.0);
});

test('forcing the invoice of a lot bills everything that is still open on it', function (): void {
    $set = csTwoDeliveries($this);
    $lot = ConsignmentStockLotPosition::query()->where('agreement_id', $set['agreement'])->orderBy('delivery_date')->firstOrFail();

    $response = $this->postJson(CS_API.'/lots/'.$lot->id.'/force-invoice')->assertCreated();

    $response->assertJsonPath('data.generated_document_type', 'sales_invoice')->assertJsonPath('data.lot.status', 'closed');
    $invoice = SalesInvoice::query()->with('items')->findOrFail($response->json('data.generated_document_id'));

    expect((float) $invoice->items[0]->quantity)->toBe(10.0)->and($invoice->items[0]->description)->toContain($set['first']['ddt_number']);

    $this->postJson(CS_API.'/lots/'.$lot->id.'/force-invoice')->assertStatus(422)->assertJsonPath('code', 'LOT_NOT_OPEN');
});

test('the declarations are listed with the allocation of every row', function (): void {
    $set = csTwoDeliveries($this);
    $this->postJson(CS_API.'/agreements/'.$set['agreement'].'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 3]],
    ])->assertCreated();

    $this->getJson(CS_API.'/declarations?agreement_id='.$set['agreement'])->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.declaration_type', 'periodic_declaration')
        ->assertJsonPath('data.0.consumed_lines.0.ddt_number', $set['first']['ddt_number'])
        ->assertJsonPath('data.0.reported_by_user_id', (string) $this->actor->id);
});
