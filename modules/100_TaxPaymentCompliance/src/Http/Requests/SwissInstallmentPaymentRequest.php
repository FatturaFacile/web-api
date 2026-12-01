<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Record a payment of a Swiss tax installment. */
final class SwissInstallmentPaymentRequest extends FormRequest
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
            'installment_id' => ['required', 'uuid'],
            'paid_amount' => ['required', 'numeric', 'gt:0', 'max:999999999999.99'],
            'payment_date' => ['required', 'date'],
            'qr_payload' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
