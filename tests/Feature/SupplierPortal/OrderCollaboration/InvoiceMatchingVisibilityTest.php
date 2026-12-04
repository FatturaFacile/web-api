<?php

declare(strict_types=1);

use App\Models\PassiveInvoice;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\ThreeWayMatchLog;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2027-06-10 08:00:00');
    $this->tenant = ocTenant();
    $this->buyer = ocMember($this->tenant, 'purchasing', 'it');
    $this->supplier = ocSupplier($this->tenant);
    $this->token = ocToken($this->tenant, $this->buyer, $this->supplier);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An order of two lines (100 x 2.50 and 40 x 10.00) with the invoice the supplier sent for it through the portal.
 *
 * @return array{order: PurchaseOrder, invoice: string}
 */
function ocInvoicedOrder(object $test, ?string $token = null): array
{
    $order = ocOrder($test->supplier, [['qty' => '100', 'price' => '2.5000', 'received' => '60'], ['qty' => '40', 'price' => '10.0000']], 'sent', ['created_by' => $test->buyer->id]);
    $created = ocPortal($token ?? $test->token)->post('/api/v1/supplier-self-service/invoices', [
        'invoice_number' => 'F-MATCH-1', 'date' => '2027-06-09', 'total_net' => '250', 'total_tax' => '55', 'total_amount' => '305',
        'purchase_order_id' => $order->id, 'file' => UploadedFile::fake()->create('f.pdf', 20, 'application/pdf'),
    ], ['Accept' => 'application/json'])->assertCreated()->json('data');

    return ['order' => $order, 'invoice' => (string) $created['id']];
}

test('an invoice that is not tied to an order has no matching view', function (): void {
    $created = ocPortal($this->token)->post('/api/v1/supplier-self-service/invoices', [
        'invoice_number' => 'F-FREE-1', 'date' => '2027-06-09', 'total_amount' => '100', 'file' => UploadedFile::fake()->create('f.pdf', 20, 'application/pdf'),
    ], ['Accept' => 'application/json'])->assertCreated()->json('data');

    ocPortal($this->token)->getJson('/api/v1/supplier-self-service/invoices/'.$created['id'])->assertOk()->assertJsonPath('data.matching', null);
});

test('the supplier sees the quantities of every order line against what was received and invoiced, read only', function (): void {
    ['order' => $order, 'invoice' => $invoice] = ocInvoicedOrder($this);
    [$first, $second] = ocLines($order);
    PurchaseOrderLine::query()->whereKey($first->id)->update(['quantity_invoiced' => '60']);

    $matching = ocPortal($this->token)->getJson('/api/v1/supplier-self-service/invoices/'.$invoice)->assertOk()->json('data.matching');

    expect($matching['purchase_order_id'])->toBe((string) $order->id)
        ->and($matching['totals'])->toBeNull()
        ->and($matching['lines'])->toHaveCount(2)
        ->and($matching['lines'][0])->toMatchArray([
            'line_number' => 1, 'unit_price' => '2.5000', 'quantity_ordered' => '100.0000', 'quantity_received' => '60.0000',
            'quantity_invoiced' => '60.0000', 'quantity_to_invoice' => '0.0000', 'quantity_over_invoiced' => '0.0000', 'received_value' => '150.00', 'flags' => [],
        ])
        ->and($matching['lines'][1]['flags'])->toBe(['not_received'])
        ->and($matching['lines'][1]['quantity_received'])->toBe('0.0000');
});

test('invoicing beyond what was received or ordered is flagged per line', function (): void {
    ['order' => $order, 'invoice' => $invoice] = ocInvoicedOrder($this);
    [$first, $second] = ocLines($order);
    PurchaseOrderLine::query()->whereKey($first->id)->update(['quantity_invoiced' => '80']);
    PurchaseOrderLine::query()->whereKey($second->id)->update(['quantity_received' => '50', 'quantity_invoiced' => '50']);

    $lines = ocPortal($this->token)->getJson('/api/v1/supplier-self-service/invoices/'.$invoice)->assertOk()->json('data.matching.lines');

    expect($lines[0]['flags'])->toBe(['invoiced_beyond_received'])
        ->and($lines[0]['quantity_over_invoiced'])->toBe('20.0000')
        ->and($lines[1]['flags'])->toBe(['invoiced_beyond_received', 'invoiced_beyond_ordered'])
        ->and($lines[1]['quantity_to_invoice'])->toBe('0.0000');
});

test('the match result is shown without tolerances, approvers or override reasons', function (): void {
    ['order' => $order, 'invoice' => $invoice] = ocInvoicedOrder($this);
    $receipt = app(TenantContext::class)->runWithTenant($this->tenant, fn (): PurchaseReceipt => PurchaseReceipt::factory()->create(['tenant_id' => $this->tenant->id, 'purchase_order_id' => $order->id]));
    app(TenantContext::class)->runWithTenant($this->tenant, function () use ($order, $receipt, $invoice): void {
        ThreeWayMatchLog::create([
            'tenant_id' => $this->tenant->id, 'purchase_order_id' => $order->id, 'purchase_receipt_id' => $receipt->id, 'passive_invoice_id' => $invoice,
            'match_status' => 'price_variance', 'po_total_amount' => '650.00', 'grn_total_amount' => '150.00', 'invoice_total_amount' => '250.00',
            'variance_amount' => '100.00', 'variance_percentage' => '66.67', 'tolerance_percent' => '2', 'tolerance_amount' => '5',
            'discrepancy_details' => [['issue' => 'internal']], 'override_reason' => 'internal note', 'evaluated_at' => now(),
        ]);
        PassiveInvoice::query()->whereKey($invoice)->update(['match_status' => 'price_variance']);
    });

    $response = ocPortal($this->token)->getJson('/api/v1/supplier-self-service/invoices/'.$invoice)->assertOk();
    $matching = $response->json('data.matching');

    expect($matching['status'])->toBe('price_variance')
        ->and($matching['totals'])->toBe(['ordered_value' => '650.00', 'received_value' => '150.00', 'invoice_net' => '250.00', 'variance_amount' => '100.00', 'variance_percentage' => '66.67'])
        ->and($matching['evaluated_at'])->not->toBeNull()
        ->and(json_encode($matching))->not->toContain('tolerance')->not->toContain('override')->not->toContain('internal');
});

test('another supplier cannot read the matching view of the invoice', function (): void {
    ['invoice' => $invoice] = ocInvoicedOrder($this);
    $other = ocSupplier($this->tenant, 'other@example.test');
    $otherToken = ocToken($this->tenant, $this->buyer, $other);

    ocPortal($otherToken)->getJson('/api/v1/supplier-self-service/invoices/'.$invoice)->assertNotFound();
});
