<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Replaces the capex and depreciation plan.
 */
final class ReplaceCapexRequest extends FormRequest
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
            'items' => ['present', 'array', 'max:200'],
            'items.*.category' => ['required', 'string', 'max:120'],
            'items.*.amount' => ['required', 'numeric', 'min:0', 'max:1000000000'],
            'items.*.month' => ['required', 'integer', 'min:1', 'max:60'],
            'items.*.useful_life_months' => ['required', 'integer', 'min:1', 'max:600'],
            'items.*.depreciation_start_month' => ['nullable', 'integer', 'min:1', 'max:60'],
        ];
    }
}
