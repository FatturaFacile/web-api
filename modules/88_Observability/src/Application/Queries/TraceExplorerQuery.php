<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Queries;

use Illuminate\Support\Carbon;

/**
 * Filters of the trace and log explorer: any combination of correlation id, trace id, tenant, status class and time frame.
 */
final readonly class TraceExplorerQuery
{
    public function __construct(
        public ?string $correlationId = null,
        public ?string $traceId = null,
        public ?string $tenantId = null,
        public ?string $status = null,
        public ?Carbon $from = null,
        public ?Carbon $to = null,
        public ?string $route = null,
        public int $limit = 50,
    ) {}
}
