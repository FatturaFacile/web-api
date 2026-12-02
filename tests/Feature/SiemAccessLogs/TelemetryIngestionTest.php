<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Route;
use Illuminate\Support\Str;
use Modules\SiemAccessLogs\Application\Services\TechnicalErrorRecorder;
use Modules\SiemAccessLogs\Models\SystemTechnicalErrorLog;
use Symfony\Component\HttpKernel\Exception\HttpException;

require_once __DIR__.'/SiemSupport.php';

uses(RefreshDatabase::class);

const SIEM_TRACE = 'abcdef0123456789abcdef0123456789';

beforeEach(function (): void {
    siemSetUp($this, 'owner');
});

test('a signed-in client reports a batch of errors, stored with the tenant, scrubbed and correlated by trace id', function (): void {
    $this->postJson('/api/v1/telemetry/errors', ['errors' => [
        [
            'trace_id' => SIEM_TRACE, 'span_id' => '0123456789abcdef', 'service_component' => 'AngularWeb', 'severity' => 'Error',
            'exception_class' => 'TypeError', 'message' => 'failed with password=hunter2 for CH9300762011623852957',
            'stack_trace' => "at app.js:1\nAuthorization: Bearer abcdefghijkl123456", 'request_route' => '/invoices', 'http_status_code' => 500,
            'context' => ['token' => 'abc', 'page' => 'invoices'],
        ],
        ['trace_id' => SIEM_TRACE, 'service_component' => 'DotNetMicroservice', 'severity' => 'Critical', 'message' => 'ledger sync down'],
    ]])->assertStatus(202)->assertJsonPath('data.accepted', 2);

    $stored = SystemTechnicalErrorLog::query()->forTenant($this->tenant->id)->orderBy('occurred_at')->get();

    expect($stored)->toHaveCount(2)
        ->and($stored[0]->trace_id)->toBe(SIEM_TRACE)
        ->and($stored[0]->span_id)->toBe('0123456789abcdef')
        ->and($stored[0]->message)->not->toContain('hunter2')->not->toContain('CH9300762011623852957')
        ->and($stored[0]->stack_trace_sanitized)->not->toContain('abcdefghijkl123456')
        ->and($stored[0]->context_sanitized)->toBe(['token' => '[REDACTED]', 'page' => 'invoices'])
        ->and($stored[0]->http_status_code)->toBe(500)
        ->and($stored[1]->service_component->value)->toBe('DotNetMicroservice')
        ->and($stored[1]->severity->value)->toBe('Critical');
});

test('the ingestion validates the batch', function (): void {
    $this->postJson('/api/v1/telemetry/errors', ['errors' => []])->assertUnprocessable();
    $this->postJson('/api/v1/telemetry/errors', ['errors' => [['service_component' => 'Nope', 'message' => 'x']]])->assertUnprocessable();
    $this->postJson('/api/v1/telemetry/errors', ['errors' => [['service_component' => 'AngularWeb']]])->assertUnprocessable();
    $this->postJson('/api/v1/telemetry/errors', ['errors' => [['service_component' => 'AngularWeb', 'message' => 'x', 'trace_id' => 'short']]])->assertUnprocessable();
    $this->postJson('/api/v1/telemetry/errors', ['errors' => array_fill(0, 101, ['service_component' => 'AngularWeb', 'message' => 'x'])])->assertUnprocessable();
});

test('an all-zero trace id and a clock far in the future are dropped, not stored', function (): void {
    $this->postJson('/api/v1/telemetry/errors', ['errors' => [[
        'service_component' => 'WpfClient', 'message' => 'x', 'trace_id' => str_repeat('0', 32), 'occurred_at' => now()->addYear()->toIso8601String(),
    ]]])->assertStatus(202);

    $stored = SystemTechnicalErrorLog::query()->forTenant($this->tenant->id)->firstOrFail();

    expect($stored->trace_id)->toBeNull()->and($stored->occurred_at->isFuture())->toBeFalse();
});

test('a visitor who is not signed in reports client errors without a tenant, and cannot pose as the API or a worker', function (): void {
    $this->withoutHeader('X-Tenant-Id')->postJson('/api/v1/telemetry/errors/public', ['errors' => [
        ['service_component' => 'AngularWeb', 'message' => 'boot failed', 'trace_id' => SIEM_TRACE],
        ['service_component' => 'CoreApiLaravel', 'message' => 'spoofed'],
        ['service_component' => 'QueueWorker', 'message' => 'spoofed'],
    ]])->assertStatus(202)->assertJsonPath('data.accepted', 1);

    $stored = SystemTechnicalErrorLog::query()->whereNull('tenant_id')->get();

    expect($stored)->toHaveCount(1)->and($stored[0]->service_component->value)->toBe('AngularWeb');
});

test('the public ingestion is throttled and the authenticated one needs a session', function (): void {
    $routes = collect(Route::getRoutes()->getRoutes())->keyBy(fn (Illuminate\Routing\Route $route): string => $route->uri());

    expect($routes['api/v1/telemetry/errors/public']->gatherMiddleware())->toContain('throttle:30,1')->not->toContain('auth:sanctum')
        ->and($routes['api/v1/telemetry/errors']->gatherMiddleware())->toContain('auth:sanctum', 'tenant');
});

