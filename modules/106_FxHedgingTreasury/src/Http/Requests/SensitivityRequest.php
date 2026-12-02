<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Margin sensitivity simulation: shocks in percent per currency against the reporting currency.
 */
final class SensitivityRequest extends FormRequest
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
            'as_of' => ['nullable', 'date'],
            'horizon_months' => ['nullable', 'integer', 'min:1', 'max:36'],
            'shocks' => ['required', 'array', 'min:1', 'max:12'],
            'shocks.*' => ['required', 'numeric', 'min:-90', 'max:300'],
        ];
    }
}
