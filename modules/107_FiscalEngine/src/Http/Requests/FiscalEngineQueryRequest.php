<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Supply date and amount of the engine queries (VAT rates, stamp duty, withholding).
 */
final class FiscalEngineQueryRequest extends FormRequest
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
            'on' => ['sometimes', 'date_format:Y-m-d'],
            'amount' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'code' => ['sometimes', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-]+$/'],
        ];
    }
}
