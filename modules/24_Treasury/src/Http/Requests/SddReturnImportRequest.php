<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A pain.002 file with the rejected and returned direct debits.
 */
final class SddReturnImportRequest extends FormRequest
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
            'file' => ['required', 'file', 'mimes:xml,txt', 'max:10240'],
            'bank_fee' => ['nullable', 'numeric', 'min:0'],
            'value_date' => ['nullable', 'date'],
        ];
    }
}
