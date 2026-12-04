<?php

declare(strict_types=1);

use App\Models\PosSale;
use App\Models\PosSaleItem;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Http;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Infrastructure\Transport\ProtocolBuilderRegistry;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

require_once __DIR__.'/FiscalPrintersSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fpSetUp($this);
});

test('an Italian sale is emitted on the RT with VAT departments, numbers and the raw payload', function (): void {
    $id = fpDevice($this);

    $first = $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertCreated()
        ->assertJsonPath('data.document_type', 'SaleReceipt')
        ->assertJsonPath('data.transmission_status', 'Simulated')
        ->assertJsonPath('data.z_closure_number', 1)
        ->assertJsonPath('data.receipt_progressive_number', 1)
        ->assertJsonPath('data.total_amount', '16.36')
        ->assertJsonPath('data.cash_amount', '16.36')
        ->assertJsonPath('data.electronic_amount', '0.00')
        ->assertJsonPath('data.cash_rounding_delta', '0.00')
        ->assertJsonPath('data.vat_breakdown.0.rate', '22.00')
        ->assertJsonPath('data.vat_breakdown.0.department', 1)
        ->assertJsonPath('data.vat_breakdown.1.department', 4)
        ->assertJsonPath('data.device.driver_protocol', 'EpsonFiscalXml')
        ->assertJsonPath('data.voided', false);

    expect($first->json('data.raw_request_payload'))->toContain('printRecItem')->toContain('department="4"')->and($first->json('data.raw_device_response'))->toContain('<fiscalReceiptNumber>1</fiscalReceiptNumber>');

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertCreated()->assertJsonPath('data.receipt_progressive_number', 2)->assertJsonPath('data.z_closure_number', 1);

    $this->getJson(FP_API.'/devices/'.$id)->assertJsonPath('data.status', 'Online');
});

test('the cash and electronic split and the lottery code are recorded on an Italian receipt', function (): void {
    $id = fpDevice($this);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['electronic_amount' => '10.00', 'lottery_code' => 'ABCD1234', 'customer_tax_id' => 'rssmra80a01h501u']))->assertCreated()
        ->assertJsonPath('data.cash_amount', '6.36')
        ->assertJsonPath('data.electronic_amount', '10.00')
        ->assertJsonPath('data.lottery_code', 'ABCD1234')
        ->assertJsonPath('data.customer_tax_id_for_invoice', 'RSSMRA80A01H501U')
        ->assertJsonPath('data.raw_request_payload', fn (string $payload): bool => str_contains($payload, 'codeType="CODE128" code="ABCD1234"') && str_contains($payload, 'paymentType="2"'));
});

test('the fiscal rules of Italy refuse a wrong lottery code, a tender mismatch and an unknown VAT rate', function (): void {
    $id = fpDevice($this);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['electronic_amount' => '10.00', 'lottery_code' => 'abcd1234']))->assertUnprocessable()->assertJsonValidationErrors(['lottery_code']);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lottery_code' => 'ABCD1234']))->assertUnprocessable()->assertJsonValidationErrors(['lottery_code']);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['cash_amount' => '5.00', 'electronic_amount' => '5.00']))->assertUnprocessable()->assertJsonValidationErrors(['cash_amount']);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['customer_tax_id' => '123']))->assertUnprocessable()->assertJsonValidationErrors(['customer_tax_id']);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'X', 'quantity' => 1, 'unit_price' => '1.00', 'tax_rate' => 21]]]))->assertUnprocessable()->assertJsonValidationErrors(['lines']);
    $this->postJson(FP_API.'/receipts', ['fiscal_device_id' => $id])->assertUnprocessable()->assertJsonValidationErrors(['lines']);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'X', 'quantity' => 0, 'unit_price' => '1.00', 'tax_rate' => 22]]]))->assertUnprocessable()->assertJsonValidationErrors(['lines.0.quantity']);

    expect(FiscalReceiptEmission::query()->count())->toBe(0);
});

