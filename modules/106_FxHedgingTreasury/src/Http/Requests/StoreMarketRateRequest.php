<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Store or override an FX spot / forward point.
 */
final class StoreMarketRateRequest extends FormRequest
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
            'rate_date' => ['required', 'date'],
            'base_currency' => ['required', 'string', 'size:3', 'alpha'],
            'quote_currency' => ['required', 'string', 'size:3', 'alpha', 'different:base_currency'],
            'rate' => ['required', 'numeric', 'gt:0'],
            'tenor_days' => ['nullable', 'integer', 'min:0', 'max:3650'],
            'swap_points' => ['nullable', 'numeric'],
        ];
    }
}
