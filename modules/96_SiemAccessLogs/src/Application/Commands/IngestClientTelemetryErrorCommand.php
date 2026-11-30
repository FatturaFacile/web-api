<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;

/**
 * A single error or a batch of error spans reported by a client or a service (OpenTelemetry compatible: W3C trace and span ids, component, severity).
 * `allowedComponents` limits who an anonymous reporter may claim to be (an unauthenticated client cannot pose as the Laravel API or a worker).
 */
final readonly class IngestClientTelemetryErrorCommand
{
    /**
     * @param  list<array<string, mixed>>  $entries  validated entries: trace_id, span_id, service_component, severity, exception_class, message,
     *                                               stack_trace, request_route, http_status_code, context, occurred_at
     * @param  list<ServiceComponent>|null  $allowedComponents  null = every component
     */
    public function __construct(
        public array $entries,
        public ?string $tenantId = null,
        public ?array $allowedComponents = null,
    ) {}
}
