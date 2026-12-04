<?php

declare(strict_types=1);

namespace Modules\Observability\Logging;

use App\Services\Tenancy\TenantContext;
use Illuminate\Routing\Route;
use Illuminate\Support\Facades\Auth;
use Modules\Observability\Correlation\CorrelationContext;
use Modules\Observability\Privacy\PiiScrubber;
use Modules\Observability\Tracing\Tracer;
use Monolog\LogRecord;
use Monolog\Processor\ProcessorInterface;
use Throwable;

/**
 * Adds trace_id, span_id and tenant_id to every log record and passes message, context and extra through the PII scrubber.
 */
final class ObservabilityLogProcessor implements ProcessorInterface
{
    public function __construct(private readonly bool $flattenObjects = false) {}

    public function __invoke(LogRecord $record): LogRecord
    {
        $scrubber = app(PiiScrubber::class);
        $extra = $record->extra;

        try {
            $context = app(Tracer::class)->currentContext();

            if ($context !== null) {
                $extra['trace_id'] = $context->traceId;
                $extra['span_id'] = $context->spanId;
            }

            $tenantId = app(TenantContext::class)->getTenantId();

            if ($tenantId !== null) {
                $extra['tenant_id'] = $tenantId;
            }
        } catch (Throwable) {
            // Logging during a boot failure: the correlation ids are simply missing.
        }

        $extra['service'] = (string) config('observability.service.name', 'fatturafacile-api');

        try {
            $correlationId = app(CorrelationContext::class)->current();

            if ($correlationId !== null) {
                $extra['correlation_id'] = $correlationId;
            }

            $userId = Auth::id();

            if ($userId !== null) {
                $extra['user_id'] = (string) $userId;
            }

            $route = request()->route();

            if ($route instanceof Route) {
                $extra['route'] = '/'.ltrim($route->uri(), '/');
            }

            if (defined('LARAVEL_START')) {
                $extra['duration_ms'] = round((microtime(true) - (float) constant('LARAVEL_START')) * 1000, 1);
            }

            $extra['memory_mb'] = round(memory_get_usage(true) / 1_048_576, 1);
        } catch (Throwable) {
            // best effort enrichment
        }

        return $record->with(
            message: $scrubber->scrubString($record->message),
            context: $scrubber->scrubArray($record->context, $this->flattenObjects),
            extra: $scrubber->scrubArray($extra, $this->flattenObjects),
        );
    }
}
