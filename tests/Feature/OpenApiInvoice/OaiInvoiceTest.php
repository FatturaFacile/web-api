<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Laravel\Sanctum\Sanctum;
use Modules\OpenApiInvoice\Infrastructure\Jobs\TransmitInvoiceJob;
use Modules\OpenApiInvoice\Models\OaiApiLog;
use Modules\OpenApiInvoice\Models\OaiInvoice;

require_once __DIR__.'/OaiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    oaiSetUp($this);
});

/**
 * @return array<string, mixed>
 */
function oaiForeignPayload(array $overrides = []): array
{
    return $overrides + [
        'document_number' => 'FR-2026-001',
        'issue_date' => '2026-03-01',
        'currency' => 'EUR',
        'total_amount_including_tax' => 120.0,
        'sender' => ['name' => 'Acme SAS', 'country' => 'FR'],
        'recipient' => ['name' => 'Client SARL', 'country' => 'FR'],
        'invoice_lines' => [['description' => 'Consulting', 'quantity' => 1, 'unit_price' => 100.0]],
    ];
}

it('validates an XML against the API and reports a refusal as a result, not an error', function (): void {
    Http::fake([OAI_SANDBOX.'/IT-invoices_validate' => Http::sequence()
        ->push(oaiEnvelope(['valid' => true]))
        ->push(['success' => false, 'message' => 'Schema error at line 3', 'data' => ['line' => 3]], 422)]);

    $this->postJson('/api/v1/openapi-invoice/invoices/validate', ['xml' => oaiXml()])->assertOk()
        ->assertJsonPath('data.valid', true)->assertJsonPath('data.document.document_number', '1/A');
    $this->postJson('/api/v1/openapi-invoice/invoices/validate', ['xml' => oaiXml()])->assertOk()
        ->assertJsonPath('data.valid', false)->assertJsonPath('data.message', 'Schema error at line 3');
});

it('refuses an XML with a DOCTYPE or that is not a FatturaPA before calling the API', function (string $xml, string $code): void {
    Http::fake();

    $this->postJson('/api/v1/openapi-invoice/invoices/validate', ['xml' => $xml])->assertStatus(422)->assertJsonPath('code', $code);
    Http::assertNothingSent();
})->with([
    ['<?xml version="1.0"?><!DOCTYPE a [<!ENTITY x SYSTEM "file:///etc/passwd">]><FatturaElettronica/>', 'xml_forbidden_doctype'],
    ['<Invoice/>', 'xml_not_fattura'],
]);

it('records an Italian invoice as queued and hands the transmission to a job', function (): void {
    Queue::fake();

    $this->postJson('/api/v1/openapi-invoice/invoices/italian', ['xml' => oaiXml('7/A'), 'local_invoice_id' => 'loc-7'])->assertStatus(202)
        ->assertJsonPath('data.state', 'QUEUED')->assertJsonPath('data.country', 'IT')->assertJsonPath('data.document_number', '7/A')
        ->assertJsonPath('data.local_invoice_id', 'loc-7')->assertJsonMissingPath('data.xml_payload');

    expect(OaiInvoice::query()->count())->toBe(1);
    Queue::assertPushed(TransmitInvoiceJob::class);
});

it('transmits straight away when asked and keeps the identifiers of the answer', function (): void {
    Http::fake([OAI_SANDBOX.'/IT-invoices' => Http::response(oaiEnvelope(['id' => 'inv-remote-1', 'state' => 'SENT', 'details' => ['sdi_status' => 'NS']]), 200)]);

    $this->postJson('/api/v1/openapi-invoice/invoices/italian', ['xml' => oaiXml('8/A'), 'send_now' => true])->assertCreated()
        ->assertJsonPath('data.remote_id', 'inv-remote-1')->assertJsonPath('data.state', 'SENT');

    Http::assertSent(fn ($request) => $request->url() === OAI_SANDBOX.'/IT-invoices' && str_contains($request->body(), '<Numero>8/A</Numero>'));
});

it('forwards the signature service credentials without storing them', function (): void {
    Http::fake([OAI_SANDBOX.'/IT-invoices' => Http::response(oaiEnvelope(['id' => 'inv-sig', 'state' => 'SENT']))]);

    $this->postJson('/api/v1/openapi-invoice/invoices/italian', ['xml' => oaiXml('9/A'), 'signature_user' => 'sig-user', 'signature_password' => 'sig-pass'])->assertCreated();

    Http::assertSent(fn ($request) => $request->hasHeader('X-Signature-User', 'sig-user') && $request->hasHeader('X-Signature-Password', 'sig-pass'));
    expect(json_encode(OaiInvoice::query()->firstOrFail()->toArray()))->not->toContain('sig-pass')
        ->and(json_encode(OaiApiLog::query()->get()->toArray()))->not->toContain('sig-pass');
});

it('requires both signature credentials or none', function (): void {
    $this->postJson('/api/v1/openapi-invoice/invoices/italian', ['xml' => oaiXml(), 'signature_user' => 'only-user'])->assertStatus(422)->assertJsonValidationErrors(['signature_password']);
});

