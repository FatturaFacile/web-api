<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Queries;

use Carbon\CarbonInterface;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;

/**
 * The correlated error timeline of a W3C trace id (when given), the list of errors matching the filters and the time series of HTTP 4xx / 5xx errors,
 * slow database queries and failed (dead-letter) jobs.
 */
final readonly class GetTechnicalErrorTrendsByTraceIdQuery
{
    public function __construct(
        public string $tenantId,
        public ?string $traceId = null,
        public ?ServiceComponent $component = null,
        public ?ErrorSeverity $severity = null,
        public ?CarbonInterface $from = null,
        public ?CarbonInterface $to = null,
        public string $bucket = 'hour',
        public int $page = 1,
        public int $perPage = 25,
    ) {}
}
