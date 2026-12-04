<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * PATCH /IT-configurations/{fiscal_id}/stores/{store_id}: the cash registers of a store.
 */
final class UpdateStoreCashRegistersRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'cash_registers' => ['required', 'array', 'min:1', 'max:50'],
            'cash_registers.*.cr_id' => ['sometimes', 'nullable', 'string', 'max:80'],
            'cash_registers.*.label' => ['required', 'string', 'max:120'],
        ];
    }
}
