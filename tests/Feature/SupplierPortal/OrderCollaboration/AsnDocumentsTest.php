<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Modules\Procurement\Models\PurchaseOrder;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2027-06-10 08:00:00');
    $this->tenant = ocTenant();
    $this->buyer = ocMember($this->tenant, 'purchasing', 'it');
    $this->warehouse = ocMember($this->tenant, 'warehouse', 'it');
    $this->supplier = ocSupplier($this->tenant);
    $this->token = ocToken($this->tenant, $this->buyer, $this->supplier);

    // The PDF engine is replaced by a recorder: the tests check what is rendered, not the binary.
    $this->rendered = new ArrayObject;
    $this->app->instance(PdfGenerator::class, new class($this->rendered) implements PdfGenerator
    {
        public function __construct(private ArrayObject $rendered) {}

        public function render(string $view, array $data = []): string
        {
            $this->rendered[] = ['view' => $view, 'data' => $data, 'html' => view($view, $data)->render()];

            return '%PDF-1.4 fake';
        }
    });
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * A draft notice of one order with two pallets that carry the order line.
 *
 * @return array<string, mixed>
 */
function ocAsnWithUnits(): array
{
    /** @var PurchaseOrder $order */
    $order = ocOrder(test()->supplier, [['qty' => '100', 'price' => '2.5000']], 'sent', ['created_by' => test()->buyer->id]);
    $payload = ocAsnPayload($order, [
        'lines' => [['purchase_order_line_id' => ocLines($order)[0]->id, 'quantity_shipped' => '10']],
        'logistic_units' => [
            ['sscc' => ocSscc('000000001'), 'unit_type' => 'pallet', 'lines' => [['line_number' => 1, 'quantity' => '6']]],
            ['sscc' => ocSscc('000000002'), 'unit_type' => 'box', 'lines' => [['line_number' => 1, 'quantity' => '4']]],
        ],
    ]);

    return ocPortal(test()->token)->postJson('/api/v1/supplier-self-service/asns', $payload)->assertCreated()->json('data');
}

test('the supplier downloads the packing list of its notice as a PDF with the units and their packed lines', function (): void {
    $asn = ocAsnWithUnits();

    $response = ocPortal($this->token)->get("/api/v1/supplier-self-service/asns/{$asn['id']}/packing-list")->assertOk();

    expect($response->headers->get('Content-Type'))->toBe('application/pdf')
        ->and($response->headers->get('Content-Disposition'))->toContain('packing-list-ASN-2027-0001.pdf')
        ->and($this->rendered)->toHaveCount(1)
        ->and($this->rendered[0]['view'])->toBe('order-collaboration::asn-packing-list')
        ->and($this->rendered[0]['html'])->toContain('ASN-2027-0001')
        ->and($this->rendered[0]['html'])->toContain('(00) 3 ');
});

test('the SSCC label sheet holds one GS1-128 label per unit and can be limited to one unit', function (): void {
    $asn = ocAsnWithUnits();

    ocPortal($this->token)->get("/api/v1/supplier-self-service/asns/{$asn['id']}/sscc-labels")->assertOk()
        ->assertHeader('Content-Type', 'application/pdf');

    expect($this->rendered[0]['data']['labels'])->toHaveCount(2)
        ->and(substr_count($this->rendered[0]['html'], 'data:image/svg+xml;base64,'))->toBe(2);

    $this->rendered->exchangeArray([]);
    ocPortal($this->token)->get("/api/v1/supplier-self-service/asns/{$asn['id']}/sscc-labels?sscc=".ocSscc('000000002'))->assertOk();

    expect($this->rendered[0]['data']['labels'])->toHaveCount(1)
        ->and($this->rendered[0]['data']['labels'][0]['sscc'])->toBe(ocSscc('000000002'));
});

test('a supplier cannot print the documents of the notice of another supplier', function (): void {
    $asn = ocAsnWithUnits();
    $other = ocSupplier($this->tenant, 'other@example.test');
    $otherToken = ocToken($this->tenant, $this->buyer, $other);

    ocPortal($otherToken)->get("/api/v1/supplier-self-service/asns/{$asn['id']}/packing-list")->assertNotFound();
    ocPortal($otherToken)->get("/api/v1/supplier-self-service/asns/{$asn['id']}/sscc-labels")->assertNotFound();
    ocPortal($this->token)->get('/api/v1/supplier-self-service/asns/'.fake()->uuid().'/packing-list')->assertNotFound();
});

test('the warehouse downloads the documents of a submitted notice; a draft is not visible to staff', function (): void {
    $asn = ocAsnWithUnits();

    ocActAs($this->warehouse, $this->tenant)->get("/api/v1/supplier-portal/asns/{$asn['id']}/packing-list")->assertNotFound();

    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/asns/{$asn['id']}/submit")->assertOk();

    ocActAs($this->warehouse, $this->tenant)->get("/api/v1/supplier-portal/asns/{$asn['id']}/packing-list")->assertOk()
        ->assertHeader('Content-Type', 'application/pdf');
    ocActAs($this->warehouse, $this->tenant)->get("/api/v1/supplier-portal/asns/{$asn['id']}/sscc-labels")->assertOk();
});
