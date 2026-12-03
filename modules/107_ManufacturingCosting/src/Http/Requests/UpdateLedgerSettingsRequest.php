<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;

/**
 * Valuation method of the finished goods of an order and whether its WIP postings reach the General Ledger.
 */
final class UpdateLedgerSettingsRequest extends FormRequest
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
            'valuation_method' => ['required', Rule::enum(CostValuationMethod::class)],
            'post_to_gl' => ['sometimes', 'boolean'],
        ];
    }
}
