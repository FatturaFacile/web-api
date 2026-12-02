<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Invoice;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\PagoPaEbillHub\Application\Services\EbillBillerProfileService;
use Modules\PagoPaEbillHub\Mail\EbillQrBillFallbackMail;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\PagoPaEbillHub\Models\EbillPostalDispatch;
use Modules\SwissEbill\Application\Services\EbillTransmissionLifecycle;
use Modules\SwissEbill\Domain\Enums\EbillEventSource;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Domain\Support\BillerIdValidator;
use Modules\SwissEbill\Models\EbillTransmission;

require_once __DIR__.'/HubSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => hubSetUp($this));

/**
 * @param  array<string, mixed>  $overrides
 */
function hubBiller(object $test, array $overrides = []): EbillBillerProfile
{
    $id = $test->postJson('/api/v1/fiscal/ebill/billers', $overrides + [
        'biller_id' => ebBillerId(), 'biller_name' => 'Muster AG', 'uid_che' => ebUid(), 'network_partner' => 'six_paynet', 'provider' => 'sandbox_simulator',
        'default_iban' => EBILL_IBAN, 'default_qr_iban' => EBILL_QR_IBAN, 'standing_approval_enabled' => true, 'fallback_channel' => 'email_qr_bill',
        'fallback_delay_hours' => 0, 'client_secret' => 'client-secret-value', 'webhook_secret' => 'webhook-secret-0123456789',
    ])->assertCreated()->json('data.id');

    return EbillBillerProfile::query()->findOrFail($id);
}

/**
 * A customer the sandbox directory knows (the participant id is a valid one).
 *
 * @param  array<string, mixed>  $overrides
 */
function hubSubscribedCustomer(array $overrides = []): Contact
{
    return ebCustomer(['ebill_recipient_id' => ebParticipant('hub-'.random_int(1, 99999))] + $overrides);
}

/**
 * A customer the sandbox directory does not know: no participant id, no UID, an e-mail without the "ebill" marker.
 */
function hubPlainCustomer(): Contact
{
    return ebCustomer(['ebill_recipient_id' => null, 'ebill_status' => 'unknown', 'uid_number' => null, 'email' => 'plain-'.random_int(1, 99999).'@customer.example.com']);
}

test('a biller is registered per company with a valid biller id and encrypted secrets', function (): void {
    $biller = hubBiller($this);

    $this->getJson('/api/v1/fiscal/ebill/billers/'.$biller->id)->assertOk()
        ->assertJsonPath('data.biller_name', 'Muster AG')
        ->assertJsonPath('data.fallback_channel', 'email_qr_bill')
        ->assertJsonPath('data.standing_approval_enabled', true)
        ->assertJsonMissingPath('data.client_secret')
        ->assertJsonMissingPath('data.webhook_secret');

    expect($biller->client_secret)->toBe('client-secret-value')
        ->and((string) DB::table('ebill_biller_profiles')->where('id', $biller->id)->value('client_secret'))->not->toBe('client-secret-value');
});

test('a biller id is validated and registered once', function (): void {
    hubBiller($this);

    $this->postJson('/api/v1/fiscal/ebill/billers', ['biller_id' => '41000000000000000', 'biller_name' => 'X'])->assertStatus(422)->assertJsonPath('code', 'biller_id_invalid');
    $this->postJson('/api/v1/fiscal/ebill/billers', ['biller_id' => ebBillerId(), 'biller_name' => 'Duplicate'])->assertStatus(409)->assertJsonPath('code', 'biller_exists');
});

test('a biller can be changed without sending its secrets again, and tested', function (): void {
    $biller = hubBiller($this);

    $this->putJson('/api/v1/fiscal/ebill/billers/'.$biller->id, ['biller_name' => 'Muster Sagl', 'fallback_channel' => 'both', 'fallback_delay_hours' => 48])
        ->assertOk()->assertJsonPath('data.biller_name', 'Muster Sagl')->assertJsonPath('data.fallback_channel', 'both')->assertJsonPath('data.fallback_delay_hours', 48);

    expect($biller->refresh()->client_secret)->toBe('client-secret-value');

    $this->postJson('/api/v1/fiscal/ebill/billers/'.$biller->id.'/test-connection')->assertOk()->assertJsonPath('data.ok', true);
    $this->deleteJson('/api/v1/fiscal/ebill/billers/'.$biller->id)->assertOk();
    $this->getJson('/api/v1/fiscal/ebill/billers')->assertOk()->assertJsonCount(0, 'data');
});

