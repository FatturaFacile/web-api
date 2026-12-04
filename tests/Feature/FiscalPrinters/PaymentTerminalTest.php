<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Modules\FiscalPrinters\Infrastructure\Terminals\TwintQrGenerator;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

require_once __DIR__.'/FiscalPrintersSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fpSetUp($this);
    $this->swiss = fpSwissDevice($this, ['driver_config' => ['webhook_secret' => 'a-long-webhook-secret']]);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function fpPay(object $test, string $deviceId, string $amount, array $overrides = []): string
{
    return (string) $test->postJson(FP_API.'/payment-terminal-transactions', array_merge(['fiscal_device_id' => $deviceId, 'amount' => $amount], $overrides))->assertCreated()->json('data.id');
}

test('the exact amount goes to the ep2 terminal and the payment is followed until it is approved', function (): void {
    $started = $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => $this->swiss, 'amount' => '13.35'])->assertCreated()
        ->assertJsonPath('data.provider', 'WorldlineEp2')
        ->assertJsonPath('data.amount', '13.35')
        ->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.status', 'AwaitingCustomer')
        ->assertJsonPath('data.is_final', false)
        ->assertJsonPath('data.qr_payload', null);

    expect($started->json('data.terminal_reference_id'))->toStartWith('SIM-');

    $id = $started->json('data.id');
    $this->getJson(FP_API.'/payment-terminal-transactions/'.$id)->assertOk()
        ->assertJsonPath('data.status', 'Approved')->assertJsonPath('data.is_final', true)->assertJsonPath('data.masked_pan', '************4242')->assertJsonPath('data.card_brand', 'VISA')
        ->assertJsonMissingPath('data.raw_request')->assertJsonMissingPath('data.raw_response');

    expect(PaymentTerminalTransaction::query()->find($id)->authorization_code)->not->toBeNull()->and(PaymentTerminalTransaction::query()->find($id)->completed_at)->not->toBeNull();

    // A final payment never changes again.
    $this->getJson(FP_API.'/payment-terminal-transactions/'.$id)->assertJsonPath('data.status', 'Approved');
    $this->postJson(FP_API.'/payment-terminal-transactions/'.$id.'/cancel')->assertUnprocessable()->assertJsonValidationErrors(['transaction']);
});

test('a payment whose cents are .13 is declined by the simulated terminal', function (): void {
    $id = fpPay($this, $this->swiss, '20.13');

    $this->getJson(FP_API.'/payment-terminal-transactions/'.$id)->assertOk()->assertJsonPath('data.status', 'Declined')->assertJsonPath('data.is_final', true)->assertJsonPath('data.authorization_code', null);
});

test('a TWINT payment is a signed QR payload with the exact amount', function (): void {
    $twint = fpSwissDevice($this, ['name' => 'Kasse TWINT', 'payment_terminal_config' => ['provider' => 'TwintQr', 'merchant_id' => 'MERCH-9']]);

    $response = $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => $twint, 'amount' => '8.35'])->assertCreated()
        ->assertJsonPath('data.provider', 'TwintQr')->assertJsonPath('data.status', 'AwaitingCustomer');
    $payload = $response->json('data.qr_payload');

    expect($payload)->toStartWith('twint://pay?')->toContain('merchant=MERCH-9')->toContain('amount=8.35')->toContain('currency=CHF')->and((new TwintQrGenerator)->isValid($payload))->toBeTrue();

    $this->getJson(FP_API.'/payment-terminal-transactions/'.$response->json('data.id'))->assertOk()
        ->assertJsonPath('data.status', 'Approved')->assertJsonPath('data.card_brand', 'TWINT')->assertJsonPath('data.masked_pan', null)->assertJsonPath('data.qr_payload', $payload);
});

test('a payment can be cancelled while it waits for the customer', function (): void {
    $id = fpPay($this, $this->swiss, '10.00');

    $this->postJson(FP_API.'/payment-terminal-transactions/'.$id.'/cancel')->assertOk()->assertJsonPath('data.status', 'Cancelled')->assertJsonPath('data.is_final', true);
    $this->getJson(FP_API.'/payment-terminal-transactions/'.$id)->assertJsonPath('data.status', 'Cancelled');
});

