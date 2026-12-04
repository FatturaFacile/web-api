<?php

declare(strict_types=1);

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Str;
use Modules\Observability\Alerting\AlertRuleEvaluator;
use Modules\Observability\Domain\Enums\AlertMetric;
use Modules\Observability\Metrics\MetricCatalog;
use Modules\Observability\Metrics\MetricsRegistry;
use Modules\Observability\Snapshots\MetricSnapshotRecorder;
use Modules\Observability\Snapshots\WindowStatsCalculator;

require_once __DIR__.'/OpsSupport.php';

beforeEach(function (): void {
    app(MetricsRegistry::class)->flush();
});

function opsEvaluate(): array
{
    return app(AlertRuleEvaluator::class)->evaluate();
}

it('computes the window of a rule from two snapshots', function (): void {
    opsTrafficWindow(errors: 50);

    $stats = app(WindowStatsCalculator::class)->platform(10);

    expect($stats->hasData)->toBeTrue()
        ->and($stats->requests)->toBe(1000)
        ->and($stats->errors)->toBe(50)
        ->and($stats->errorRatePercent())->toBe(5.0)
        ->and($stats->p95Ms)->toBeGreaterThan(100.0)->toBeLessThanOrEqual(500.0)
        ->and($stats->p50Ms)->toBeLessThanOrEqual(100.0);
});

it('treats a counter reset as traffic since the reset instead of a negative number', function (): void {
    opsSnapshot(['recorded_at' => now()->subMinutes(2), 'requests_total' => 5000, 'errors_total' => 100]);
    opsSnapshot(['recorded_at' => now(), 'requests_total' => 40, 'errors_total' => 1]);

    $stats = app(WindowStatsCalculator::class)->platform(10);

    expect($stats->requests)->toBe(40)->and($stats->errors)->toBe(1);
});

it('has no data, and therefore no alert, with fewer than two snapshots', function (): void {
    opsRule();
    opsSnapshot();

    expect(opsEvaluate())->toMatchArray(['evaluated' => 0, 'skipped' => 1, 'opened' => 0]);
    expect(DB::table('observability_alert_incidents')->count())->toBe(0);
});

it('opens an incident when the threshold is crossed and records the observed value', function (): void {
    $rule = opsRule(['threshold' => 5, 'component' => null]);
    opsTrafficWindow(errors: 100);

    $summary = opsEvaluate();

    expect($summary['opened'])->toBe(1);
    $incident = DB::table('observability_alert_incidents')->first();
    expect($incident->rule_id)->toBe($rule)
        ->and($incident->status)->toBe('open')
        ->and($incident->severity)->toBe('critical')
        ->and($incident->component)->toBe('core_api')
        ->and((float) $incident->observed_value)->toBe(10.0)
        ->and((float) $incident->threshold)->toBe(5.0);
});

it('stays quiet while the metric is within the threshold', function (): void {
    opsRule(['threshold' => 5]);
    opsTrafficWindow(errors: 10);

    expect(opsEvaluate())->toMatchArray(['evaluated' => 1, 'opened' => 0]);
});

it('does not duplicate an incident that is still open and keeps counting occurrences', function (): void {
    opsRule(['threshold' => 5]);
    opsTrafficWindow(errors: 100);

    opsEvaluate();
    opsEvaluate();
    opsEvaluate();

    expect(DB::table('observability_alert_incidents')->count())->toBe(1)
        ->and((int) DB::table('observability_alert_incidents')->value('occurrences'))->toBe(3);
});

it('auto-resolves the incident when the metric recovers', function (): void {
    $rule = opsRule(['threshold' => 5]);
    opsTrafficWindow(errors: 100);
    opsEvaluate();

    // Ten minutes later a healthy minute of traffic follows.
    $this->travel(10)->minutes();
    DB::table('observability_alert_rules')->where('id', $rule)->update(['window_minutes' => 1]);
    opsSnapshot(['recorded_at' => now()->subSeconds(30), 'requests_total' => 1000, 'errors_total' => 100]);
    opsSnapshot(['recorded_at' => now(), 'requests_total' => 2000, 'errors_total' => 100]);

    $summary = opsEvaluate();

    expect($summary['resolved'])->toBe(1);
    $incident = DB::table('observability_alert_incidents')->first();
    expect($incident->status)->toBe('resolved')->and($incident->resolved_at)->not->toBeNull();
});

it('needs the configured number of consecutive breaches before opening', function (): void {
    $rule = opsRule(['threshold' => 5, 'consecutive_breaches' => 3]);
    opsTrafficWindow(errors: 100);

    opsEvaluate();
    opsEvaluate();

    expect(DB::table('observability_alert_incidents')->count())->toBe(0)
        ->and((int) DB::table('observability_alert_rules')->where('id', $rule)->value('breach_count'))->toBe(2);

    opsEvaluate();

    expect(DB::table('observability_alert_incidents')->count())->toBe(1);
});

