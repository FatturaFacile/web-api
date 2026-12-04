<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * POST /IT-cashiers
 */
final class CreateCashierRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'email' => ['required', 'email', 'max:255'],
            'name' => ['required', 'string', 'max:255'],
            'fiscal_id' => ['required', 'string', 'max:40'],
        ];
    }

    /**
     * @return array{email: string, name: string, fiscal_id: string}
     */
    public function cashier(): array
    {
        /** @var array{email: string, name: string, fiscal_id: string} */
        return $this->payload(['email', 'name', 'fiscal_id']);
    }
}