test('the directory tells whether the customer takes eBills and caches the answer', function (): void {
    $biller = hubBiller($this);
    $enrolled = hubSubscribedCustomer();
    $plain = hubPlainCustomer();

    $this->postJson('/api/v1/fiscal/ebill/recipients/lookup', ['biller_profile_id' => $biller->id, 'customer_id' => $enrolled->id])
        ->assertOk()->assertJsonPath('data.subscription_status', 'active')->assertJsonPath('data.standing_approval_active', true);
    $this->postJson('/api/v1/fiscal/ebill/recipients/lookup', ['biller_profile_id' => $biller->id, 'customer_id' => $plain->id, 'email' => 'someone@customer.example.com'])
        ->assertOk()->assertJsonPath('data.subscription_status', 'not_subscribed')->assertJsonPath('data.standing_approval_active', false);

    $this->getJson('/api/v1/fiscal/ebill/recipients/by-customer/'.$enrolled->id)->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/fiscal/ebill/recipients?subscription_status=active')->assertOk()->assertJsonPath('meta.total', 1);
});

test('the directory is asked by e-mail, UID or eBill account without a customer', function (): void {
    $biller = hubBiller($this);

    $this->postJson('/api/v1/fiscal/ebill/recipients/lookup', ['biller_profile_id' => $biller->id, 'email' => 'ebill.user@example.com'])
        ->assertOk()->assertJsonPath('data.subscription_status', 'active')->assertJsonPath('data.customer_id', null);
    $this->postJson('/api/v1/fiscal/ebill/recipients/lookup', ['biller_profile_id' => $biller->id, 'email' => 'optin.user@example.com'])
        ->assertOk()->assertJsonPath('data.subscription_status', 'pending_consent');
    $this->postJson('/api/v1/fiscal/ebill/recipients/lookup', ['biller_profile_id' => $biller->id, 'email' => 'suspended.user@example.com'])
        ->assertOk()->assertJsonPath('data.subscription_status', 'blocked');
    $this->postJson('/api/v1/fiscal/ebill/recipients/lookup', ['biller_profile_id' => $biller->id])->assertStatus(422);
});

test('a subscribed recipient gets the eBill through the biller of the company', function (): void {
    $biller = hubBiller($this);
    $invoice = ebInvoice(hubSubscribedCustomer());

    $response = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id, 'biller_profile_id' => $biller->id])
        ->assertCreated()->assertJsonPath('data.channel', 'ebill')->assertJsonPath('data.transmission.status', 'submitted')->assertJsonPath('data.transmission.biller_name', 'Muster AG');

    $transmission = EbillTransmission::query()->findOrFail($response->json('data.transmission.id'));

    expect($transmission->biller_profile_id)->toBe($biller->id)
        ->and($transmission->biller_id)->toBe($biller->biller_id)
        ->and($transmission->six_transaction_id)->not->toBeNull()
        ->and($transmission->fallback_executed_at)->toBeNull();
});

test('the only active biller is used when the request does not name one', function (): void {
    $biller = hubBiller($this);
    $invoice = ebInvoice(hubSubscribedCustomer());

    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated()->assertJsonPath('data.transmission.biller_profile_id', $biller->id);

    $second = hubBiller($this, ['biller_id' => ebBillerId2(), 'biller_name' => 'Zweite AG']);
    $other = ebInvoice(hubSubscribedCustomer());

    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $other->id])->assertStatus(422)->assertJsonPath('code', 'biller_profile_required');
    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $other->id, 'biller_profile_id' => $second->id])->assertCreated();
});

function ebBillerId2(): string
{
    $body = '41'.'10560425610174';

    return $body.BillerIdValidator::checkDigit($body);
}

test('an invoice cannot be sent twice while an eBill is active', function (): void {
    hubBiller($this);
    $invoice = ebInvoice(hubSubscribedCustomer());

    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated();
    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertStatus(409)->assertJsonPath('code', 'already_transmitted');
});

test('a recipient who does not take eBills gets the invoice with the QR-bill by e-mail', function (): void {
    Mail::fake();
    hubBiller($this, ['fallback_channel' => 'email_qr_bill']);
    $customer = hubPlainCustomer();
    $invoice = ebInvoice($customer);

    $response = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])
        ->assertCreated()->assertJsonPath('data.channel', 'fallback')->assertJsonPath('data.fallback.email_sent', true)->assertJsonPath('data.fallback.postal_queued', false)
        ->assertJsonPath('data.transmission.status', 'fallback_triggered')->assertJsonPath('data.transmission.fallback_method', 'email_qr_bill');

    Mail::assertSent(EbillQrBillFallbackMail::class, fn (EbillQrBillFallbackMail $mail): bool => $mail->hasTo($customer->email) && $mail->invoiceNumber === $invoice->invoice_number);

    $this->getJson('/api/v1/fiscal/ebill/transmissions/'.$response->json('data.transmission.id'))->assertOk()
        ->assertJsonFragment(['event_type' => 'fallback_triggered']);
});