it('queues invoices of the other countries and validates their payload', function (string $country): void {
    Queue::fake();

    $this->postJson('/api/v1/openapi-invoice/invoices/'.$country.'/send', oaiForeignPayload(['sender' => ['name' => 'Acme', 'country' => 'FR'], 'recipient' => ['name' => 'Cli', 'country' => 'DE']]))
        ->assertStatus(202)->assertJsonPath('data.country', $country)->assertJsonPath('data.state', 'QUEUED');
    Queue::assertPushed(TransmitInvoiceJob::class);
})->with(['FR', 'DE', 'BE', 'WW']);

it('rejects a foreign invoice without lines or parties and an unknown country route', function (): void {
    $this->postJson('/api/v1/openapi-invoice/invoices/FR/send', ['document_number' => 'X'])->assertStatus(422)
        ->assertJsonValidationErrors(['issue_date', 'total_amount_including_tax', 'sender', 'recipient', 'invoice_lines']);
    $this->postJson('/api/v1/openapi-invoice/invoices/IT/send', oaiForeignPayload())->assertNotFound();
});

it('lists the local mirror with filters and never leaks another company', function (): void {
    OaiInvoice::query()->create(['country' => 'IT', 'remote_id' => 'a', 'state' => 'SENT', 'document_number' => 'A-1', 'direction' => 'outgoing']);
    OaiInvoice::query()->create(['country' => 'FR', 'remote_id' => 'b', 'state' => 'DONE', 'document_number' => 'B-1', 'direction' => 'incoming']);
    OaiInvoice::withoutGlobalScopes()->create(['tenant_id' => $this->otherTenant->id, 'country' => 'IT', 'remote_id' => 'c', 'state' => 'SENT', 'document_number' => 'C-1']);

    $this->getJson('/api/v1/openapi-invoice/invoices')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/openapi-invoice/invoices?country=FR')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.document_number', 'B-1');
    $this->getJson('/api/v1/openapi-invoice/invoices?state=SENT&direction=outgoing')->assertOk()->assertJsonCount(1, 'data');

    $foreign = OaiInvoice::withoutGlobalScopes()->where('remote_id', 'c')->firstOrFail();
    $this->getJson('/api/v1/openapi-invoice/invoices/'.$foreign->id)->assertNotFound();
});

it('shows the timeline of an invoice and refreshes it from the API', function (): void {
    $invoice = OaiInvoice::query()->create(['country' => 'IT', 'remote_id' => 'inv-77', 'state' => 'SENT', 'document_number' => '77']);
    Http::fake([OAI_SANDBOX.'/IT-invoices/inv-77' => Http::response(oaiEnvelope(['id' => 'inv-77', 'state' => 'DONE', 'details' => ['sdi_status' => 'RC']]))]);

    $this->postJson('/api/v1/openapi-invoice/invoices/'.$invoice->id.'/refresh')->assertOk()->assertJsonPath('data.state', 'DONE');
    $this->getJson('/api/v1/openapi-invoice/invoices/'.$invoice->id.'/timeline')->assertOk()->assertJsonStructure(['data']);
});

it('only retries an invoice that failed before reaching the API', function (): void {
    Queue::fake();
    $sent = OaiInvoice::query()->create(['country' => 'IT', 'remote_id' => 'ok', 'state' => 'SENT', 'document_number' => '1']);
    $failed = OaiInvoice::query()->create(['country' => 'IT', 'state' => 'FAILED', 'document_number' => '2', 'xml_payload' => oaiXml('2')]);

    $this->postJson('/api/v1/openapi-invoice/invoices/'.$sent->id.'/retry')->assertStatus(422)->assertJsonPath('code', 'invoice_not_retryable');
    $this->postJson('/api/v1/openapi-invoice/invoices/'.$failed->id.'/retry')->assertSuccessful()->assertJsonPath('data.state', 'QUEUED');
    Queue::assertPushed(TransmitInvoiceJob::class);
});

it('maps API failures to problem details', function (int $status, int $http, string $code): void {
    Http::fake(['*' => Http::response(['success' => false, 'message' => 'nope'], $status)]);

    $this->postJson('/api/v1/openapi-invoice/invoices/italian', ['xml' => oaiXml(), 'send_now' => true])->assertStatus($http)->assertJsonPath('code', $code);
})->with([
    'unauthorized' => [401, 422, 'gateway_unauthorized'],
    'payment required' => [402, 422, 'gateway_payment_required'],
    'conflict' => [409, 409, 'gateway_conflict'],
    'unprocessable' => [422, 422, 'gateway_rejected'],
]);

it('keeps read-only roles from transmitting', function (): void {
    Sanctum::actingAs(oaiUser($this->tenant, 'sales'));

    $this->postJson('/api/v1/openapi-invoice/invoices/italian', ['xml' => oaiXml()])->assertForbidden();
    $this->getJson('/api/v1/openapi-invoice/invoices')->assertOk();
});

it('refuses to transmit when the integration is not configured', function (): void {
    $this->setting->forceFill(['is_enabled' => false])->save();

    $this->postJson('/api/v1/openapi-invoice/invoices/italian', ['xml' => oaiXml(), 'send_now' => true])->assertStatus(409);
});
