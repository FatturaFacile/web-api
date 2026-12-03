<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\Concerns\ValidatesDrivers;

/**
 * Creates (name, optional copy_from) or updates (name, revenue mix, drivers, month range overrides) a scenario.
 */
final class SaveScenarioRequest extends FormRequest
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
        $creating = $this->isMethod('POST');

        return [
            'name' => [$creating ? 'required' : 'sometimes', 'string', 'max:160'],
            'copy_from' => ['nullable', 'uuid'],
            'revenue_mix' => ['sometimes', 'array', 'max:20'],
            'revenue_mix.*.category' => ['required', 'string', 'max:120'],
            'revenue_mix.*.share_pct' => ['required', 'numeric', 'min:0', 'max:100'],
            'revenue_mix.*.volume_growth_delta_pct' => ['nullable', 'numeric', 'min:-50', 'max:50'],
            'revenue_mix.*.price_index_delta_pct' => ['nullable', 'numeric', 'min:-30', 'max:30'],
            'drivers' => ['sometimes', 'array'],
            'drivers.*' => ['numeric'],
            'overrides' => ['sometimes', 'array', 'max:400'],
            'overrides.*.driver_key' => ['required', 'string', 'max:60'],
            'overrides.*.value' => ['required', 'numeric'],
            'overrides.*.month_from' => ['nullable', 'integer', 'min:1', 'max:60'],
            'overrides.*.month_to' => ['nullable', 'integer', 'min:1', 'max:60'],
        ];
    }
}
