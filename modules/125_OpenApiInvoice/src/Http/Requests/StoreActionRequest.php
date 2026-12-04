<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * POST /IT-store/{id}/{action}: close, emergency report, offline communication and inactivity communication. The body
 * differs per action (the specification gives one shape for each).
 */
final class StoreActionRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $common = ['fiscal_id' => ['sometimes', 'nullable', 'string', 'max:40']];

        return $common + match ((string) $this->route('action')) {
            'emergency-report' => [
                'outage_started_at' => ['required', 'date'],
                'reason' => ['required', Rule::in(['pem-software-problems', 'pem-hardware-problems'])],
                'notes' => ['sometimes', 'nullable', 'string', 'max:1000'],
            ],
            'offline-communication' => [
                'start_at' => ['required', 'date'],
                'end_at' => ['required', 'date', 'after_or_equal:start_at'],
            ],
            'inactivity-communication' => [
                'datetime' => ['required', 'date'],
                'documents_count' => ['required', 'integer', 'min:0'],
                'cash_payment_amount' => ['sometimes', 'nullable', 'string'],
                'electronic_payment_amount' => ['sometimes', 'nullable', 'string'],
                'discount' => ['sometimes', 'nullable', 'string'],
                'ticket_restaurant_payment_amount' => ['sometimes', 'nullable', 'string'],
                'ticket_restaurant_quantity' => ['sometimes', 'integer', 'min:0'],
                'entries' => ['required', 'array', 'min:1'],
                'entries.*.partial_amount' => ['required', 'string'],
                'entries.*.vat_rate_code' => ['sometimes', 'nullable', 'string', 'max:10'],
                'entries.*.vat_amount' => ['sometimes', 'nullable', 'string'],
                'entries.*.simplified_vat_allocation' => ['sometimes', 'boolean'],
                'entries.*.ateco_code' => ['sometimes', 'nullable', 'string', 'max:20'],
            ],
            default => [],
        };
    }

    /**
     * @return array<string, mixed>
     */
    public function actionPayload(): array
    {
        $keys = match ((string) $this->route('action')) {
            'emergency-report' => ['outage_started_at', 'reason', 'notes'],
            'offline-communication' => ['start_at', 'end_at'],
            'inactivity-communication' => ['datetime', 'documents_count', 'cash_payment_amount', 'electronic_payment_amount', 'discount', 'ticket_restaurant_payment_amount', 'ticket_restaurant_quantity', 'entries'],
            default => [],
        };

        return $this->payload($keys);
    }
}
