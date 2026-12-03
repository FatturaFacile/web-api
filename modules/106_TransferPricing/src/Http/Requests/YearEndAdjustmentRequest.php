<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;

/**
 * Year-end transfer pricing adjustment of an agreement: preview of the adjustment to the median and generation of the run.
 */
final class YearEndAdjustmentRequest extends FormRequest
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
            'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'indicator' => ['nullable', Rule::enum(ProfitLevelIndicator::class)],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
