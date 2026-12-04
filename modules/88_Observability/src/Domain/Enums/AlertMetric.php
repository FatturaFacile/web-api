<?php

declare(strict_types=1);

namespace Modules\Observability\Domain\Enums;

/**
 * What an alert rule watches. The value is computed over the evaluation window of the rule (see WindowStats).
 */
enum AlertMetric: string
{
    case HttpP95Ms = 'http_p95_ms';
    case HttpP99Ms = 'http_p99_ms';
    case HttpErrorRate = 'http_error_rate';
    case QueueDepth = 'queue_depth';
    case QueueFailureRate = 'queue_failure_rate';
    case WorkersActive = 'workers_active';
    case DbSlowQueries = 'db_slow_queries';
    case DbConnectionSaturation = 'db_connection_saturation';
    case ConnectorsDown = 'connectors_down';
    case HealthCheckFailures = 'health_check_failures';

    /**
     * The status-page component an incident of this metric degrades unless the rule names another one.
     */
    public function defaultComponent(): StatusComponent
    {
        return match ($this) {
            self::HttpP95Ms, self::HttpP99Ms, self::HttpErrorRate, self::HealthCheckFailures => StatusComponent::CoreApi,
            self::QueueDepth, self::QueueFailureRate, self::WorkersActive => StatusComponent::BackgroundWorkers,
            self::DbSlowQueries, self::DbConnectionSaturation => StatusComponent::Database,
            self::ConnectorsDown => StatusComponent::ElectronicInvoicing,
        };
    }

    /**
     * Metrics that can be computed for one tenant from its endpoint samples; the others are platform-wide only.
     */
    public function isTenantScopable(): bool
    {
        return in_array($this, [self::HttpP95Ms, self::HttpP99Ms, self::HttpErrorRate], true);
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
