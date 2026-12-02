<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Value a derivative at a date.
 */
final class ComputeMtmRequest extends FormRequest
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
            'valuation_date' => ['nullable', 'date'],
            'post_to_ledger' => ['nullable', 'boolean'],
        ];
    }
}
