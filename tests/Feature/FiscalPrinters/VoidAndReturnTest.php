<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

require_once __DIR__.'/FiscalPrintersSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fpSetUp($this);
    $this->device = fpDevice($this);
});

test('a void names the original receipt with matricola, date, Z closure number and receipt number', function (): void {
    $sale = fpEmit($this, $this->device);
    $sale = fpEmit($this, $this->device, ['electronic_amount' => '6.36']);

    $void = $this->postJson(FP_API.'/receipts/'.$sale->id.'/void', ['reason' => 'Wrong item'])->assertCreated()
        ->assertJsonPath('data.document_type', 'VoidReceipt')
        ->assertJsonPath('data.original_emission_id', $sale->id)
        ->assertJsonPath('data.original_matricola_rt', '99IEC000123')
        ->assertJsonPath('data.original_emission_date', '2027-01-18')
        ->assertJsonPath('data.original_z_closure_number', 1)
        ->assertJsonPath('data.original_receipt_number', 2)
        ->assertJsonPath('data.total_amount', '16.36')
        ->assertJsonPath('data.void_reason', 'Wrong item')
        ->assertJsonPath('data.receipt_progressive_number', 3)
        ->assertJsonPath('data.transmission_status', 'Simulated');

    expect($void->json('data.raw_request_payload'))->toContain('message="VOID 0001 0002 18012027 99IEC000123"')->toContain('<printRecRefund')
        ->and($void->json('data.cash_amount'))->toBe('10.00')->and($void->json('data.electronic_amount'))->toBe('6.36');

    $this->getJson(FP_API.'/receipts/'.$sale->id)->assertJsonPath('data.voided', true);
});

test('a receipt is voided only once and a voided receipt cannot be returned', function (): void {
    $sale = fpEmit($this, $this->device);

    $this->postJson(FP_API.'/receipts/'.$sale->id.'/void')->assertCreated();
    $this->postJson(FP_API.'/receipts/'.$sale->id.'/void')->assertUnprocessable()->assertJsonValidationErrors(['original_emission_id']);
    $this->postJson(FP_API.'/receipts/'.$sale->id.'/return')->assertUnprocessable()->assertJsonValidationErrors(['original_emission_id']);

    expect(FiscalReceiptEmission::query()->where('original_emission_id', $sale->id)->count())->toBe(1);
});

test('only an issued sale can be voided or returned', function (): void {
    $sale = fpEmit($this, $this->device);
    $void = $this->postJson(FP_API.'/receipts/'.$sale->id.'/void')->assertCreated()->json('data.id');

    $this->postJson(FP_API.'/receipts/'.$void.'/void')->assertUnprocessable()->assertJsonValidationErrors(['original_emission_id']);
    $this->postJson(FP_API.'/receipts/'.$void.'/return')->assertUnprocessable()->assertJsonValidationErrors(['original_emission_id']);
});

test('a return takes back some lines with the refund split of the original and cannot exceed the receipt', function (): void {
    $sale = fpEmit($this, $this->device, ['electronic_amount' => '8.18']);

    // The coffee alone: 10.00 net, 12.20 gross, shared between cash and electronic in the proportion of the original (50% each).
    $return = $this->postJson(FP_API.'/receipts/'.$sale->id.'/return', ['lines' => [['description' => 'Caffè', 'quantity' => 1, 'unit_price' => '10.00', 'tax_rate' => 22]]])->assertCreated()
        ->assertJsonPath('data.document_type', 'ReturnReceipt')
        ->assertJsonPath('data.total_amount', '12.20')
        ->assertJsonPath('data.cash_amount', '6.10')
        ->assertJsonPath('data.electronic_amount', '6.10')
        ->assertJsonPath('data.original_receipt_number', 1)
        ->assertJsonPath('data.original_matricola_rt', '99IEC000123');

    expect($return->json('data.raw_request_payload'))->toContain('message="REFUND 0001 0001 18012027 99IEC000123"');

    $this->postJson(FP_API.'/receipts/'.$sale->id.'/return', ['lines' => [['description' => 'Caffè', 'quantity' => 1, 'unit_price' => '10.00', 'tax_rate' => 22]]])->assertUnprocessable()->assertJsonValidationErrors(['lines']);

    // The bread is what is left: 4.16 gross.
    $this->postJson(FP_API.'/receipts/'.$sale->id.'/return', ['lines' => [['description' => 'Pane', 'quantity' => 2, 'unit_price' => '2.00', 'tax_rate' => 4]]])->assertCreated()->assertJsonPath('data.total_amount', '4.16');

    $this->postJson(FP_API.'/receipts/'.$sale->id.'/return', ['lines' => [['description' => 'Pane', 'quantity' => 1, 'unit_price' => '0.01', 'tax_rate' => 4]]])->assertUnprocessable();
    $this->getJson(FP_API.'/receipts/'.$sale->id)->assertJsonPath('data.voided', false);
});