test('a payment left unfinished past the timeout is marked as timed out', function (): void {
    config(['fiscal_printers.terminal_transport' => 'network', 'fiscal_printers.terminal_timeout_seconds' => 60]);
    $twint = fpSwissDevice($this, ['name' => 'Kasse TWINT', 'payment_terminal_config' => ['provider' => 'TwintQr', 'merchant_id' => 'MERCH-9']]);
    $id = fpPay($this, $twint, '8.35');

    $this->getJson(FP_API.'/payment-terminal-transactions/'.$id)->assertOk()->assertJsonPath('data.status', 'AwaitingCustomer');

    $this->travel(61)->seconds();
    $this->getJson(FP_API.'/payment-terminal-transactions/'.$id)->assertOk()->assertJsonPath('data.status', 'Timeout')->assertJsonPath('data.is_final', true);
});

test('a terminal payment needs a configured terminal and an amount above zero', function (): void {
    $italian = fpDevice($this);

    $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => $italian, 'amount' => '10.00'])->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);
    $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => $this->swiss, 'amount' => '0'])->assertUnprocessable()->assertJsonValidationErrors(['amount']);
    $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => $this->swiss])->assertUnprocessable()->assertJsonValidationErrors(['amount']);
    $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => $this->swiss, 'amount' => '10', 'currency' => 'EURO'])->assertUnprocessable()->assertJsonValidationErrors(['currency']);
    $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => fpForeignDevice($this)->id, 'amount' => '10'])->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);

    expect(PaymentTerminalTransaction::query()->count())->toBe(0);
});

test('an ep2 terminal that does not answer on the network fails the payment with a clear error', function (): void {
    config(['fiscal_printers.terminal_transport' => 'network']);
    $device = fpSwissDevice($this, ['name' => 'Kasse ep2', 'payment_terminal_config' => ['provider' => 'SixEp2', 'terminal_id' => 'T-7', 'host' => '127.0.0.1', 'port' => 1]]);

    $this->postJson(FP_API.'/payment-terminal-transactions', ['fiscal_device_id' => $device, 'amount' => '12.50'])->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);

    $transaction = PaymentTerminalTransaction::query()->sole();
    expect($transaction->status->value)->toBe('Error')->and($transaction->provider->value)->toBe('SixEp2')->and($transaction->completed_at)->not->toBeNull();

    $device = FiscalPrinterDevice::query()->findOrFail($device);
    expect($device->payment_terminal_config_json['host'])->toBe('127.0.0.1');
});

test('a cloud reader is driven through the API of its provider', function (): void {
    config(['fiscal_printers.terminal_transport' => 'network']);
    Http::fake([
        'https://api.stripe.com/v1/payment_intents' => Http::response(['id' => 'pi_123']),
        'https://api.stripe.com/v1/terminal/readers/tmr_1/process_payment_intent' => Http::response(['id' => 'tmr_1', 'action' => ['status' => 'in_progress']]),
        'https://api.stripe.com/v1/payment_intents/pi_123*' => Http::response(['id' => 'pi_123', 'status' => 'succeeded', 'latest_charge' => ['payment_method_details' => ['card_present' => ['last4' => '4242', 'brand' => 'visa', 'authorization_code' => 'AUTH42']]]]),
    ]);
    $device = fpSwissDevice($this, ['name' => 'Kasse Stripe', 'payment_terminal_config' => ['provider' => 'StripeTerminal', 'reader_id' => 'tmr_1'], 'driver_config' => ['terminal_api_key' => 'sk_test_123']]);

    $id = fpPay($this, $device, '25.00');
    Http::assertSent(fn ($request): bool => $request->url() === 'https://api.stripe.com/v1/payment_intents' && str_contains($request->body(), 'amount=2500') && str_contains($request->body(), 'currency=chf'));

    $this->getJson(FP_API.'/payment-terminal-transactions/'.$id)->assertOk()
        ->assertJsonPath('data.status', 'Approved')->assertJsonPath('data.terminal_reference_id', 'pi_123')->assertJsonPath('data.masked_pan', '************4242')->assertJsonPath('data.authorization_code', 'AUTH42')->assertJsonPath('data.card_brand', 'visa');
});

