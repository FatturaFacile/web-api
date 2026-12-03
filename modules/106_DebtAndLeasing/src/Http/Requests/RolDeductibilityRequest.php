<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Art. 96 TUIR simulation inputs: the ROL of each fiscal year and the carry-forwards.
 */
final class RolDeductibilityRequest extends FormRequest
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
            'years' => ['required', 'array', 'min:1', 'max:15'],
            'years.*.fiscal_year' => ['required', 'integer', 'min:2000', 'max:2200', 'distinct'],
            'years.*.rol' => ['required', 'numeric', 'min:-999999999999', 'max:999999999999'],
            'years.*.interest_income' => ['nullable', 'numeric', 'min:0', 'max:999999999999'],
            'years.*.interest_expense' => ['nullable', 'numeric', 'min:0', 'max:999999999999'],
            'opening_excess_interest' => ['nullable', 'numeric', 'min:0', 'max:999999999999'],
            'opening_surplus' => ['nullable', 'array'],
            'opening_surplus.*.fiscal_year' => ['required_with:opening_surplus', 'integer', 'min:2000', 'max:2200'],
            'opening_surplus.*.amount' => ['required_with:opening_surplus', 'numeric', 'min:0', 'max:999999999999'],
        ];
    }
}
