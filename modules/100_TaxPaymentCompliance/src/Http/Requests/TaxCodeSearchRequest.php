<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Search the codici tributo catalogue. */
final class TaxCodeSearchRequest extends FormRequest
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
            'search' => ['nullable', 'string', 'max:40'],
            'section' => ['nullable', 'string', 'max:20'],
            'group' => ['nullable', 'string', 'max:20'],
        ];
    }
}
