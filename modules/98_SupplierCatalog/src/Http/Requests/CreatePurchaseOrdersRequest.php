<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The chosen allocation of the best-buy matrix: catalogue articles and quantities. Prices are never taken from the client.
 */
final class CreatePurchaseOrdersRequest extends FormRequest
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
            'allocations' => ['required', 'array', 'min:1', 'max:500'],
            'allocations.*.item_id' => ['required', 'uuid'],
            'allocations.*.quantity' => ['required', 'numeric', 'gt:0'],
            'order_date' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