test('a server exception is recorded with its W3C trace and the tenant, scrubbed, as a Laravel API error', function (): void {
    $request = Request::create('/api/v1/invoices', 'POST', [], [], [], ['HTTP_TRACEPARENT' => '00-'.SIEM_TRACE.'-0123456789abcdef-01']);
    app(TenantContext::class)->setTenant($this->tenant);

    app(TechnicalErrorRecorder::class)->recordThrowable(new RuntimeException('db down password=hunter2'), $request);

    $stored = SystemTechnicalErrorLog::query()->forTenant($this->tenant->id)->firstOrFail();

    expect($stored->service_component->value)->toBe('CoreApiLaravel')
        ->and($stored->severity->value)->toBe('Error')
        ->and($stored->trace_id)->toBe(SIEM_TRACE)
        ->and($stored->span_id)->toBe('0123456789abcdef')
        ->and($stored->exception_class)->toBe(RuntimeException::class)
        ->and($stored->message)->toBe('db down password=[REDACTED]')
        ->and($stored->http_status_code)->toBe(500)
        ->and($stored->stack_trace_sanitized)->not->toBeEmpty();
});

test('the answers to a bad request are not recorded as technical errors, a gateway failure is', function (): void {
    $recorder = app(TechnicalErrorRecorder::class);
    app(TenantContext::class)->setTenant($this->tenant);

    foreach ([401, 403, 404, 405, 419, 422, 429] as $status) {
        $recorder->recordThrowable(new HttpException($status, 'nope'), null);
    }
    expect(SystemTechnicalErrorLog::query()->count())->toBe(0);

    $recorder->recordThrowable(new HttpException(502, 'bad gateway'), null);

    expect(SystemTechnicalErrorLog::query()->count())->toBe(1);
});

test('the technical errors are searched by trace id, component and severity, with the trend series and the trace timeline', function (): void {
    foreach ([['AngularWeb', 'Warning', 404], ['CoreApiLaravel', 'Error', 500], ['DotNetMicroservice', 'Critical', 503]] as [$component, $severity, $status]) {
        $this->postJson('/api/v1/telemetry/errors', ['errors' => [[
            'trace_id' => SIEM_TRACE, 'service_component' => $component, 'severity' => $severity, 'message' => $component.' failed', 'http_status_code' => $status,
        ]]])->assertStatus(202);
    }
    $this->postJson('/api/v1/telemetry/errors', ['errors' => [['trace_id' => str_repeat('1', 32), 'service_component' => 'WpfClient', 'message' => 'other trace']]])->assertStatus(202);

    $this->getJson(SIEM_API.'/technical-errors')->assertOk()->assertJsonCount(4, 'data.errors');
    $this->getJson(SIEM_API.'/technical-errors?trace_id='.SIEM_TRACE)->assertOk()->assertJsonCount(3, 'data.errors');
    $this->getJson(SIEM_API.'/technical-errors?service_component=WpfClient')->assertOk()->assertJsonCount(1, 'data.errors');
    $this->getJson(SIEM_API.'/technical-errors?severity=Critical')->assertOk()->assertJsonCount(1, 'data.errors');

    $series = $this->getJson(SIEM_API.'/technical-errors?bucket=day')->assertOk()->json('data.series');

    expect($series)->toHaveCount(1)
        ->and($series[0]['http_4xx'])->toBe(1)
        ->and($series[0]['http_5xx'])->toBe(2);

    $this->getJson(SIEM_API.'/technical-errors/trace/'.SIEM_TRACE)->assertOk()
        ->assertJsonPath('data.trace_id', SIEM_TRACE)
        ->assertJsonCount(3, 'data.timeline')
        ->assertJsonPath('data.components', ['AngularWeb', 'CoreApiLaravel', 'DotNetMicroservice']);
});

test('the technical errors of another company are never visible', function (): void {
    SystemTechnicalErrorLog::query()->create([
        'tenant_id' => $this->otherTenant->id, 'trace_id' => SIEM_TRACE, 'service_component' => 'AngularWeb', 'severity' => 'Error',
        'message' => 'foreign', 'occurred_at' => now(),
    ]);

    $this->getJson(SIEM_API.'/technical-errors?trace_id='.SIEM_TRACE)->assertOk()->assertJsonCount(0, 'data.errors');
    $this->getJson(SIEM_API.'/technical-errors/trace/'.SIEM_TRACE)->assertOk()->assertJsonCount(0, 'data.timeline');
});

test('the slow database queries of the observability module join the trend series', function (): void {
    DB::table('observability_slow_queries')->insert([
        'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'kind' => 'slow', 'fingerprint' => sha1('q'), 'sql_text' => 'select 1',
        'duration_ms' => 900, 'execution_count' => 1, 'plan_status' => 'skipped', 'captured_at' => now()->subMinutes(5), 'created_at' => now(), 'updated_at' => now(),
    ]);

    $series = $this->getJson(SIEM_API.'/technical-errors')->assertOk()->json('data.series');

    expect(collect($series)->sum('slow_queries'))->toBe(1);
});
