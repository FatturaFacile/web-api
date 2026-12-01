<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;

/**
 * A version of a tariff (valid from / to) of a company.
 */
final class SaveTariffRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        if (is_string($this->input('tariff_code'))) {
            $this->merge(['tariff_code' => strtoupper(trim($this->input('tariff_code')))]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'scheme' => ['required', Rule::enum(TariffScheme::class)],
            'tariff_code' => ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/'],
            'material' => ['nullable', Rule::enum(PackagingMaterial::class)],
            'basis' => ['required', Rule::enum(TariffBasis::class)],
            'rate_per_ton' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'rate_per_kg' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'rate_per_unit' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'currency' => ['required', 'string', Rule::in(['EUR', 'CHF'])],
            'valid_from' => ['required', 'date'],
            'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'],
            'custom_label' => ['nullable', 'string', 'max:200'],
        ];
    }
}
