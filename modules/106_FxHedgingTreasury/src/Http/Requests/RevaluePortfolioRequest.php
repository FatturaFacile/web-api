<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Batch revaluation of the securities portfolio.
 */
final class RevaluePortfolioRequest extends FormRequest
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
            'as_of' => ['nullable', 'date'],
            'record_year_end' => ['nullable', 'boolean'],
            'prices' => ['nullable', 'array', 'max:500'],
            'prices.*' => ['numeric', 'min:0'],
        ];
    }
}