test('a return without lines takes back every line', function (): void {
    $sale = fpEmit($this, $this->device);

    $this->postJson(FP_API.'/receipts/'.$sale->id.'/return')->assertCreated()->assertJsonPath('data.total_amount', '16.36')->assertJsonPath('data.cash_amount', '16.36');
});

test('a receipt that has returns can no longer be voided', function (): void {
    $sale = fpEmit($this, $this->device);

    $this->postJson(FP_API.'/receipts/'.$sale->id.'/return', ['lines' => [['description' => 'Pane', 'quantity' => 2, 'unit_price' => '2.00', 'tax_rate' => 4]]])->assertCreated();
    $this->postJson(FP_API.'/receipts/'.$sale->id.'/void')->assertUnprocessable()->assertJsonValidationErrors(['original_emission_id']);
});

test('an Italian receipt cannot be voided once its day is closed, but it can be returned', function (): void {
    $sale = fpEmit($this, $this->device);
    $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated();

    $this->postJson(FP_API.'/receipts/'.$sale->id.'/void')->assertUnprocessable()->assertJsonValidationErrors(['original_emission_id']);

    $this->travelTo('2027-01-19 09:00:00');
    $this->postJson(FP_API.'/receipts/'.$sale->id.'/return')->assertCreated()
        ->assertJsonPath('data.original_z_closure_number', 1)->assertJsonPath('data.z_closure_number', 2)->assertJsonPath('data.receipt_progressive_number', 1);
});

test('a receipt that waits for the local bridge has no numbers yet and cannot be voided', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    $bridge = fpDevice($this, ['name' => 'RT USB', 'ip_address_or_serial_port' => 'COM4', 'port' => null]);
    $pending = $this->postJson(FP_API.'/receipts', fpReceiptPayload($bridge))->assertCreated()->assertJsonPath('data.transmission_status', 'Pending')->json('data.id');

    $this->postJson(FP_API.'/receipts/'.$pending.'/void')->assertUnprocessable()->assertJsonValidationErrors(['original_emission_id']);
});

test('a Swiss void keeps the exact cash share and records the rounding of its own', function (): void {
    $swiss = fpSwissDevice($this);
    $lines = [['description' => 'Brot', 'quantity' => 1, 'unit_price' => '3.00', 'tax_rate' => 2.6]];
    $sale = fpEmit($this, $swiss, ['lines' => $lines]);

    expect($sale->cash_amount)->toBe('3.10')->and($sale->cash_rounding_delta)->toBe('0.02');

    $this->postJson(FP_API.'/receipts/'.$sale->id.'/void')->assertCreated()
        ->assertJsonPath('data.total_amount', '3.08')->assertJsonPath('data.cash_amount', '3.10')->assertJsonPath('data.cash_rounding_delta', '0.02')
        ->assertJsonPath('data.original_matricola_rt', null)->assertJsonPath('data.original_receipt_number', 1);

    // No Z closure rule in Switzerland: a closed day does not stop a void.
    $this->postJson(FP_API.'/devices/'.$swiss.'/z-closure')->assertCreated();
    $second = fpEmit($this, $swiss, ['lines' => $lines]);
    $this->postJson(FP_API.'/devices/'.$swiss.'/z-closure', ['closure_date' => '2027-01-17'])->assertCreated();
    $this->postJson(FP_API.'/receipts/'.$second->id.'/void')->assertCreated();
});
