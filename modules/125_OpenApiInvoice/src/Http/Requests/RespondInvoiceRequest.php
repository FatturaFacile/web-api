<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * POST /FR-invoices/{id}/response: the buyer lifecycle status of a received French invoice.
 */
final class RespondInvoiceRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'status' => ['required', Rule::in(['accepted', 'in_process', 'partially_accepted', 'disputed', 'rejected', 'payment_sent'])],
            'reason_code' => ['sometimes', 'nullable', Rule::in(['not_recognized', 'reference', 'legal', 'receiver_unknown', 'quality', 'delivery', 'price', 'quantity', 'item', 'payment_terms', 'not_registered', 'financial', 'other'])],
            'reason' => ['sometimes', 'nullable', 'string', 'max:500'],
            'effective_date' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function lifecycleResponse(): array
    {
        return array_filter($this->payload(['status', 'reason_code', 'reason', 'effective_date']), static fn (mixed $value): bool => $value !== null && $value !== '');
    }
}
