<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Draft invoice of the pending MSP billing lines of a customer.
 */
final class InvoiceLinesRequest extends FormRequest
{
    use MspRules;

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
            'customer_id' => ['required', 'uuid', $this->inTenant('contacts')],
            'line_ids' => ['nullable', 'array'],
            'line_ids.*' => ['uuid', $this->inTenant('msp_billing_lines')],
        ];
    }
}
