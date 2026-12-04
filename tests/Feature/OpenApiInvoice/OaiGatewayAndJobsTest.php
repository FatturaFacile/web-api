<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Sleep;
use Modules\OpenApiInvoice\Application\Services\InvoiceService;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiEnvironment;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiGatewayException;
use Modules\OpenApiInvoice\Infrastructure\Gateways\ApiCallLogger;
use Modules\OpenApiInvoice\Infrastructure\Gateways\HttpOpenApiInvoiceGateway;
use Modules\OpenApiInvoice\Infrastructure\Gateways\OpenApiHttpTransport;
use Modules\OpenApiInvoice\Infrastructure\Jobs\TransmitInvoiceJob;
use Modules\OpenApiInvoice\Models\OaiApiLog;
use Modules\OpenApiInvoice\Models\OaiInvoice;

require_once __DIR__.'/OaiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    oaiSetUp($this);
    Sleep::fake();
    config(['openapi_invoice.http_retries' => 3, 'openapi_invoice.http_retry_base_ms' => 100]);
});

function oaiGateway(): HttpOpenApiInvoiceGateway
{
    return new HttpOpenApiInvoiceGateway(new OpenApiHttpTransport(OpenApiEnvironment::Sandbox, 'tok_test_1234567890', 10, app(ApiCallLogger::class)));
}

it('retries a 5xx with a growing wait and succeeds on the next answer', function (): void {
    Http::fake([OAI_SANDBOX.'/IT-configurations*' => Http::sequence()
        ->push(['success' => false, 'message' => 'boom'], 503)
        ->push(['success' => false, 'message' => 'boom'], 500)
        ->push(oaiEnvelope([['fiscal_id' => '01234567890']]))]);

    $response = oaiGateway()->listConfigurations(OpenApiCountry::Italy);

    expect($response->records())->toHaveCount(1);
    Http::assertSentCount(3);
    Sleep::assertSleptTimes(2);
    expect(OaiApiLog::query()->firstOrFail()->attempts)->toBe(3);
});

it('honours Retry-After on a 429 and gives up after the configured attempts', function (): void {
    Http::fake([OAI_SANDBOX.'/IT-configurations*' => Http::response(['success' => false, 'message' => 'slow down'], 429, ['Retry-After' => '2'])]);

    try {
        oaiGateway()->listConfigurations(OpenApiCountry::Italy);
        $this->fail('The 429 must surface once the retries ran out.');
    } catch (OpenApiGatewayException $e) {
        expect($e->errorCode())->toBe('gateway_rate_limited')->and($e->isTransient())->toBeTrue()->and($e->httpStatus())->toBe(429);
    }

    Http::assertSentCount(3);
    Sleep::assertSlept(fn ($duration) => $duration->totalMilliseconds === 2000.0);
});

it('does not retry a final refusal', function (int $status, string $code): void {
    Http::fake(['*' => Http::response(['success' => false, 'message' => 'refused', 'error' => 'E_REFUSED'], $status)]);

    try {
        oaiGateway()->getInvoice(OpenApiCountry::France, 'x');
        $this->fail('The refusal must surface.');
    } catch (OpenApiGatewayException $e) {
        expect($e->errorCode())->toBe($code)->and($e->isTransient())->toBeFalse()->and($e->remoteCode)->toBe('E_REFUSED');
    }

    Http::assertSentCount(1);
})->with([[401, 'gateway_unauthorized'], [403, 'gateway_forbidden'], [404, 'gateway_not_found'], [422, 'gateway_rejected'], [424, 'gateway_dependency_failed']]);

it('reports an unreachable API as a transient gateway error', function (): void {
    Http::fake(['*' => fn () => throw new ConnectionException('timeout')]);

    try {
        oaiGateway()->listConfigurations(OpenApiCountry::Germany);
        $this->fail('The outage must surface.');
    } catch (OpenApiGatewayException $e) {
        expect($e->errorCode())->toBe('gateway_unreachable')->and($e->isTransient())->toBeTrue()->and($e->httpStatus())->toBe(503);
    }
});

