<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A manager's decision on a blocked margin alert: the reason is mandatory.
 */
final class MarginOverrideReasonRequest extends FormRequest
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
            'override_reason' => ['required', 'string', 'min:'.(int) config('fx_pricing.override_reason_min_length', 10), 'max:1000'],
        ];
    }
}
