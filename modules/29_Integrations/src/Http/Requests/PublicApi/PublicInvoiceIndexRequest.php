<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Requests\PublicApi;

use Illuminate\Foundation\Http\FormRequest;

final class PublicInvoiceIndexRequest extends FormRequest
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
            'status' => ['nullable', 'string', 'in:draft,posted,cancelled'],
            'invoice_type' => ['nullable', 'string', 'in:standard,credit_note,proforma'],
            'payment_status' => ['nullable', 'string', 'in:unpaid,partial,paid'],
            'client_id' => ['nullable', 'uuid'],
            'number' => ['nullable', 'string', 'max:100'],
            'date_from' => ['nullable', 'date'],
            'date_to' => ['nullable', 'date'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:200'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
