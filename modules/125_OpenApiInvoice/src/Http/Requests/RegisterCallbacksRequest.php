<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Binds the callbacks of a company to the webhook of this installation; an empty list binds every event of the country.
 */
final class RegisterCallbacksRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'events' => ['sometimes', 'array'],
            'events.*' => ['string', Rule::in(['receipt', 'receipt-credentials', 'receipt-retry', 'receipt-error', 'customer-invoice', 'supplier-invoice', 'formal-agreement'])],
        ];
    }
}
