<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SiemAccessLogs\Models\SystemTechnicalErrorLog;

/**
 * @mixin SystemTechnicalErrorLog
 */
final class TechnicalErrorResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'trace_id' => $this->trace_id,
            'span_id' => $this->span_id,
            'service_component' => $this->service_component->value,
            'severity' => $this->severity->value,
            'exception_class' => $this->exception_class,
            'message' => $this->message,
            'stack_trace_sanitized' => $this->stack_trace_sanitized,
            'request_route' => $this->request_route,
            'http_status_code' => $this->http_status_code,
            'context_sanitized' => $this->context_sanitized ?? [],
            'occurred_at' => $this->occurred_at->clone()->utc()->toIso8601String(),
        ];
    }
}