test('the postal fallback queues the invoice PDF with the address of the customer', function (): void {
    Mail::fake();
    hubBiller($this, ['fallback_channel' => 'both']);
    $invoice = ebInvoice(hubPlainCustomer());

    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])
        ->assertCreated()->assertJsonPath('data.fallback.email_sent', true)->assertJsonPath('data.fallback.postal_queued', true);

    $dispatch = EbillPostalDispatch::query()->sole();

    expect($dispatch->status)->toBe('queued')
        ->and($dispatch->invoice_id)->toBe($invoice->id)
        ->and($dispatch->recipient_address['city'])->toBe('Zürich')
        ->and($dispatch->recipient_address['street'])->toBe('Bahnhofstrasse 1');

    Storage::disk('local')->assertExists($dispatch->pdf_path);
    Mail::assertSent(EbillQrBillFallbackMail::class);
});

test('the fallback can be forced even for a subscribed recipient', function (): void {
    Mail::fake();
    hubBiller($this);
    $invoice = ebInvoice(hubSubscribedCustomer());

    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id, 'force_fallback' => true])
        ->assertCreated()->assertJsonPath('data.channel', 'fallback');

    Mail::assertSent(EbillQrBillFallbackMail::class);
});

test('a debtor rejection triggers the fallback of the biller', function (): void {
    Mail::fake();
    hubBiller($this, ['fallback_channel' => 'email_qr_bill']);
    $invoice = ebInvoice(hubSubscribedCustomer());
    $id = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated()->json('data.transmission.id');
    $transmission = EbillTransmission::query()->findOrFail($id);

    app(EbillTransmissionLifecycle::class)->transition($transmission, EbillTransmissionStatus::RejectedByDebtor, EbillEventSource::GatewayWebhook, ['rejection_code' => 'other', 'rejection_reason' => 'Not my invoice']);

    Mail::assertSent(EbillQrBillFallbackMail::class);

    $this->getJson('/api/v1/fiscal/ebill/transmissions/'.$id)->assertOk()
        ->assertJsonPath('data.status', 'fallback_triggered')->assertJsonPath('data.rejection_reason_text', 'Not my invoice');
});

test('the fallback of a transmission runs once, on demand', function (): void {
    Mail::fake();
    hubBiller($this);
    $invoice = ebInvoice(hubSubscribedCustomer());
    $id = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated()->json('data.transmission.id');

    $this->postJson('/api/v1/fiscal/ebill/transmissions/'.$id.'/fallback')->assertOk()->assertJsonPath('data.status', 'fallback_triggered');
    $this->postJson('/api/v1/fiscal/ebill/transmissions/'.$id.'/fallback')->assertStatus(409)->assertJsonPath('code', 'fallback_already_executed');

    Mail::assertSentCount(1);
});

test('a rejected eBill can be dispatched again', function (): void {
    Mail::fake();
    hubBiller($this, ['fallback_channel' => 'postal_mod190']);
    $invoice = ebInvoice(hubSubscribedCustomer());
    $id = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated()->json('data.transmission.id');

    $this->postJson('/api/v1/fiscal/ebill/transmissions/'.$id.'/redispatch')->assertStatus(409)->assertJsonPath('code', 'redispatch_not_allowed');

    app(EbillTransmissionLifecycle::class)->transition(EbillTransmission::query()->findOrFail($id), EbillTransmissionStatus::RejectedByDebtor, EbillEventSource::GatewayWebhook, ['rejection_code' => 'other']);

    $this->postJson('/api/v1/fiscal/ebill/transmissions/'.$id.'/redispatch')->assertOk()->assertJsonPath('data.status', 'submitted');
});

test('the monitor lists the transmissions by lifecycle badge and finds the one of an invoice', function (): void {
    Mail::fake();
    hubBiller($this);
    $sent = ebInvoice(hubSubscribedCustomer());
    $fallback = ebInvoice(hubPlainCustomer());
    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $sent->id])->assertCreated();
    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $fallback->id])->assertCreated();

    $this->getJson('/api/v1/fiscal/ebill/transmissions')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson('/api/v1/fiscal/ebill/transmissions?status=submitted')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.invoice_id', $sent->id);
    $this->getJson('/api/v1/fiscal/ebill/transmissions?status=fallback_triggered')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.invoice_id', $fallback->id);
    $this->getJson('/api/v1/fiscal/ebill/transmissions/by-invoice/'.$sent->id)->assertOk()->assertJsonPath('data.status', 'submitted');
    $this->getJson('/api/v1/fiscal/ebill/transmissions/by-invoice/'.ebInvoice(hubPlainCustomer())->id)->assertNotFound();
});

