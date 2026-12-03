<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * ECB euro reference rates to store.
 */
final class ImportExchangeRatesRequest extends FormRequest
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
            'rates' => ['required', 'array', 'min:1', 'max:1000'],
            'rates.*.rate_date' => ['required', 'date_format:Y-m-d'],
            'rates.*.currency' => ['required', 'string', 'size:3', 'alpha'],
            'rates.*.rate_per_eur' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