test('a zero-rated line is booked under its exemption nature', function (): void {
    $id = fpDevice($this);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'Libro', 'quantity' => 1, 'unit_price' => '20.00', 'tax_rate' => 0, 'vat_nature' => 'N2.2'], ['description' => 'Servizio', 'quantity' => 1, 'unit_price' => '5.00', 'tax_rate' => 0]]]))->assertCreated()
        ->assertJsonPath('data.vat_breakdown.0.nature', 'N2')->assertJsonPath('data.vat_breakdown.0.department', 6)
        ->assertJsonPath('data.vat_breakdown.1.nature', 'N4')->assertJsonPath('data.vat_breakdown.1.department', 8);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'X', 'quantity' => 1, 'unit_price' => '1.00', 'tax_rate' => 0, 'vat_nature' => 'N9']]]))->assertUnprocessable()->assertJsonValidationErrors(['lines.0.vat_nature']);
});

test('a Swiss receipt rounds only the cash share to 5 Rappen and records the delta', function (): void {
    $id = fpSwissDevice($this);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'Käse', 'quantity' => 1, 'unit_price' => '12.34', 'tax_rate' => 8.1]], 'electronic_amount' => '5.00']))->assertCreated()
        ->assertJsonPath('data.total_amount', '13.34')
        ->assertJsonPath('data.electronic_amount', '5.00')
        ->assertJsonPath('data.cash_amount', '8.35')
        ->assertJsonPath('data.cash_rounding_delta', '0.01')
        ->assertJsonPath('data.transmission_status', 'Simulated')
        ->assertJsonPath('data.vat_breakdown.0.vat', '1.00')
        ->assertJsonPath('data.vat_breakdown.0.department', null);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'Käse', 'quantity' => 1, 'unit_price' => '12.34', 'tax_rate' => 8.1]], 'electronic_amount' => '13.34']))->assertCreated()
        ->assertJsonPath('data.cash_amount', '0.00')->assertJsonPath('data.cash_rounding_delta', '0.00')->assertJsonPath('data.receipt_progressive_number', 2);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'Brot', 'quantity' => 1, 'unit_price' => '3.00', 'tax_rate' => 2.6]]]))->assertCreated()
        ->assertJsonPath('data.total_amount', '3.08')->assertJsonPath('data.cash_amount', '3.10')->assertJsonPath('data.cash_rounding_delta', '0.02');

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lines' => [['description' => 'X', 'quantity' => 1, 'unit_price' => '1.00', 'tax_rate' => 7.7]]]))->assertUnprocessable()->assertJsonValidationErrors(['lines']);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id, ['lottery_code' => 'ABCD1234']))->assertUnprocessable()->assertJsonValidationErrors(['lottery_code']);
});

test('the preview shows the totals, the rounding and the payload without recording anything', function (): void {
    $id = fpSwissDevice($this);

    $this->postJson(FP_API.'/receipts/preview', fpReceiptPayload($id, ['lines' => [['description' => 'Käse', 'quantity' => 1, 'unit_price' => '12.34', 'tax_rate' => 8.1]], 'electronic_amount' => '5.00']))->assertOk()
        ->assertJsonPath('data.cash_amount', '8.35')
        ->assertJsonPath('data.cash_rounding_delta', '0.01')
        ->assertJsonPath('data.cash_rounding_step', '0.05')
        ->assertJsonPath('data.uid_mwst', 'CHE-109.322.551 MWST')
        ->assertJsonPath('data.payload_format', 'escpos-base64')
        ->assertJsonPath('data.vat_breakdown.0.rate', '8.10');

    $italian = fpDevice($this);
    $this->postJson(FP_API.'/receipts/preview', fpReceiptPayload($italian, ['electronic_amount' => '10.00', 'lottery_code' => 'ABCD1234']))->assertOk()
        ->assertJsonPath('data.payload_format', 'xml')->assertJsonPath('data.lottery_barcode', ['symbology' => 'CODE128', 'data' => 'ABCD1234'])->assertJsonPath('data.cash_rounding_step', null);

    $this->postJson(FP_API.'/receipts/preview', fpReceiptPayload($italian, ['lottery_code' => 'bad']))->assertUnprocessable();
    expect(FiscalReceiptEmission::query()->count())->toBe(0);
});

