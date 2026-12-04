<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Availability target, latency target and its compliance target of one component, over a rolling window.
 */
final class UpdateSloObjectiveRequest extends FormRequest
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
            'availability_target' => ['required', 'numeric', 'min:50', 'max:100'],
            'latency_target_ms' => ['required', 'integer', 'min:1', 'max:600000'],
            'latency_compliance_target' => ['required', 'numeric', 'min:50', 'max:100'],
            'window_days' => ['required', 'integer', 'min:1', 'max:90'],
        ];
    }
}
