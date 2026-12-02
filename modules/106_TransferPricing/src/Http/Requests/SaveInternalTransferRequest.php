<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Domain\Enums\InternalPricingRule;

/**
 * Record an internal transfer between two responsibility centers.
 */
final class SaveInternalTransferRequest extends FormRequest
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
            'from_center_id' => ['required', 'uuid'],
            'to_center_id' => ['required', 'uuid', 'different:from_center_id'],
            'transfer_date' => ['required', 'date'],
            'description' => ['required', 'string', 'max:255'],
            'quantity' => ['nullable', 'numeric', 'gt:0', 'max:999999999'],
            'unit_cost' => ['required', 'numeric', 'min:0', 'max:999999999'],
            'pricing_rule' => ['nullable', Rule::enum(InternalPricingRule::class)],
            'markup_pct' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'transfer_price' => ['nullable', 'numeric', 'min:0', 'max:999999999'],
            'reference' => ['nullable', 'string', 'max:120'],
        ];
    }
}
