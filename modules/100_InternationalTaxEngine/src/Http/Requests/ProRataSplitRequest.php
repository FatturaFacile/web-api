<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;

/**
 * Preview of the pro rata temporis split of an amount across the rate changes of a VAT code.
 */
final class ProRataSplitRequest extends FormRequest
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
            'vat_code' => ['required', 'string', 'max:40'],
            'service_period_start_date' => ['required', 'date_format:Y-m-d'],
            'service_period_end_date' => ['required', 'date_format:Y-m-d', 'after_or_equal:service_period_start_date'],
            'net_amount' => ['required', 'numeric', 'min:0', 'max:999999999999'],
            'currency' => ['required', 'string', 'size:3', 'alpha'],
            'allocation_method' => ['nullable', Rule::enum(AllocationMethod::class)],
        ];
    }
}
