<?php

declare(strict_types=1);

namespace Modules\Observability\Snapshots;

/**
 * The RED / USE figures of one time window, derived from two metric snapshots (or from the endpoint samples of one tenant).
 */
final readonly class WindowStats
{
    /**
     * @param  array<string, string>  $connectors  connector key => status
     */
    public function __construct(
        public bool $hasData,
        public int $requests = 0,
        public int $errors = 0,
        public ?float $p50Ms = null,
        public ?float $p95Ms = null,
        public ?float $p99Ms = null,
        public int $jobs = 0,
        public int $jobsFailed = 0,
        public int $slowQueries = 0,
        public ?float $cacheHitRatio = null,
        public int $queueDepth = 0,
        public int $workersActive = 0,
        public ?float $dbSaturationPercent = null,
        public int $healthFailures = 0,
        public array $connectors = [],
        public int $memoryMb = 0,
        public int $windowSeconds = 0,
    ) {}

    public static function empty(): self
    {
        return new self(false);
    }

    public function errorRatePercent(): float
    {
        return $this->requests > 0 ? round($this->errors / $this->requests * 100, 4) : 0.0;
    }

    public function queueFailureRatePercent(): float
    {
        return $this->jobs > 0 ? round($this->jobsFailed / $this->jobs * 100, 4) : 0.0;
    }

    public function requestsPerSecond(): float
    {
        return $this->windowSeconds > 0 ? round($this->requests / $this->windowSeconds, 4) : 0.0;
    }

    public function connectorsDown(): int
    {
        return count(array_filter($this->connectors, static fn (string $status): bool => $status === 'outage'));
    }

    /**
     * @return array<string, float|int|null>
     */
    public function toArray(): array
    {
        return [
            'requests' => $this->requests,
            'requests_per_second' => $this->requestsPerSecond(),
            'errors' => $this->errors,
            'error_rate_percent' => $this->errorRatePercent(),
            'p50_ms' => $this->p50Ms,
            'p95_ms' => $this->p95Ms,
            'p99_ms' => $this->p99Ms,
            'jobs' => $this->jobs,
            'jobs_failed' => $this->jobsFailed,
            'queue_failure_rate_percent' => $this->queueFailureRatePercent(),
            'slow_queries' => $this->slowQueries,
            'cache_hit_ratio' => $this->cacheHitRatio,
            'queue_depth' => $this->queueDepth,
            'workers_active' => $this->workersActive,
            'db_saturation_percent' => $this->dbSaturationPercent,
            'health_failures' => $this->healthFailures,
            'connectors_down' => $this->connectorsDown(),
            'memory_mb' => $this->memoryMb,
            'window_seconds' => $this->windowSeconds,
        ];
    }
}