it('sends the token as a bearer credential and per country paths', function (): void {
    Http::fake(['*' => Http::response(oaiEnvelope([]))]);

    oaiGateway()->listConfigurations(OpenApiCountry::France);
    oaiGateway()->listInvoices(OpenApiCountry::Belgium, ['state' => ['NEW', 'SENT'], 'limit' => 50]);

    Http::assertSent(fn (Request $r) => str_ends_with($r->url(), '/FR-configurations') && $r->hasHeader('Authorization', 'Bearer tok_test_1234567890'));
    Http::assertSent(fn (Request $r) => str_contains($r->url(), '/BE-invoices') && str_contains(urldecode($r->url()), 'state=NEW,SENT') && str_contains($r->url(), 'limit=50'));
});

it('logs every call tenant scoped, redacted and without the document bodies', function (): void {
    Http::fake(['*' => Http::response(oaiEnvelope(['id' => 'x']))]);

    oaiGateway()->validateItalianInvoice(oaiXml());
    oaiGateway()->createConfiguration(OpenApiCountry::Italy, ['fiscal_id' => '1', 'receipts_authentication' => ['password' => 'p4ss', 'pin' => '1234']]);

    $logs = OaiApiLog::query()->get();
    expect($logs)->toHaveCount(2)->and(json_encode($logs->toArray()))->not->toContain('p4ss')->and(json_encode($logs->toArray()))->not->toContain('<FatturaElettronica');
    expect(OaiApiLog::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(2);
});

it('transmits a queued invoice from the job and stores the answer', function (): void {
    Queue::fake();
    $invoice = app(InvoiceService::class)->queueItalian(oaiXml('55/A'));
    Queue::fake(); // forget the dispatch of queueItalian; the job is run by hand below.
    Http::fake([OAI_SANDBOX.'/IT-invoices' => Http::response(oaiEnvelope(['id' => 'remote-55', 'state' => 'SENT']))]);

    (new TransmitInvoiceJob($invoice->id, (string) $this->tenant->id))->handle(app(TenantContext::class), app(InvoiceService::class));

    $invoice->refresh();
    expect($invoice->remote_id)->toBe('remote-55')->and($invoice->state->value)->toBe('SENT')->and($invoice->transmitted_at)->not->toBeNull();
});

it('marks the invoice failed after a final refusal without retrying the job', function (): void {
    Queue::fake();
    $invoice = app(InvoiceService::class)->queueItalian(oaiXml('56/A'));
    Http::fake(['*' => Http::response(['success' => false, 'message' => 'invalid recipient'], 422)]);

    (new TransmitInvoiceJob($invoice->id, (string) $this->tenant->id))->handle(app(TenantContext::class), app(InvoiceService::class));

    $invoice->refresh();
    expect($invoice->state->value)->toBe('FAILED')->and($invoice->error_code)->toBe('gateway_rejected');
});

it('rethrows a transient failure so the queue retries, then fails the invoice when the attempts run out', function (): void {
    Queue::fake();
    $invoice = app(InvoiceService::class)->queueItalian(oaiXml('57/A'));
    Http::fake(['*' => Http::response(['success' => false, 'message' => 'down'], 503)]);
    $job = new TransmitInvoiceJob($invoice->id, (string) $this->tenant->id);

    expect(fn () => $job->handle(app(TenantContext::class), app(InvoiceService::class)))->toThrow(OpenApiGatewayException::class);
    expect($job->tries)->toBe(5)->and($job->backoff())->toBe([30, 120, 600, 1800]);

    $job->failed(new OpenApiGatewayException(503, 'down'));
    expect(OaiInvoice::query()->findOrFail($invoice->id)->state->value)->toBe('FAILED');
});
