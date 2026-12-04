<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * POST /FR-payment-notifications: the invoice that was paid, by its API id or its document number.
 */
final class PaymentNotificationRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'invoice_id' => ['required_without:document_number', 'nullable', 'string', 'max:80'],
            'document_number' => ['required_without:invoice_id', 'nullable', 'string', 'max:60'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function notification(): array
    {
        return array_filter($this->payload(['invoice_id', 'document_number']), static fn (mixed $value): bool => $value !== null && $value !== '');
    }
}
