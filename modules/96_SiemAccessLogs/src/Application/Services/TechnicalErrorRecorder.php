<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Http\Request;
use Illuminate\Queue\Events\JobFailed;
use Modules\Observability\Tracing\TraceContext;
use Modules\Observability\Tracing\Tracer;
use Modules\SiemAccessLogs\Application\Commands\IngestClientTelemetryErrorCommand;
use Modules\SiemAccessLogs\Application\Commands\IngestClientTelemetryErrorHandler;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;
use Symfony\Component\HttpKernel\Exception\HttpExceptionInterface;
use Throwable;

/**
 * Server side source of technical errors: the exception handler of the API and the failed jobs of the queue workers. It never throws: recording an
 * error must not hide the error.
 */
final class TechnicalErrorRecorder
{
    /** Exceptions that are the answer to a bad request, not a defect of the platform. */
    private const IGNORED_STATUS = [401, 403, 404, 405, 419, 422, 429];

    public function __construct(private readonly IngestClientTelemetryErrorHandler $ingest) {}

    public function recordThrowable(Throwable $e, ?Request $request): void
    {
        try {
            $status = $e instanceof HttpExceptionInterface ? $e->getStatusCode() : 500;

            if (in_array($status, self::IGNORED_STATUS, true) || ! (bool) config('siem.enabled', true)) {
                return;
            }

            $tenantId = app(TenantContext::class)->getTenantId();

            $this->ingest->handle(new IngestClientTelemetryErrorCommand([[
                'trace_id' => $this->traceId($request),
                'span_id' => $this->spanId($request),
                'service_component' => ServiceComponent::CoreApiLaravel->value,
                'severity' => $status >= 500 ? ErrorSeverity::Error->value : ErrorSeverity::Warning->value,
                'exception_class' => $e::class,
                'message' => $e->getMessage() !== '' ? $e->getMessage() : $e::class,
                'stack_trace' => $e->getFile().':'.$e->getLine()."\n".$e->getTraceAsString(),
                'request_route' => $request === null ? null : $request->method().' '.($request->route()?->uri() ?? $request->path()),
                'http_status_code' => $status,
                'context' => $request === null ? [] : ['user_id' => $request->user()?->getKey(), 'ip' => $request->ip()],
            ]], is_string($tenantId) && preg_match('/^[0-9a-f-]{36}$/i', $tenantId) === 1 ? $tenantId : null));
        } catch (Throwable) {
            // the recording of an error never raises another one
        }
    }

    public function recordFailedJob(JobFailed $event): void
    {
        try {
            if (! (bool) config('siem.enabled', true)) {
                return;
            }

            $payload = $event->job->payload();
            $tenantId = $payload['tenant_id'] ?? ($payload['data']['tenant_id'] ?? null);

            $this->ingest->handle(new IngestClientTelemetryErrorCommand([[
                'trace_id' => app(Tracer::class)->currentContext()?->traceId,
                'service_component' => ServiceComponent::QueueWorker->value,
                'severity' => ErrorSeverity::Critical->value,
                'exception_class' => $event->exception::class,
                'message' => $event->exception->getMessage() !== '' ? $event->exception->getMessage() : $event->exception::class,
                'stack_trace' => $event->exception->getFile().':'.$event->exception->getLine()."\n".$event->exception->getTraceAsString(),
                'request_route' => 'queue:'.$event->job->resolveName(),
                'context' => ['queue' => $event->job->getQueue(), 'connection' => $event->connectionName, 'attempts' => $event->job->attempts()],
            ]], is_string($tenantId) && preg_match('/^[0-9a-f-]{36}$/i', $tenantId) === 1 ? $tenantId : null));
        } catch (Throwable) {
            // see above
        }
    }

    private function traceId(?Request $request): ?string
    {
        return $this->context($request)?->traceId;
    }

    private function spanId(?Request $request): ?string
    {
        return $this->context($request)?->spanId;
    }

    private function context(?Request $request): ?TraceContext
    {
        $header = $request?->header('traceparent');

        return TraceContext::fromHeaders(is_string($header) ? $header : null) ?? app(Tracer::class)->currentContext();
    }
}