it('resets the breach count when the metric recovers in between', function (): void {
    $rule = opsRule(['threshold' => 5, 'consecutive_breaches' => 2]);
    DB::table('observability_alert_rules')->where('id', $rule)->update(['breach_count' => 1]);
    opsTrafficWindow(errors: 0);

    opsEvaluate();

    expect((int) DB::table('observability_alert_rules')->where('id', $rule)->value('breach_count'))->toBe(0);
});

it('supports the comparison operators and every metric', function (): void {
    expect(AlertRuleEvaluator::compare(5, '>', 4))->toBeTrue()
        ->and(AlertRuleEvaluator::compare(5, '>', 5))->toBeFalse()
        ->and(AlertRuleEvaluator::compare(5, '>=', 5))->toBeTrue()
        ->and(AlertRuleEvaluator::compare(1, '<', 2))->toBeTrue()
        ->and(AlertRuleEvaluator::compare(2, '<=', 2))->toBeTrue()
        ->and(AlertRuleEvaluator::compare(2, '=', 2.00001))->toBeTrue()
        ->and(AlertRuleEvaluator::compare(2, '!=', 3))->toBeFalse();

    opsSnapshot(['recorded_at' => now()->subMinutes(5)]);
    opsSnapshot(['queue_depth' => 250, 'workers_active' => 0, 'health_failures' => 1, 'db_connections' => 90, 'db_max_connections' => 100, 'connectors' => json_encode(['sdi' => 'outage', 'vies' => 'operational'])]);
    $stats = app(WindowStatsCalculator::class)->platform(10);

    foreach ([
        'queue_depth' => 250.0, 'workers_active' => 0.0, 'health_check_failures' => 1.0, 'db_connection_saturation' => 90.0, 'connectors_down' => 1.0, 'db_slow_queries' => 0.0,
    ] as $metric => $expected) {
        expect(AlertRuleEvaluator::valueOf(AlertMetric::from($metric), $stats))->toBe($expected);
    }
});

it('alerts on a worker that is gone (less than)', function (): void {
    opsRule(['name' => 'No workers', 'metric' => 'workers_active', 'operator' => '<', 'threshold' => 1, 'severity' => 'critical']);
    opsSnapshot(['recorded_at' => now()->subMinutes(2), 'workers_active' => 0]);
    opsSnapshot(['workers_active' => 0]);

    expect(opsEvaluate()['opened'])->toBe(1);
    expect(DB::table('observability_alert_incidents')->value('component'))->toBe('background_workers');
});

it('ignores disabled and deleted rules', function (): void {
    opsRule(['enabled' => false]);
    opsRule(['deleted_at' => now()]);
    opsTrafficWindow(errors: 500);

    expect(opsEvaluate())->toMatchArray(['evaluated' => 0, 'opened' => 0]);
});

it('computes a tenant scoped rule from the endpoint samples of that tenant only', function (): void {
    $tenant = (string) Str::uuid();
    $other = (string) Str::uuid();
    opsRule(['tenant_id' => $tenant, 'metric' => 'http_error_rate', 'threshold' => 20, 'window_minutes' => 30]);

    foreach (range(1, 6) as $i) {
        obsEndpointSample(['tenant_id' => $tenant, 'status_code' => $i <= 3 ? 500 : 200]);
        obsEndpointSample(['tenant_id' => $other, 'status_code' => 200]);
    }

    expect(opsEvaluate()['opened'])->toBe(1);
    $incident = DB::table('observability_alert_incidents')->first();
    expect($incident->tenant_id)->toBe($tenant)->and((float) $incident->observed_value)->toBe(50.0);
});

it('does not evaluate a tenant rule against another tenant', function (): void {
    $other = (string) Str::uuid();
    opsRule(['tenant_id' => (string) Str::uuid(), 'metric' => 'http_error_rate', 'threshold' => 1]);
    obsEndpointSample(['tenant_id' => $other, 'status_code' => 500]);

    expect(opsEvaluate())->toMatchArray(['opened' => 0, 'skipped' => 1]);
});

it('notifies by e-mail, Slack and webhook when an incident opens and when it resolves', function (): void {
    Mail::fake();
    Http::fake(['*' => Http::response('ok', 200)]);
    $rule = opsRule([
        'threshold' => 5,
        'channels' => json_encode([
            ['type' => 'email', 'target' => 'oncall@example.com'],
            ['type' => 'slack', 'target' => 'https://hooks.slack.com/services/T0/B0/X'],
            ['type' => 'webhook', 'target' => 'https://hooks.example.com/alerts'],
        ]),
    ]);
    opsTrafficWindow(errors: 100);

    opsEvaluate();

    Http::assertSent(fn ($request): bool => $request->url() === 'https://hooks.slack.com/services/T0/B0/X' && str_contains((string) $request['text'], 'ALERT OPENED'));
    Http::assertSent(fn ($request): bool => $request->url() === 'https://hooks.example.com/alerts' && $request['event'] === 'opened' && $request['severity'] === 'critical');
    expect(DB::table('observability_alert_incidents')->value('last_notified_at'))->not->toBeNull();

    DB::table('observability_alert_rules')->where('id', $rule)->update(['window_minutes' => 1]);
    opsSnapshot(['recorded_at' => now()->subSeconds(20), 'requests_total' => 2000, 'errors_total' => 100]);
    opsSnapshot(['recorded_at' => now()->addSecond(), 'requests_total' => 3000, 'errors_total' => 100]);
    $this->travel(2)->seconds();

    opsEvaluate();

    Http::assertSent(fn ($request): bool => $request->url() === 'https://hooks.example.com/alerts' && $request['event'] === 'resolved');
});

