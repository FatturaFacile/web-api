<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Queue;
use Illuminate\Testing\TestResponse;
use Laravel\Sanctum\Sanctum;
use Modules\OpenApiInvoice\Application\Services\WebhookService;
use Modules\OpenApiInvoice\Infrastructure\Jobs\ProcessWebhookEventJob;
use Modules\OpenApiInvoice\Models\OaiInvoice;
use Modules\OpenApiInvoice\Models\OaiWebhookEvent;

require_once __DIR__.'/OaiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    oaiSetUp($this);
    Queue::fake();
});

/**
 * The service calls back without a session: no bearer token, no tenant header.
 *
 * @param  array<string, mixed>  $body
 * @param  array<string, string>  $headers
 */
function oaiCallback(object $test, string $slug, array $body, array $headers = []): TestResponse
{
    return $test->withoutHeader('X-Tenant-Id')->postJson('/api/v1/webhooks/openapi-invoice/'.$slug, $body, $headers);
}

function oaiInvoiceBody(string $id = 'inv-1', string $state = 'SENT'): array
{
    return ['event' => 'customer-invoice', 'data' => ['id' => $id, 'state' => $state, 'details' => ['sdi_status' => 'RC', 'sdi_id' => '123']]];
}

it('accepts a callback authenticated by the bound secret and queues its processing', function (): void {
    $response = oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody(), ['X-Webhook-Secret' => $this->setting->webhook_secret])->assertOk();

    $response->assertJsonPath('data.duplicate', false)->assertJsonPath('data.event', 'customer-invoice');
    expect(OaiWebhookEvent::withoutGlobalScopes()->count())->toBe(1);
    Queue::assertPushed(ProcessWebhookEventJob::class, 1);
});

it('also takes the secret as a bearer credential', function (): void {
    oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody(), ['Authorization' => 'Bearer '.$this->setting->webhook_secret])->assertOk();
});

it('rejects a wrong or missing secret without storing anything', function (?string $secret): void {
    $headers = $secret === null ? [] : ['X-Webhook-Secret' => $secret];

    oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody(), $headers)->assertUnauthorized()->assertJsonPath('code', 'invalid_signature');
    expect(OaiWebhookEvent::withoutGlobalScopes()->count())->toBe(0);
    Queue::assertNothingPushed();
})->with([[null], ['wrong-secret']]);

it('answers the same way for an unknown slug and for a disabled company', function (): void {
    oaiCallback($this, 'does-not-exist', oaiInvoiceBody(), ['X-Webhook-Secret' => 'x'])->assertNotFound()->assertJsonPath('code', 'unknown_webhook');

    $this->setting->forceFill(['is_enabled' => false])->save();
    oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody(), ['X-Webhook-Secret' => $this->setting->webhook_secret])->assertNotFound()->assertJsonPath('code', 'unknown_webhook');
});

it('treats a redelivered callback as the same event whatever the key order', function (): void {
    $headers = ['X-Webhook-Secret' => $this->setting->webhook_secret];
    $first = oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody(), $headers)->assertOk();
    $again = oaiCallback($this, $this->setting->webhook_slug, ['data' => ['details' => ['sdi_id' => '123', 'sdi_status' => 'RC'], 'state' => 'SENT', 'id' => 'inv-1'], 'event' => 'customer-invoice'], $headers)->assertOk();

    $again->assertJsonPath('data.duplicate', true)->assertJsonPath('data.event_id', $first->json('data.event_id'));
    expect(OaiWebhookEvent::withoutGlobalScopes()->count())->toBe(1);
    Queue::assertPushed(ProcessWebhookEventJob::class, 1);
});

it('stores the callback redacted', function (): void {
    oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody() + ['token' => 'leak-me'], ['X-Webhook-Secret' => $this->setting->webhook_secret])->assertOk();

    expect(json_encode(OaiWebhookEvent::withoutGlobalScopes()->firstOrFail()->payload))->not->toContain('leak-me');
});

it('applies an invoice callback to the local mirror and is idempotent once processed', function (): void {
    oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody('inv-9', 'DONE'), ['X-Webhook-Secret' => $this->setting->webhook_secret])->assertOk();
    $event = OaiWebhookEvent::withoutGlobalScopes()->firstOrFail();

    app(TenantContext::class)->setTenant($this->tenant);
    $processed = app(WebhookService::class)->process($event);

    expect($processed->status->value)->toBe('processed')->and($processed->attempts)->toBe(1);
    $invoice = OaiInvoice::query()->where('remote_id', 'inv-9')->firstOrFail();
    expect($invoice->state->value)->toBe('DONE')->and($invoice->direction)->toBe('outgoing');

    app(WebhookService::class)->process($processed);
    expect($processed->refresh()->attempts)->toBe(1)->and(OaiInvoice::query()->count())->toBe(1);
});

it('files a supplier invoice as incoming and ignores callbacks it cannot place', function (): void {
    $headers = ['X-Webhook-Secret' => $this->setting->webhook_secret];
    oaiCallback($this, $this->setting->webhook_slug, ['event' => 'supplier-invoice', 'data' => ['id' => 'sup-1', 'state' => 'RECEIVED']], $headers)->assertOk();
    oaiCallback($this, $this->setting->webhook_slug, ['foo' => 'bar'], $headers)->assertOk();
    app(TenantContext::class)->setTenant($this->tenant);

    foreach (OaiWebhookEvent::query()->orderBy('received_at')->get() as $event) {
        app(WebhookService::class)->process($event);
    }

    expect(OaiInvoice::query()->where('remote_id', 'sup-1')->firstOrFail()->direction)->toBe('incoming')
        ->and(OaiWebhookEvent::query()->where('event', 'unknown')->firstOrFail()->status->value)->toBe('ignored');
});

it('lists and reprocesses callbacks for the owning company only', function (): void {
    oaiCallback($this, $this->setting->webhook_slug, oaiInvoiceBody(), ['X-Webhook-Secret' => $this->setting->webhook_secret])->assertOk();
    $event = OaiWebhookEvent::withoutGlobalScopes()->firstOrFail();

    $this->getJson('/api/v1/openapi-invoice/webhook-events')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson('/api/v1/openapi-invoice/webhook-events/'.$event->id.'/reprocess')->assertOk()->assertJsonPath('data.status', 'processed');

    $other = oaiUser($this->otherTenant, 'accountant');
    Sanctum::actingAs($other);
    $this->withHeader('X-Tenant-Id', $this->otherTenant->id);
    $this->getJson('/api/v1/openapi-invoice/webhook-events/'.$event->id)->assertNotFound();
});
