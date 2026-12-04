<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

final class UpdateCashRegisterRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['label' => ['required', 'string', 'max:120']];
    }
}
