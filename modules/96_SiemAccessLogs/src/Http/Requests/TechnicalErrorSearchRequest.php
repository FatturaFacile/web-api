<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;

/**
 * Filters of the technical error log and of its trends.
 */
final class TechnicalErrorSearchRequest extends FormRequest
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
            'trace_id' => ['nullable', 'string', 'regex:/^[0-9a-fA-F]{32}$/'],
            'service_component' => ['nullable', Rule::enum(ServiceComponent::class)],
            'severity' => ['nullable', Rule::enum(ErrorSeverity::class)],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'bucket' => ['nullable', Rule::in(['hour', 'day'])],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
