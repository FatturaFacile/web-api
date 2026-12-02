<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\Concerns\ValidatesDrivers;

/**
 * Instant recalculation of a scenario: ad hoc driver changes of the workbench, whether to save them with the results and whether to
 * include the tornado analysis.
 */
final class SimulateRequest extends FormRequest
{
    use ValidatesDrivers;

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
            'drivers' => ['sometimes', 'array'],
            'drivers.*' => ['numeric'],
            'overrides' => ['sometimes', 'array', 'max:400'],
            'overrides.*.driver_key' => ['required', 'string', 'max:60'],
            'overrides.*.value' => ['required', 'numeric'],
            'overrides.*.month_from' => ['nullable', 'integer', 'min:1', 'max:60'],
            'overrides.*.month_to' => ['nullable', 'integer', 'min:1', 'max:60'],
            'persist' => ['sometimes', 'boolean'],
            'with_sensitivity' => ['sometimes', 'boolean'],
        ];
    }
}
