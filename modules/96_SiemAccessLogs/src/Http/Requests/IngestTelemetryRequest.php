<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;

/**
 * Single or batch error spans of a client or a service (OpenTelemetry compatible).
 */
final class IngestTelemetryRequest extends FormRequest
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
            'errors' => ['required', 'array', 'min:1', 'max:100'],
            'errors.*.trace_id' => ['nullable', 'string', 'size:32'],
            'errors.*.span_id' => ['nullable', 'string', 'size:16'],
            'errors.*.service_component' => ['required', Rule::enum(ServiceComponent::class)],
            'errors.*.severity' => ['nullable', Rule::enum(ErrorSeverity::class)],
            'errors.*.exception_class' => ['nullable', 'string', 'max:255'],
            'errors.*.message' => ['required', 'string', 'max:4000'],
            'errors.*.stack_trace' => ['nullable', 'string', 'max:40000'],
            'errors.*.request_route' => ['nullable', 'string', 'max:255'],
            'errors.*.http_status_code' => ['nullable', 'integer', 'between:100,599'],
            'errors.*.context' => ['nullable', 'array'],
            'errors.*.occurred_at' => ['nullable', 'date'],
        ];
    }
}
