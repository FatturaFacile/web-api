<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * One returned direct debit entered by hand (unpaid notice of the bank).
 */
final class StoreSddReturnRequest extends FormRequest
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
            'collection_item_id' => ['required', 'uuid'],
            'reason_code' => ['required', 'string', 'regex:/^[A-Z]{2}\d{2}$/'],
            'description' => ['nullable', 'string', 'max:255'],
            'bank_fee' => ['nullable', 'numeric', 'min:0'],
            'value_date' => ['nullable', 'date'],
        ];
    }
}
