<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\RateLimiter;
use Modules\Integrations\Models\WebhookDelivery;
use Modules\Integrations\Webhooks\WebhookSigner;

require_once __DIR__.'/WebhookHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = complianceTenant();
    Http::preventStrayRequests();
    RateLimiter::clear('webhooks:tenant:'.$this->tenant->id);
});

test('a delivery carries the generic signature and event headers next to the X-FF-Webhook-* ones', function (): void {
    Http::fake(['*' => Http::response('received', 200)]);
    $endpoint = webhookEndpointFor($this->tenant);

    ingestWebhookEvent(webhookInvoicePostedEvent($this->tenant->id, 'FT-77'));

    $delivery = WebhookDelivery::withoutGlobalScopes()->sole();

    Http::assertSent(function (Request $request) use ($endpoint, $delivery): bool {
        return $request->header('X-Webhook-Event')[0] === 'invoicing.invoice.posted'
            && $request->header('X-Webhook-Delivery-Id')[0] === $delivery->id
            && ctype_digit($request->header('X-Webhook-Timestamp')[0])
            && WebhookSigner::verifyPlain($request->header(WebhookSigner::PlainSignatureHeader)[0], $request->body(), $endpoint->secret)
            && ! WebhookSigner::verifyPlain($request->header(WebhookSigner::PlainSignatureHeader)[0], $request->body().' ', $endpoint->secret)
            && str_starts_with($request->header(WebhookSigner::PlainSignatureHeader)[0], 'sha256=')
            // The existing consumers keep working: the X-FF-* headers and the timestamped signature are unchanged.
            && $request->header('X-FF-Webhook-Event')[0] === 'invoicing.invoice.posted'
            && $request->header('X-FF-Webhook-Id')[0] === $delivery->idempotency_key
            && WebhookSigner::verify($request->header(WebhookSigner::SignatureHeader)[0], $request->body(), $endpoint->secret);
    });
});

test('the plain signature is the hex HMAC-SHA256 of the raw body keyed with the whole secret', function (): void {
    $signer = new WebhookSigner;
    $body = '{"id":"evt_1","type":"invoicing.invoice.posted"}';
    $secret = 'whsec_example';

    expect($signer->plainHeader($body, [$secret]))->toBe('sha256='.hash_hmac('sha256', $body, $secret))
        ->and(WebhookSigner::PlainSignatureHeader)->toBe('X-Webhook-Signature');
});

test('while a rotated secret overlaps the header carries one signature per valid secret and either verifies', function (): void {
    $signer = new WebhookSigner;
    $body = '{"x":1}';
    $header = $signer->plainHeader($body, ['whsec_new', 'whsec_old']);

    expect(substr_count($header, 'sha256='))->toBe(2)
        ->and(WebhookSigner::verifyPlain($header, $body, 'whsec_new'))->toBeTrue()
        ->and(WebhookSigner::verifyPlain($header, $body, 'whsec_old'))->toBeTrue()
        ->and(WebhookSigner::verifyPlain($header, $body, 'whsec_other'))->toBeFalse();
});

test('a malformed header never verifies', function (): void {
    expect(WebhookSigner::verifyPlain('', '{}', 'whsec_a'))->toBeFalse()
        ->and(WebhookSigner::verifyPlain('md5=abc', '{}', 'whsec_a'))->toBeFalse()
        ->and(WebhookSigner::verifyPlain('sha256=', '{}', 'whsec_a'))->toBeFalse();
});

test('the catalogue documents the generic signature scheme as well', function (): void {
    actingAsMember($this->tenant);

    $signature = $this->getJson('/api/v1/integrations/webhook-events')->assertOk()->json('data.signature');

    expect($signature['header'])->toBe('X-FF-Webhook-Signature')
        ->and($signature['plain_signature']['header'])->toBe('X-Webhook-Signature')
        ->and($signature['plain_signature']['format'])->toStartWith('sha256=')
        ->and($signature['plain_signature']['other_headers'])->toHaveKeys(['X-Webhook-Event', 'X-Webhook-Delivery-Id', 'X-Webhook-Timestamp']);
});
