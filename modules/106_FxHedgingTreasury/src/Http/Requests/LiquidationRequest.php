<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Liquidate (or simulate) the interest of a quarter.
 */
final class LiquidationRequest extends FormRequest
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
            'year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'quarter' => ['required', 'integer', 'min:1', 'max:4'],
            'simulate' => ['nullable', 'boolean'],
            'block_on_breach' => ['nullable', 'boolean'],
        ];
    }
}
