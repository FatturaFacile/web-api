<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Year, optional exchange rate and optional other Italian income of the Art. 165 statement and of the payslip breakdown.
 */
final class FrontierStatementRequest extends FormRequest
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
            'year' => ['sometimes', 'integer', 'between:2024,2100'],
            'exchange_rate' => ['sometimes', 'nullable', 'numeric', 'gt:0', 'decimal:0,6'],
            'other_income_eur' => ['sometimes', 'nullable', 'numeric', 'min:0', 'decimal:0,2'],
        ];
    }

    public function year(): int
    {
        return (int) ($this->validated('year') ?? now()->year);
    }

    public function exchangeRate(): ?string
    {
        $rate = $this->validated('exchange_rate');

        return $rate === null ? null : $this->plain($rate, 6);
    }

    public function otherIncome(): string
    {
        return $this->plain($this->validated('other_income_eur') ?? 0, 2);
    }

    private function plain(float|int|string $value, int $places): string
    {
        return number_format((float) $value, $places, '.', '');
    }
}
