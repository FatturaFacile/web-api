<?php

declare(strict_types=1);

use Modules\Observability\Alerting\WebhookTargetGuard;
use Modules\Observability\Domain\Enums\AlertMetric;
use Modules\Observability\Domain\Enums\StatusComponent;
use Modules\Observability\Snapshots\HistogramQuantile;
use Modules\Observability\Snapshots\WindowStats;

it('estimates quantiles of a cumulative histogram like Prometheus does', function (): void {
    // 100 observations: 50 <= 0.1 s, 90 <= 0.5 s, all <= 1 s.
    $buckets = ['0.1' => 50, '0.5' => 90, '1' => 100, '5' => 100];

    expect(HistogramQuantile::estimate($buckets, 100, 0.5))->toBe(0.1)
        ->and(HistogramQuantile::estimate($buckets, 100, 0.95))->toBe(0.5 + (1 - 0.5) * ((95 - 90) / 10))
        ->and(HistogramQuantile::estimate($buckets, 100, 0.0))->toBe(0.0);
});

it('has no quantile for an empty histogram and caps at the last bound for slower observations', function (): void {
    expect(HistogramQuantile::estimate([], 0, 0.95))->toBeNull()
        ->and(HistogramQuantile::estimate(['0.1' => 0, '1' => 0], 0, 0.95))->toBeNull()
        ->and(HistogramQuantile::estimate(['0.1' => 1, '1' => 2], 10, 0.99))->toBe(1.0);
});

it('computes the share of observations within a latency target', function (): void {
    $buckets = ['0.1' => 50, '0.5' => 90, '1' => 100];

    expect(HistogramQuantile::shareAtOrBelow($buckets, 100, 0.5))->toBe(0.9)
        ->and(HistogramQuantile::shareAtOrBelow($buckets, 100, 0.3))->toBe(0.9)
        ->and(HistogramQuantile::shareAtOrBelow($buckets, 100, 10.0))->toBe(1.0)
        ->and(HistogramQuantile::shareAtOrBelow([], 0, 0.5))->toBeNull();
});

it('accepts public HTTPS webhook targets only', function (): void {
    foreach (['https://hooks.slack.com/services/T0/B0/X', 'https://outlook.office.com/webhook/abc', 'https://8.8.8.8/hook'] as $url) {
        expect(WebhookTargetGuard::isAllowed($url))->toBeTrue($url);
    }

    foreach (['http://hooks.example.com', 'ftp://hooks.example.com', 'https://localhost', 'https://app.localhost/x', 'https://127.0.0.1', 'https://[::1]/x', 'https://192.168.1.10/x', 'https://172.16.0.1/x',
        'https://169.254.169.254/x', 'https://intranet/x', 'https://svc.internal/x', 'https://printer.local/x', 'https://u:p@hooks.example.com', 'not a url', ''] as $url) {
        expect(WebhookTargetGuard::isAllowed($url))->toBeFalse($url);
    }
});

it('derives the figures of a window', function (): void {
    $stats = new WindowStats(true, requests: 200, errors: 10, jobs: 50, jobsFailed: 5, connectors: ['sdi' => 'outage', 'vies' => 'degraded', 'ecb' => 'outage'], windowSeconds: 100);

    expect($stats->errorRatePercent())->toBe(5.0)
        ->and($stats->queueFailureRatePercent())->toBe(10.0)
        ->and($stats->requestsPerSecond())->toBe(2.0)
        ->and($stats->connectorsDown())->toBe(2)
        ->and($stats->toArray())->toHaveKeys(['p95_ms', 'error_rate_percent', 'queue_depth', 'workers_active', 'connectors_down'])
        ->and(WindowStats::empty()->hasData)->toBeFalse()
        ->and(WindowStats::empty()->errorRatePercent())->toBe(0.0);
});

it('maps every metric to a status page component and limits tenant scopes to the HTTP metrics', function (): void {
    foreach (AlertMetric::cases() as $metric) {
        expect($metric->defaultComponent())->toBeInstanceOf(StatusComponent::class);
    }

    expect(AlertMetric::ConnectorsDown->defaultComponent())->toBe(StatusComponent::ElectronicInvoicing)
        ->and(AlertMetric::QueueDepth->defaultComponent())->toBe(StatusComponent::BackgroundWorkers)
        ->and(AlertMetric::DbConnectionSaturation->defaultComponent())->toBe(StatusComponent::Database)
        ->and(AlertMetric::HttpP95Ms->isTenantScopable())->toBeTrue()
        ->and(AlertMetric::QueueDepth->isTenantScopable())->toBeFalse()
        ->and(AlertMetric::values())->toContain('http_error_rate', 'health_check_failures');
});
