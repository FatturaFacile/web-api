<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;

/**
 * Settle the cost of a completed production order (or preview the settlement).
 */
final class SettleProductionOrderRequest extends FormRequest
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
            'valuation_method' => ['nullable', Rule::enum(CostValuationMethod::class)],
            'posting_date' => ['nullable', 'date'],
        ];
    }
}
