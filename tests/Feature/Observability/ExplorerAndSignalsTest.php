<?php

declare(strict_types=1);

use Illuminate\Support\Facades\File;
use Illuminate\Support\Str;
use Modules\Observability\Explorer\LogExplorer;

require_once __DIR__.'/OpsSupport.php';

it('finds the sampled requests of a correlation id with the slow queries of the same trace', function (): void {
    obsPlatformAdmin();
    $trace = str_repeat('a', 32);
    obsEndpointSample(['correlation_id' => 'corr-id-0000001', 'trace_id' => $trace, 'status_code' => 500, 'route' => '/api/v1/invoices']);
    obsEndpointSample(['correlation_id' => 'corr-id-0000002', 'trace_id' => str_repeat('d', 32)]);
    obsSlowQuery(['trace_id' => $trace, 'sql_text' => 'select * from invoices']);
    obsSlowQuery(['trace_id' => str_repeat('d', 32), 'sql_text' => 'select * from other']);

    $data = $this->getJson(OBS_ADMIN_API.'/explorer?correlation_id=corr-id-0000001')->assertOk()->json('data');

    expect($data['requests'])->toHaveCount(1)
        ->and($data['requests'][0]['trace_id'])->toBe($trace)
        ->and($data['requests'][0]['status_code'])->toBe(500)
        ->and($data['queries'])->toHaveCount(1)
        ->and($data['queries'][0]['sql'])->toBe('select * from invoices');
});

it('filters by trace id, tenant, status class, route and time frame', function (): void {
    obsPlatformAdmin();
    $tenant = (string) Str::uuid();
    obsEndpointSample(['tenant_id' => $tenant, 'trace_id' => str_repeat('1', 32), 'status_code' => 404, 'route' => '/api/v1/customers/{id}', 'captured_at' => now()->subHours(2)]);
    obsEndpointSample(['tenant_id' => $tenant, 'trace_id' => str_repeat('2', 32), 'status_code' => 503, 'route' => '/api/v1/invoices']);
    obsEndpointSample(['tenant_id' => (string) Str::uuid(), 'trace_id' => str_repeat('3', 32), 'status_code' => 200]);

    expect($this->getJson(OBS_ADMIN_API.'/explorer?trace_id='.str_repeat('2', 32))->json('data.requests'))->toHaveCount(1);
    expect($this->getJson(OBS_ADMIN_API.'/explorer?tenant_id='.$tenant)->json('data.requests'))->toHaveCount(2);
    expect($this->getJson(OBS_ADMIN_API.'/explorer?tenant_id='.$tenant.'&status=5xx')->json('data.requests'))->toHaveCount(1);
    expect($this->getJson(OBS_ADMIN_API.'/explorer?tenant_id='.$tenant.'&status=404')->json('data.requests.0.route'))->toBe('/api/v1/customers/{id}');
    expect($this->getJson(OBS_ADMIN_API.'/explorer?tenant_id='.$tenant.'&route=invoices')->json('data.requests'))->toHaveCount(1);
    expect($this->getJson(OBS_ADMIN_API.'/explorer?tenant_id='.$tenant.'&from='.urlencode(now()->subHour()->toIso8601String()))->json('data.requests'))->toHaveCount(1);
});

it('treats LIKE wildcards of the route filter literally', function (): void {
    obsPlatformAdmin();
    obsEndpointSample(['correlation_id' => 'corr-id-0000009', 'route' => '/api/v1/invoices']);

    expect($this->getJson(OBS_ADMIN_API.'/explorer?correlation_id=corr-id-0000009&route=%25')->json('data.requests'))->toHaveCount(0);
});

it('validates the explorer filters', function (): void {
    obsPlatformAdmin();

    $this->getJson(OBS_ADMIN_API.'/explorer?trace_id=not-a-trace')->assertUnprocessable()->assertJsonValidationErrors(['trace_id']);
    $this->getJson(OBS_ADMIN_API.'/explorer?status=9xx')->assertUnprocessable()->assertJsonValidationErrors(['status']);
    $this->getJson(OBS_ADMIN_API.'/explorer?tenant_id=nope')->assertUnprocessable()->assertJsonValidationErrors(['tenant_id']);
    $this->getJson(OBS_ADMIN_API.'/explorer?limit=5000')->assertUnprocessable()->assertJsonValidationErrors(['limit']);
});