test('a POS order is emitted from its items, once, and takes the card amount of the sale as the electronic payment', function (): void {
    $id = fpDevice($this);
    $sale = treasuryInTenant($this->tenant, function (): PosSale {
        $sale = PosSale::factory()->create(['tenant_id' => $this->tenant->id, 'card_amount' => '5.00', 'cash_amount' => '7.20', 'total_gross' => '12.20']);
        PosSaleItem::query()->create(['pos_sale_id' => $sale->id, 'description' => 'Caffè', 'quantity' => 1, 'unit_price' => '10.00', 'tax_rate' => 22, 'line_total' => '12.20']);

        return $sale;
    });

    $this->postJson(FP_API.'/receipts', ['fiscal_device_id' => $id, 'pos_order_id' => $sale->id])->assertCreated()
        ->assertJsonPath('data.pos_order_id', $sale->id)->assertJsonPath('data.total_amount', '12.20')->assertJsonPath('data.electronic_amount', '5.00')->assertJsonPath('data.cash_amount', '7.20');

    $this->postJson(FP_API.'/receipts', ['fiscal_device_id' => $id, 'pos_order_id' => $sale->id])->assertUnprocessable()->assertJsonValidationErrors(['pos_order_id']);

    $foreign = treasuryInTenant($this->otherTenant, fn (): PosSale => PosSale::factory()->create(['tenant_id' => $this->otherTenant->id]));
    $this->postJson(FP_API.'/receipts', ['fiscal_device_id' => $id, 'pos_order_id' => $foreign->id])->assertUnprocessable()->assertJsonValidationErrors(['pos_order_id']);
});

test('a refunded POS order gets no receipt', function (): void {
    $id = fpDevice($this);
    $sale = treasuryInTenant($this->tenant, function (): PosSale {
        $sale = PosSale::factory()->create(['tenant_id' => $this->tenant->id, 'status' => 'refunded']);
        PosSaleItem::query()->create(['pos_sale_id' => $sale->id, 'description' => 'Caffè', 'quantity' => 1, 'unit_price' => '10.00', 'tax_rate' => 22, 'line_total' => '12.20']);

        return $sale;
    });

    $this->postJson(FP_API.'/receipts', ['fiscal_device_id' => $id, 'pos_order_id' => $sale->id])->assertUnprocessable()->assertJsonValidationErrors(['pos_order_id']);
});

test('the receipts are listed with filters and shown with their raw payloads', function (): void {
    $italian = fpDevice($this);
    $swiss = fpSwissDevice($this);
    $sale = fpEmit($this, $italian);
    fpEmit($this, $swiss, ['lines' => [['description' => 'Käse', 'quantity' => 1, 'unit_price' => '12.34', 'tax_rate' => 8.1]]]);
    $this->postJson(FP_API.'/receipts/'.$sale->id.'/void')->assertCreated();

    $this->getJson(FP_API.'/receipts')->assertOk()->assertJsonCount(3, 'data')->assertJsonPath('meta.total', 3);
    $this->getJson(FP_API.'/receipts?fiscal_device_id='.$swiss)->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(FP_API.'/receipts?document_type=VoidReceipt')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(FP_API.'/receipts?from=2027-01-19')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(FP_API.'/receipts?from=2027-01-18&to=2027-01-18&transmission_status=Simulated')->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(FP_API.'/receipts?to=2027-01-01&from=2027-02-01')->assertUnprocessable();

    $listed = collect($this->getJson(FP_API.'/receipts?document_type=SaleReceipt&fiscal_device_id='.$italian)->assertOk()->json('data'));
    expect($listed->first()['voided'])->toBeTrue()->and($listed->first()['raw_request_payload'])->toBeNull();

    $this->getJson(FP_API.'/receipts/'.$sale->id)->assertOk()->assertJsonPath('data.voided', true)->assertJsonPath('data.lines.0.description', 'Caffè')
        ->assertJsonPath('data.raw_request_payload', fn (string $payload): bool => str_contains($payload, 'printRecItem'));
});

test('a receipt of the other company is not found', function (): void {
    $foreignDevice = fpForeignDevice($this);
    $foreign = treasuryInTenant($this->otherTenant, fn (): FiscalReceiptEmission => FiscalReceiptEmission::query()->create([
        'fiscal_device_id' => $foreignDevice->id, 'document_type' => 'SaleReceipt', 'total_amount' => '10.00', 'transmission_status' => 'Simulated',
    ]));

    $this->getJson(FP_API.'/receipts/'.$foreign->id)->assertNotFound();
    $this->postJson(FP_API.'/receipts/'.$foreign->id.'/void')->assertNotFound();
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($foreignDevice->id))->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);
    $this->getJson(FP_API.'/receipts')->assertOk()->assertJsonCount(0, 'data');
});

