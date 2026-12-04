<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Facades\Storage;
use Modules\PlatformScalability\Services\HealthProbe;

require_once __DIR__.'/ScaleSupport.php';

test('the liveness probe answers without authentication or tenant', function (): void {
    $this->getJson('/api/health')->assertOk()->assertJsonPath('status', 'ok');
});

test('the readiness probe checks database, cache, queue and storage and reports no details', function (): void {
    config(['scalability.tasks.disk' => 'ps-tasks']);
    Storage::fake('ps-tasks');

    $response = $this->getJson('/api/readiness')->assertOk()->assertJsonPath('status', 'ok');

    expect(array_keys($response->json('checks')))->toBe(['database', 'cache', 'queue', 'storage'])
        ->and(collect($response->json('checks'))->pluck('status')->unique()->all())->toBe(['ok']);
    expect($response->headers->get('Cache-Control'))->toContain('no-store');
});

test('the readiness probe answers 503 and names the failed check when a dependency is down', function (): void {
    config(['scalability.tasks.disk' => 'missing-disk']);

    $response = $this->getJson('/api/readiness')->assertStatus(503)->assertJsonPath('status', 'degraded');

    expect($response->json('checks.storage.status'))->toBe('fail')->and($response->json('checks.database.status'))->toBe('ok');
});

test('the readiness probe fails the cache check when the store does not answer', function (): void {
    config(['scalability.tasks.disk' => 'ps-tasks']);
    Storage::fake('ps-tasks');
    Cache::shouldReceive('put')->andThrow(new RuntimeException('redis down'));

    $report = app(HealthProbe::class)->readiness();

    expect($report['status'])->toBe('degraded')->and($report['checks']['cache']['status'])->toBe('fail');
});

test('every API response carries its timing and statement count', function (): void {
    psSetUp($this);

    $response = $this->getJson(PS_API.'/limits')->assertOk();

    expect($response->headers->get('Server-Timing'))->toContain('app;dur=')
        ->and((int) $response->headers->get('X-Perf-Queries'))->toBeGreaterThan(0)
        ->and($response->headers->get('X-Perf-Budget'))->toBe('ok');
});

test('a request over the query budget is flagged and logged with route, tenant and counts', function (): void {
    psSetUp($this);
    config(['scalability.budgets.classes.cached.max_queries' => 0]);
    Log::spy();

    $response = $this->getJson(PS_API.'/limits')->assertOk();

    expect($response->headers->get('X-Perf-Budget'))->toBe('exceeded');
    Log::shouldHaveReceived('warning')->withArgs(fn (string $message, array $context = []): bool => $message === 'performance budget exceeded'
        && $context['route'] === 'platform.limits' && $context['tenant_id'] === $this->tenant->id && $context['class'] === 'cached');
});

test('the budget monitor can be switched off', function (): void {
    psSetUp($this);
    config(['scalability.budgets.enabled' => false]);

    $response = $this->getJson(PS_API.'/limits')->assertOk();

    expect($response->headers->has('X-Perf-Budget'))->toBeFalse();
});

test('the composite indexes of the heavy lists exist, tenant first', function (): void {
    $indexed = static function (string $table, array $columns): bool {
        foreach (Schema::getIndexes($table) as $index) {
            if (array_slice($index['columns'], 0, count($columns)) === $columns) {
                return true;
            }
        }

        return false;
    };

    expect($indexed('invoices', ['tenant_id', 'status', 'date']))->toBeTrue()
        ->and($indexed('contacts', ['tenant_id', 'company_name']))->toBeTrue()
        ->and($indexed('products', ['tenant_id', 'sku']))->toBeTrue()
        ->and($indexed('audit_logs', ['tenant_id', 'occurred_at']))->toBeTrue()
        ->and($indexed('background_tasks', ['tenant_id', 'status', 'created_at']))->toBeTrue();
});

test('the stateless audit lists the shared services and passes on shared drivers', function (): void {
    config(['session.driver' => 'redis', 'cache.default' => 'redis', 'cache.stores.redis.driver' => 'redis', 'queue.default' => 'redis', 'queue.connections.redis.driver' => 'redis',
        'filesystems.default' => 's3', 'filesystems.disks.s3.driver' => 's3', 'scalability.tasks.disk' => 's3']);

    $this->artisan('scalability:stateless-audit')->assertSuccessful();

    config(['session.driver' => 'file']);
    $this->artisan('scalability:stateless-audit --strict')->assertFailed();
});

test('the benchmark and the volume seeder refuse to run without their inputs', function (): void {
    $this->artisan('scalability:benchmark')->assertFailed();
    $this->artisan('scalability:seed-volume')->assertFailed();
});

test('the volume seeder loads rows into one tenant and purges them again', function (): void {
    psSetUp($this);

    $this->artisan('scalability:seed-volume', ['--tenant' => $this->tenant->id, '--contacts' => 30, '--products' => 20])->assertSuccessful();

    expect(DB::table('contacts')->where('tenant_id', $this->tenant->id)->where('email', 'like', 'seed-vol-%')->count())->toBe(30)
        ->and(DB::table('products')->where('tenant_id', $this->tenant->id)->count())->toBe(20)
        ->and(DB::table('contacts')->where('tenant_id', $this->otherTenant->id)->count())->toBe(0);

    $this->artisan('scalability:seed-volume', ['--tenant' => $this->tenant->id, '--purge' => true])->assertSuccessful();

    expect(DB::table('contacts')->where('tenant_id', $this->tenant->id)->count())->toBe(0);
});

test('the benchmark measures the endpoints of the budget classes', function (): void {
    psSetUp($this);
    config(['scalability.benchmark.endpoints' => [['name' => 'limits', 'path' => '/api/v1/platform/limits', 'class' => 'cached']], 'scalability.budgets.classes.cached.p95_ms' => 60_000]);

    $this->artisan('scalability:benchmark', ['--tenant' => $this->tenant->id, '--user' => $this->actor->id, '--iterations' => 5])
        ->expectsOutputToContain('limits')->assertSuccessful();
});
