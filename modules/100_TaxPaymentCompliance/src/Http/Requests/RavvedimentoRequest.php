<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Simulate, store or apply a ravvedimento operoso. */
final class RavvedimentoRequest extends FormRequest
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
            'original_tax_code' => ['required', 'string', 'max:12'],
            'original_tax_amount' => ['required', 'numeric', 'gt:0', 'max:999999999999.99'],
            'original_due_date' => ['required', 'date'],
            'planned_late_payment_date' => ['required', 'date', 'after:original_due_date'],
            'f24_id' => ['nullable', 'uuid'],
            'entity_code' => ['nullable', 'string', 'max:20'],
            'installment' => ['nullable', 'string', 'max:8'],
            'reference_number' => ['nullable', 'string', 'max:20'],
            'reference_year' => ['nullable', 'string', 'size:4'],
        ];
    }
}
