<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Link the QR-bill payload of a tax authority invoice to an installment. */
final class AttachQrBillRequest extends FormRequest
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
            'qr_payload' => ['required', 'string', 'max:2000'],
        ];
    }
}
