<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Run (or simulate) the daily sweep of a cash pool.
 */
final class SweepRequest extends FormRequest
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
            'sweep_date' => ['nullable', 'date'],
            'simulate' => ['nullable', 'boolean'],
        ];
    }
}
