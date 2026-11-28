<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Link the invoice of the repair to the ticket.
 */
final class AttachInvoiceRequest extends FormRequest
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
            'invoice_id' => ['required', 'uuid'],
        ];
    }
}
