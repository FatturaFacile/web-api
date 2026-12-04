<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Scan an inbound FatturaPA XML against the CUP and the statutory clause of a project.
 */
final class ScanInvoiceRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'project_id' => ['required', 'uuid'],
            'xml' => ['required', 'string', 'max:5000000'],
            'dossier_id' => ['nullable', 'uuid'],
            'purchase_order_id' => ['nullable', 'uuid'],
            'inbound_invoice_id' => ['nullable', 'uuid'],
        ];
    }
}
