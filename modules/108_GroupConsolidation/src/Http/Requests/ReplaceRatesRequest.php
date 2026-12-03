<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GroupConsolidation\Domain\Enums\RateType;

/**
 * Replaces the exchange rates of a perimeter.
 */
final class ReplaceRatesRequest extends FormRequest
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
            'rates' => ['present', 'array', 'max:500'],
            'rates.*.node_id' => ['nullable', 'uuid'],
            'rates.*.currency' => ['required', Rule::in(['CHF', 'EUR', 'USD', 'GBP'])],
            'rates.*.rate_type' => ['required', Rule::in(RateType::values())],
            'rates.*.rate' => ['required', 'numeric', 'gt:0', 'lt:1000000'],
            'rates.*.rate_date' => ['nullable', 'date_format:Y-m-d'],
        ];
    }
}