test('a device on the network answers with its own numbers', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    Http::fake(['*' => Http::response('<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><response success="true" status="0"><addInfo><fiscalReceiptNumber>41</fiscalReceiptNumber><zRepNumber>7</zRepNumber></addInfo></response></s:Body></s:Envelope>')]);
    $id = fpDevice($this);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertCreated()
        ->assertJsonPath('data.transmission_status', 'Sent')->assertJsonPath('data.z_closure_number', 7)->assertJsonPath('data.receipt_progressive_number', 41);

    Http::assertSent(fn ($request): bool => str_starts_with($request->url(), 'http://192.168.1.50:80/cgi-bin/fpmate.cgi') && str_contains($request->body(), '<printRecItem'));
});

test('a device that does not answer leaves a failed emission and the receipt can be sent again', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    $id = fpDevice($this);

    Http::fake(static fn () => throw new ConnectionException('connection refused'));
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);

    expect(FiscalReceiptEmission::query()->count())->toBe(1)->and(FiscalReceiptEmission::query()->first()->transmission_status->value)->toBe('Failed');
    $this->getJson(FP_API.'/devices/'.$id)->assertJsonPath('data.status', 'Offline');

    Http::fake(['*' => Http::response('<response success="true" status="0"><addInfo><fiscalReceiptNumber>1</fiscalReceiptNumber><zRepNumber>1</zRepNumber></addInfo></response>')]);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertCreated()->assertJsonPath('data.transmission_status', 'Sent');
    $this->getJson(FP_API.'/devices/'.$id)->assertJsonPath('data.status', 'Online');
});

test('a device that refuses the document marks the emission failed and the device in error', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    Http::fake(['*' => Http::response('<response success="false" status="12"><addInfo><message>fiscal memory full</message></addInfo></response>')]);
    $id = fpDevice($this);

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);

    expect(FiscalReceiptEmission::query()->first()->transmission_status->value)->toBe('Failed');
    $this->getJson(FP_API.'/devices/'.$id)->assertJsonPath('data.status', 'Error');
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);
});

test('a serial printer is handed to the local bridge, which confirms the print', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    Http::fake();
    $id = fpDevice($this, ['ip_address_or_serial_port' => 'COM3', 'port' => null]);

    $pending = $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertCreated()
        ->assertJsonPath('data.transmission_status', 'Pending')->assertJsonPath('data.z_closure_number', null)->assertJsonPath('data.receipt_progressive_number', null);
    $payload = $pending->json('data.raw_request_payload');
    expect($payload)->toContain('printRecItem');
    Http::assertNothingSent();

    $answer = app(ProtocolBuilderRegistry::class)->for(DriverProtocol::EpsonFiscalXml)->simulateReceiptResponse(4, 9);
    $this->postJson(FP_API.'/receipts/'.$pending->json('data.id').'/confirm', ['raw_device_response' => $answer])->assertOk()
        ->assertJsonPath('data.transmission_status', 'Sent')->assertJsonPath('data.z_closure_number', 4)->assertJsonPath('data.receipt_progressive_number', 9);

    $this->postJson(FP_API.'/receipts/'.$pending->json('data.id').'/confirm', ['raw_device_response' => $answer])->assertUnprocessable();
    $this->postJson(FP_API.'/receipts/'.$pending->json('data.id').'/confirm', [])->assertUnprocessable()->assertJsonValidationErrors(['raw_device_response']);
});

test('a bridge receipt refused by the printer is failed and a pending one blocks the closure', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    $id = fpDevice($this, ['ip_address_or_serial_port' => '/dev/ttyUSB0', 'port' => null]);

    $pending = $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertCreated()->assertJsonPath('data.transmission_status', 'Pending');
    $this->postJson(FP_API.'/devices/'.$id.'/z-closure')->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);

    $this->postJson(FP_API.'/receipts/'.$pending->json('data.id').'/confirm', ['raw_device_response' => '<response success="false" status="3"><addInfo><message>paper</message></addInfo></response>'])->assertUnprocessable();
    expect(FiscalReceiptEmission::query()->find($pending->json('data.id'))->transmission_status->value)->toBe('Failed');
    expect(FiscalPrinterDevice::query()->find($id)->status->value)->toBe('Error');
});