it('never posts to an unsafe webhook that slipped into the database', function (): void {
    Http::fake();
    opsRule(['threshold' => 5, 'channels' => json_encode([['type' => 'webhook', 'target' => 'https://127.0.0.1/hook']])]);
    opsTrafficWindow(errors: 100);

    opsEvaluate();

    Http::assertNothingSent();
});

it('survives a failing channel and still opens the incident', function (): void {
    Http::fake(['*' => Http::response('nope', 500)]);
    opsRule(['threshold' => 5, 'channels' => json_encode([['type' => 'webhook', 'target' => 'https://hooks.example.com/alerts'], ['type' => 'email', 'target' => 'broken']])]);
    opsTrafficWindow(errors: 100);

    expect(opsEvaluate()['opened'])->toBe(1);
});

it('keeps quiet inside the cooldown of a rule that flaps but still records the incident', function (): void {
    Http::fake(['*' => Http::response('ok', 200)]);
    opsRule(['threshold' => 5, 'cooldown_minutes' => 60, 'last_triggered_at' => now()->subMinutes(5), 'channels' => json_encode([['type' => 'webhook', 'target' => 'https://hooks.example.com/alerts']])]);
    opsTrafficWindow(errors: 100);

    opsEvaluate();

    expect(DB::table('observability_alert_incidents')->count())->toBe(1);
    Http::assertNothingSent();
});

it('records snapshots from the live registry with the cumulative counters', function (): void {
    $registry = app(MetricsRegistry::class);
    $registry->increment(MetricCatalog::HTTP_REQUESTS, ['method' => 'GET', 'route' => '/api/v1/invoices', 'status' => '200'], 8);
    $registry->increment(MetricCatalog::HTTP_REQUESTS, ['method' => 'GET', 'route' => '/api/v1/invoices', 'status' => '500'], 2);
    $registry->increment(MetricCatalog::HTTP_REQUESTS, ['method' => 'POST', 'route' => '/api/v1/auth/login', 'status' => '500'], 1);
    $registry->observe(MetricCatalog::HTTP_DURATION, 0.05, ['method' => 'GET', 'route' => '/api/v1/invoices', 'status_class' => '2xx']);
    $registry->increment(MetricCatalog::QUEUE_JOBS, ['queue' => 'default', 'job' => 'J', 'status' => 'processed'], 3);
    $registry->increment(MetricCatalog::QUEUE_JOBS, ['queue' => 'default', 'job' => 'J', 'status' => 'failed'], 1);
    $registry->increment(MetricCatalog::CACHE_OPERATIONS, ['result' => 'hit'], 9);
    $registry->increment(MetricCatalog::CACHE_OPERATIONS, ['result' => 'miss'], 1);

    $row = app(MetricSnapshotRecorder::class)->record();

    expect($row['requests_total'])->toBe(11)
        ->and($row['errors_total'])->toBe(3)
        ->and($row['auth_requests_total'])->toBe(1)
        ->and($row['auth_errors_total'])->toBe(1)
        ->and($row['duration_count'])->toBe(1)
        ->and($row['jobs_total'])->toBe(4)
        ->and($row['jobs_failed_total'])->toBe(1)
        ->and($row['cache_hits_total'])->toBe(9)
        ->and($row['cache_misses_total'])->toBe(1)
        ->and($row['db_healthy'])->toBeTrue()
        ->and(DB::table('observability_metric_snapshots')->count())->toBe(1);
});

it('runs the whole cycle from the scheduler command', function (): void {
    opsRule(['threshold' => 5]);
    opsTrafficWindow(errors: 100);

    $this->artisan('observability:evaluate-alerts', ['--no-snapshot' => true])->assertSuccessful();

    expect(DB::table('observability_alert_incidents')->count())->toBe(1)
        ->and(DB::table('observability_status_daily')->count())->toBeGreaterThan(0);

    $this->artisan('observability:evaluate-alerts')->assertSuccessful();

    expect(DB::table('observability_metric_snapshots')->count())->toBe(3);
});

it('keeps the snapshots and probes long enough for the 30 day SLO window when pruning', function (): void {
    opsSnapshot(['recorded_at' => now()->subDays(20)]);
    opsSnapshot(['recorded_at' => now()->subDays(40)]);

    $this->artisan('observability:prune', ['--days' => 7])->assertSuccessful();

    expect(DB::table('observability_metric_snapshots')->count())->toBe(1);
});
