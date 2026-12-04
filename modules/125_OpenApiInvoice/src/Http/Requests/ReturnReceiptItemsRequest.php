<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * PATCH /IT-receipts/{id} and /IT-e-receipts/{id}: the products (and quantities) a customer returns.
 */
final class ReturnReceiptItemsRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'items' => ['required', 'array', 'min:1', 'max:500'],
            'items.*.id' => ['required'],
            'items.*.quantity' => ['required', 'numeric', 'gt:0'],
            'cashier_id' => ['sometimes', 'nullable', 'string', 'max:80'],
            'store_id' => ['sometimes', 'nullable', 'string', 'max:80'],
            'cr_id' => ['sometimes', 'nullable', 'string', 'max:80'],
        ];
    }

    /**
     * @return list<array{id: string|int, quantity: string|int|float}>
     */
    public function returnedItems(): array
    {
        return array_values(array_map(static fn (array $item): array => ['id' => $item['id'], 'quantity' => $item['quantity']], (array) $this->input('items')));
    }

    /**
     * @return array<string, mixed>
     */
    public function origin(): array
    {
        return $this->payload(['cashier_id', 'store_id', 'cr_id']);
    }
}