it('searches the structured log by correlation id, trace id, tenant and level', function (): void {
    $directory = storage_path('framework/testing/obs-logs-'.Str::random(6));
    File::ensureDirectoryExists($directory);
    $path = $directory.'/observability.log';
    $line = fn (string $message, string $level, array $extra): string => json_encode([
        'message' => $message, 'context' => [], 'level_name' => $level, 'datetime' => now()->toIso8601String(), 'extra' => $extra,
    ])."\n";
    File::put($path, $line('first', 'INFO', ['correlation_id' => 'corr-id-0000001', 'tenant_id' => 't-1'])
        .$line('second', 'ERROR', ['correlation_id' => 'corr-id-0000001', 'trace_id' => str_repeat('a', 32)])
        .$line('other', 'ERROR', ['correlation_id' => 'corr-id-0000002'])
        ."not json at all\n");
    config(['observability.explorer.log_path' => $path]);

    $explorer = app(LogExplorer::class);

    expect($explorer->search(['correlation_id' => 'corr-id-0000001']))->toHaveCount(2)
        ->and($explorer->search(['correlation_id' => 'corr-id-0000001'])[0]['message'])->toBe('second')
        ->and($explorer->search(['trace_id' => str_repeat('a', 32)]))->toHaveCount(1)
        ->and($explorer->search(['tenant_id' => 't-1']))->toHaveCount(1)
        ->and($explorer->search(['level' => 'error']))->toHaveCount(2)
        ->and($explorer->search(['text' => 'OTHE']))->toHaveCount(1)
        ->and($explorer->search(['correlation_id' => 'missing-id-1']))->toBe([]);

    File::deleteDirectory($directory);
});

it('returns the log lines through the API and an empty list when there is no log file', function (): void {
    obsPlatformAdmin();
    config(['observability.explorer.log_path' => storage_path('framework/testing/does-not-exist.log')]);

    $this->getJson(OBS_ADMIN_API.'/explorer?correlation_id=corr-id-0000001')->assertOk()->assertJsonPath('data.logs', []);
});

it('serves the golden signals with a time series and the open incident counts', function (): void {
    obsPlatformAdmin();
    opsTrafficWindow(errors: 20);
    opsIncident(['severity' => 'critical']);
    opsIncident(['severity' => 'warning']);
    opsIncident(['severity' => 'warning', 'status' => 'resolved', 'resolved_at' => now()]);

    $data = $this->getJson(OBS_ADMIN_API.'/golden-signals?window_minutes=15&points=5')->assertOk()->json('data');

    expect($data['has_data'])->toBeTrue()
        ->and($data['current']['requests'])->toBe(1000)
        ->and($data['current']['error_rate_percent'])->toBe(2.0)
        ->and($data['current']['p95_ms'])->toBeGreaterThan(0.0)
        ->and($data['open_incidents'])->toBe(['info' => 0, 'warning' => 1, 'critical' => 1])
        ->and($data['series'])->toBeArray()
        ->and($data['last_snapshot_at'])->not->toBeNull();
});

it('reports no data instead of failing on an empty installation', function (): void {
    obsPlatformAdmin();

    $this->getJson(OBS_ADMIN_API.'/golden-signals')->assertOk()->assertJsonPath('data.has_data', false)->assertJsonPath('data.series', []);
    $this->getJson(OBS_ADMIN_API.'/golden-signals?window_minutes=1')->assertUnprocessable();
});

it('exposes the new gauges on the Prometheus endpoint', function (): void {
    config(['observability.metrics.token' => 'scrape-secret']);
    opsIncident(['severity' => 'critical']);

    $body = $this->withHeader('Authorization', 'Bearer scrape-secret')->get('/metrics')->assertOk()->getContent();

    expect($body)->toContain('fatturafacile_queue_workers_active')
        ->and($body)->toContain('fatturafacile_alert_incidents_open{severity="critical"} 1')
        ->and($body)->toContain('fatturafacile_process_memory_bytes');
});
