<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Receive or correct the stock of a drawer.
 */
final class AdjustStockRequest extends FormRequest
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
            'delta' => ['required', 'integer', 'between:-10000,10000', 'not_in:0'],
        ];
    }
}
