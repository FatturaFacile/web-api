<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Generate the pain.001 payment order of Swiss tax installments. */
final class GeneratePain001Request extends FormRequest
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
            'version' => ['sometimes', Rule::in(['03', '09'])],
            'installment_ids' => ['nullable', 'array', 'min:1'],
            'installment_ids.*' => ['uuid'],
            'execution_date' => ['nullable', 'date', 'after_or_equal:today'],
        ];
    }
}
