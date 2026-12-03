<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class SimulateArt165Request extends FormRequest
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
            'year' => ['required', 'integer', 'between:2024,2100'],
            'gross_income_chf' => ['required', 'numeric', 'min:0', 'decimal:0,2'],
            'social_contributions_chf' => ['required', 'numeric', 'min:0', 'decimal:0,2'],
            'swiss_tax_paid_chf' => ['required', 'numeric', 'min:0', 'decimal:0,2'],
            'exchange_rate' => ['required', 'numeric', 'gt:0', 'decimal:0,6'],
            'other_income_eur' => ['sometimes', 'nullable', 'numeric', 'min:0', 'decimal:0,2'],
        ];
    }

    public function amount(string $key, int $places = 2): string
    {
        return number_format((float) ($this->validated($key) ?? 0), $places, '.', '');
    }
}
