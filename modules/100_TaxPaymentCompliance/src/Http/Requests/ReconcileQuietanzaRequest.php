<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Register the quietanza (receipt) of an exported F24. */
final class ReconcileQuietanzaRequest extends FormRequest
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
            'protocol_number' => ['nullable', 'string', 'max:40'],
            'paid_on' => ['nullable', 'date'],
            'receipt' => ['nullable', 'file', 'max:10240', 'mimes:pdf,txt,xml'],
        ];
    }
}
