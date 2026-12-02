<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\RateSource;

/**
 * Import the daily fixing of the ECB (foreign currencies per EUR) or of the SNB (CHF per foreign currency).
 */
final class ImportMarketRatesRequest extends FormRequest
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
            'source' => ['required', Rule::in([RateSource::Ecb->value, RateSource::Snb->value])],
            'rate_date' => ['required', 'date'],
            'quotes' => ['required', 'array', 'min:1', 'max:60'],
            'quotes.*' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
