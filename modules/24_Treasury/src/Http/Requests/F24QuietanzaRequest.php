<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The quietanza of an F24: payment date, protocol, bank debit reference and the optional receipt (PDF or XML).
 */
final class F24QuietanzaRequest extends FormRequest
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
            'quietanza_date' => ['required', 'date', 'before_or_equal:today'],
            'quietanza_protocol' => ['required', 'string', 'max:40'],
            'quietanza_bank_reference' => ['nullable', 'string', 'max:60'],
            'receipt' => ['nullable', 'file', 'mimes:pdf,xml', 'max:10240'],
        ];
    }
}
