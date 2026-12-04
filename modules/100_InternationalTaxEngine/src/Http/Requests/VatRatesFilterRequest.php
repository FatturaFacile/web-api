<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;

/**
 * Filters of the VAT rate list.
 */
final class VatRatesFilterRequest extends FormRequest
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
            'country' => ['nullable', 'string', 'max:5'],
            'category' => ['nullable', Rule::enum(TaxCategory::class)],
            'on_date' => ['nullable', 'date_format:Y-m-d'],
            'search' => ['nullable', 'string', 'max:80'],
        ];
    }
}