test('the terminal gateway pushes the result with a signature over the raw body', function (): void {
    $id = fpPay($this, $this->swiss, '10.00');
    $url = '/api/v1/fiscal-printer-callbacks/payment-terminal-transactions/'.$id;
    $body = json_encode(['status' => 'Approved', 'authorization_code' => 'ZX81', 'masked_pan' => '4242424242424242', 'card_brand' => 'Mastercard', 'terminal_reference_id' => 'REF-1']);
    $post = fn (string $signature) => $this->call('POST', $url, [], [], [], ['CONTENT_TYPE' => 'application/json', 'HTTP_ACCEPT' => 'application/json', 'HTTP_X_SIGNATURE' => $signature], $body);

    $post('wrong')->assertUnprocessable()->assertJsonValidationErrors(['signature']);
    expect(PaymentTerminalTransaction::query()->find($id)->status->value)->toBe('AwaitingCustomer');

    $post(hash_hmac('sha256', $body, 'a-long-webhook-secret'))->assertOk()->assertJsonPath('data.status', 'Approved');

    $transaction = PaymentTerminalTransaction::query()->find($id);
    expect($transaction->authorization_code)->toBe('ZX81')->and($transaction->masked_pan)->toBe('************4242')->and($transaction->card_brand)->toBe('Mastercard')->and($transaction->terminal_reference_id)->toBe('REF-1');
});

test('a callback is refused without a webhook secret on the device, with a bad status or for an unknown payment', function (): void {
    $noSecret = fpSwissDevice($this, ['name' => 'Kasse 2']);
    $id = fpPay($this, $noSecret, '10.00');
    $body = json_encode(['status' => 'Approved']);
    $call = fn (string $payment, string $content, string $signature) => $this->call('POST', '/api/v1/fiscal-printer-callbacks/payment-terminal-transactions/'.$payment, [], [], [], ['CONTENT_TYPE' => 'application/json', 'HTTP_ACCEPT' => 'application/json', 'HTTP_X_SIGNATURE' => $signature], $content);

    $call($id, $body, hash_hmac('sha256', $body, ''))->assertUnprocessable()->assertJsonValidationErrors(['signature']);

    $withSecret = fpPay($this, $this->swiss, '10.00');
    $bad = json_encode(['status' => 'Whatever']);
    $call($withSecret, $bad, hash_hmac('sha256', $bad, 'a-long-webhook-secret'))->assertUnprocessable()->assertJsonValidationErrors(['status']);
    $call((string) Str::uuid(), $body, 'x')->assertNotFound();

    expect(PaymentTerminalTransaction::query()->find($id)->status->value)->toBe('AwaitingCustomer');
});

test('an approved terminal payment settles the electronic part of the receipt', function (): void {
    $lines = [['description' => 'Käse', 'quantity' => 1, 'unit_price' => '12.34', 'tax_rate' => 8.1]];
    $payment = fpPay($this, $this->swiss, '5.00');

    // The payment has not been approved yet.
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($this->swiss, ['lines' => $lines, 'payment_terminal_transaction_id' => $payment]))->assertUnprocessable()->assertJsonValidationErrors(['payment_terminal_transaction_id']);

    $this->getJson(FP_API.'/payment-terminal-transactions/'.$payment)->assertJsonPath('data.status', 'Approved');

    $this->postJson(FP_API.'/receipts', fpReceiptPayload($this->swiss, ['lines' => $lines, 'payment_terminal_transaction_id' => $payment]))->assertCreated()
        ->assertJsonPath('data.electronic_amount', '5.00')->assertJsonPath('data.cash_amount', '8.35')->assertJsonPath('data.cash_rounding_delta', '0.01');

    $tooMuch = fpPay($this, $this->swiss, '50.00');
    $this->getJson(FP_API.'/payment-terminal-transactions/'.$tooMuch);
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($this->swiss, ['lines' => $lines, 'payment_terminal_transaction_id' => $tooMuch]))->assertUnprocessable()->assertJsonValidationErrors(['payment_terminal_transaction_id']);

    $declined = fpPay($this, $this->swiss, '5.13');
    $this->getJson(FP_API.'/payment-terminal-transactions/'.$declined)->assertJsonPath('data.status', 'Declined');
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($this->swiss, ['lines' => $lines, 'payment_terminal_transaction_id' => $declined]))->assertUnprocessable()->assertJsonValidationErrors(['payment_terminal_transaction_id']);
});

test('the terminal payments of the other company are not found', function (): void {
    $foreign = fpForeignDevice($this);
    $transaction = treasuryInTenant($this->otherTenant, fn (): PaymentTerminalTransaction => PaymentTerminalTransaction::query()->create([
        'fiscal_device_id' => $foreign->id, 'provider' => 'WorldlineEp2', 'amount' => '10.00', 'currency' => 'CHF', 'status' => 'AwaitingCustomer',
    ]));

    $this->getJson(FP_API.'/payment-terminal-transactions/'.$transaction->id)->assertNotFound();
    $this->postJson(FP_API.'/payment-terminal-transactions/'.$transaction->id.'/cancel')->assertNotFound();
    expect(FiscalPrinterDevice::query()->count())->toBe(1);
});
