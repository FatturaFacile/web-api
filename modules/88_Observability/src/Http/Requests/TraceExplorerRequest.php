<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Carbon;
use Modules\Observability\Application\Queries\TraceExplorerQuery;

/**
 * Filters of the trace and log explorer.
 */
final class TraceExplorerRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'correlation_id' => ['sometimes', 'nullable', 'string', 'max:64'],
            'trace_id' => ['sometimes', 'nullable', 'string', 'regex:/^[0-9a-f]{32}$/i'],
            'tenant_id' => ['sometimes', 'nullable', 'uuid'],
            'status' => ['sometimes', 'nullable', 'regex:/^([2-5]xx|[1-5][0-9]{2})$/'],
            'route' => ['sometimes', 'nullable', 'string', 'max:190'],
            'from' => ['sometimes', 'nullable', 'date'],
            'to' => ['sometimes', 'nullable', 'date', 'after_or_equal:from'],
            'limit' => ['sometimes', 'integer', 'min:1', 'max:200'],
        ];
    }

    public function toQuery(): TraceExplorerQuery
    {
        $value = fn (string $key): ?string => ($v = $this->validated($key)) === null || $v === '' ? null : (string) $v;

        return new TraceExplorerQuery(
            correlationId: $value('correlation_id'),
            traceId: ($trace = $value('trace_id')) === null ? null : strtolower($trace),
            tenantId: $value('tenant_id'),
            status: $value('status'),
            from: ($from = $value('from')) === null ? null : Carbon::parse($from),
            to: ($to = $value('to')) === null ? null : Carbon::parse($to),
            route: $value('route'),
            limit: (int) $this->validated('limit', 50),
        );
    }
}
