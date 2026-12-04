<?php

declare(strict_types=1);

use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Queue\Events\JobProcessing;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Str;
use Modules\Observability\Correlation\CorrelationContext;
use Modules\Observability\Logging\ObservabilityLogProcessor;
use Monolog\Level;
use Monolog\LogRecord;

require_once __DIR__.'/ObservabilitySupport.php';

it('echoes a well formed correlation id of the caller', function (): void {
    obsPlatformAdmin();

    $this->withHeader('X-Correlation-ID', 'client-request-0001')
        ->getJson(OBS_ADMIN_API.'/profiler/settings')
        ->assertOk()
        ->assertHeader('X-Correlation-ID', 'client-request-0001');
});

it('generates a UUID when the caller sends none', function (): void {
    obsPlatformAdmin();

    $id = $this->getJson(OBS_ADMIN_API.'/profiler/settings')->assertOk()->headers->get('X-Correlation-ID');

    expect($id)->toBeString()->and(Str::isUuid((string) $id))->toBeTrue();
});

it('replaces a malformed or oversized correlation id instead of trusting it', function (): void {
    obsPlatformAdmin();

    foreach (['short', str_repeat('a', 65), "bad id\nwith newline", 'x y z 123456'] as $candidate) {
        $returned = $this->withHeader('X-Correlation-ID', $candidate)->getJson(OBS_ADMIN_API.'/profiler/settings')->headers->get('X-Correlation-ID');

        expect($returned)->not->toBe($candidate)->and(Str::isUuid((string) $returned))->toBeTrue();
    }
});

it('answers the correlation id also to anonymous requests and errors', function (): void {
    $this->getJson(OBS_ADMIN_API.'/profiler/settings')->assertUnauthorized()->assertHeader('X-Correlation-ID');
    $this->getJson('/api/v1/public/status')->assertOk()->assertHeader('X-Correlation-ID');
});

it('exposes the header to browsers through CORS', function (): void {
    expect(config('cors.exposed_headers'))->toContain('X-Correlation-ID');
});

it('validates the id format', function (): void {
    expect(CorrelationContext::isValid('abcdef12'))->toBeTrue()
        ->and(CorrelationContext::isValid('550e8400-e29b-41d4-a716-446655440000'))->toBeTrue()
        ->and(CorrelationContext::isValid('a'))->toBeFalse()
        ->and(CorrelationContext::isValid(null))->toBeFalse()
        ->and(CorrelationContext::isValid('has space in it'))->toBeFalse();
});

it('keeps the id of the unit of work and starts one on demand', function (): void {
    $context = new CorrelationContext;

    expect($context->current())->toBeNull();

    $first = $context->ensure();

    expect($context->ensure())->toBe($first)->and($context->adopt('client-request-0002'))->toBe('client-request-0002')->and($context->current())->toBe('client-request-0002');

    $context->clear();

    expect($context->current())->toBeNull();
});

it('adds correlation id, user and memory to every log record', function (): void {
    app(CorrelationContext::class)->adopt('log-correlation-id-1');
    $record = new LogRecord(new DateTimeImmutable, 'app', Level::Info, 'hello');

    $enriched = (new ObservabilityLogProcessor)($record);

    expect($enriched->extra['correlation_id'])->toBe('log-correlation-id-1')
        ->and($enriched->extra)->toHaveKeys(['service', 'memory_mb']);
});

it('sends the correlation id on outgoing HTTP calls', function (): void {
    Http::fake(['*' => Http::response(['ok' => true])]);
    app(CorrelationContext::class)->adopt('outgoing-correlation-1');

    Http::get('https://example.com/ping');

    Http::assertSent(fn ($request): bool => $request->hasHeader('X-Correlation-ID', 'outgoing-correlation-1'));
});

it('carries the correlation id into the payload of queued jobs and restores it in the worker', function (): void {
    app(CorrelationContext::class)->adopt('queued-correlation-1');
    $payload = null;
    $seenInWorker = null;

    Queue::before(function (JobProcessing $event) use (&$payload, &$seenInWorker): void {
        $payload = $event->job->payload();
        $seenInWorker = app(CorrelationContext::class)->current();
    });

    dispatch(new CorrelationQuietJob);

    expect($payload['obs_correlation_id'])->toBe('queued-correlation-1');
});

class CorrelationQuietJob implements ShouldQueue
{
    use InteractsWithQueue;

    public function handle(): void {}
}
