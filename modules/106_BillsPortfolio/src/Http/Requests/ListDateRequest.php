<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * Bank credit confirmation or maturity settlement of a list: the date and, for the settlement, the effects chosen (all that fall due when missing).
 */
final class ListDateRequest extends FormRequest
{
    use PortfolioRules;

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
            'credited_at' => ['nullable', 'date_format:Y-m-d'],
            'settled_at' => ['nullable', 'date_format:Y-m-d'],
            'effect_ids' => ['nullable', 'array', 'max:500'],
            'effect_ids.*' => ['uuid', 'distinct', $this->inTenant('portfolio_effects')],
        ];
    }
}
