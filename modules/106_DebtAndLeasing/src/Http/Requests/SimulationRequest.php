<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Early settlement / rate shift / renegotiation what-if (also the body of its confirmation).
 */
final class SimulationRequest extends FormRequest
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
            'target_date' => ['required', 'date_format:Y-m-d'],
            'penalty_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'new_rate_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'rate_shift_bps' => ['nullable', 'numeric', 'min:-2000', 'max:2000'],
            'new_remaining_installments' => ['nullable', 'integer', 'min:1', 'max:600'],
            'renegotiation_cost' => ['nullable', 'numeric', 'min:0', 'max:999999999'],
        ];
    }
}
