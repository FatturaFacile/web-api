<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\FinancingCategory;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;

/**
 * Store the ESTV / AFC safe harbour rate of a year, currency, direction and category.
 */
final class StoreSafeHarbourRateRequest extends FormRequest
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
            'currency' => ['required', 'string', 'size:3', 'alpha'],
            'direction' => ['required', Rule::enum(SafeHarbourDirection::class)],
            'category' => ['nullable', Rule::enum(FinancingCategory::class)],
            'min_lending_rate' => ['nullable', 'numeric', 'min:0', 'max:100', 'required_if:direction,advance_to_related'],
            'max_borrowing_rate' => ['nullable', 'numeric', 'min:0', 'max:100', 'required_if:direction,loan_from_related'],
            'circular_reference' => ['nullable', 'string', 'max:160'],
            'notes' => ['nullable', 'string', 'max:255'],
        ];
    }
}