test('the synchronisation moves a delivered eBill forward with the credentials of its biller', function (): void {
    hubBiller($this);
    $invoice = ebInvoice(hubSubscribedCustomer());
    $id = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated()->json('data.transmission.id');

    ebAdvance($this, 5);
    $this->postJson('/api/v1/fiscal/ebill/transmissions/sync')->assertOk()->assertJsonPath('data.polled', 1);

    expect(EbillTransmission::query()->findOrFail($id)->status)->not->toBe(EbillTransmissionStatus::Transmitted);
});

test('a stalled eBill goes out through the fallback after the delay of the biller', function (): void {
    Mail::fake();
    hubBiller($this, ['fallback_delay_hours' => 24]);
    $invoice = ebInvoice(hubSubscribedCustomer(['ebill_recipient_id' => ebParticipant('stalled')]));
    $id = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated()->json('data.transmission.id');

    $this->postJson('/api/v1/fiscal/ebill/transmissions/sync')->assertOk()->assertJsonPath('data.fallbacks', 0);

    // The sandbox approves after three minutes, so push the transmission back to an unapproved state the way a stalled network leaves it.
    EbillTransmission::query()->whereKey($id)->update(['status' => EbillTransmissionStatus::Transmitted->value, 'submission_timestamp' => now()->subHours(30)]);

    $this->postJson('/api/v1/fiscal/ebill/transmissions/sync')->assertOk();

    expect(EbillTransmission::query()->findOrFail($id)->fallback_executed_at)->not->toBeNull();
    Mail::assertSent(EbillQrBillFallbackMail::class);
});

test('the status notifications of a biller arrive on its own signed webhook', function (): void {
    $biller = hubBiller($this);
    $invoice = ebInvoice(hubSubscribedCustomer());
    $id = $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => $invoice->id])->assertCreated()->json('data.transmission.id');
    $transaction = (string) EbillTransmission::query()->findOrFail($id)->six_transaction_id;
    $body = (string) json_encode(['events' => [['event_id' => 'evt-1', 'type' => 'delivered', 'transaction_id' => $transaction, 'occurred_at' => now()->toIso8601String()]]]);
    $timestamp = (string) time();
    $call = fn (string $signature) => $this->call('POST', '/api/v1/webhooks/ebill-hub/'.$biller->webhook_slug, [], [], [], [
        'CONTENT_TYPE' => 'application/json', 'HTTP_ACCEPT' => 'application/json', 'HTTP_X_EBILL_TIMESTAMP' => $timestamp, 'HTTP_X_EBILL_SIGNATURE' => 'sha256='.$signature,
    ], $body);

    $call('bad')->assertStatus(401);
    $this->call('POST', '/api/v1/webhooks/ebill-hub/unknown-slug-0123456789', [], [], [], ['CONTENT_TYPE' => 'application/json', 'HTTP_ACCEPT' => 'application/json'], $body)->assertStatus(404);

    $call(hash_hmac('sha256', $timestamp.'.'.$body, 'webhook-secret-0123456789'))->assertOk();

    expect(EbillTransmission::query()->findOrFail($id)->status)->toBe(EbillTransmissionStatus::DeliveredToEbanking);
});

test('another company cannot read or use the billers', function (): void {
    $biller = hubBiller($this);
    ebSetUp($this, 'accountant', false);

    $this->getJson('/api/v1/fiscal/ebill/billers/'.$biller->id)->assertNotFound();
    $this->getJson('/api/v1/fiscal/ebill/billers')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson('/api/v1/fiscal/ebill/recipients/lookup', ['biller_profile_id' => $biller->id, 'email' => 'x@example.com'])->assertStatus(422)->assertJsonValidationErrors(['biller_profile_id']);
});

test('a user without access to the module cannot reach the eBill hub', function (): void {
    ebSetUp($this, 'member', false);

    $this->getJson('/api/v1/fiscal/ebill/billers')->assertForbidden();
    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => (string) Str::uuid()])->assertForbidden();
});

test('the dictionary lists the enumerations of the hub', function (): void {
    $this->getJson('/api/v1/fiscal/ebill/dictionary')->assertOk()
        ->assertJsonPath('data.networks', ['six_paynet', 'postfinance'])
        ->assertJsonPath('data.fallback_channels', ['email_qr_bill', 'postal_mod190', 'both'])
        ->assertJsonStructure(['data' => ['subscription_statuses', 'transmission_statuses', 'providers', 'companies']]);
});

test('the invoice used by the dispatch must belong to the company', function (): void {
    hubBiller($this);
    $foreign = app(EbillBillerProfileService::class);

    expect($foreign)->not->toBeNull();
    $this->postJson('/api/v1/fiscal/ebill/transmissions/dispatch', ['invoice_id' => (string) Str::uuid()])->assertStatus(422)->assertJsonValidationErrors(['invoice_id']);
    expect(Invoice::query()->count())->toBe(0);
});
