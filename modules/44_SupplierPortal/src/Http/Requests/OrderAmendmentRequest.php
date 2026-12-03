<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Models\PurchaseOrderAmendment;

/**
 * Counter-proposal on a purchase order: a delivery date for the order and/or per line quantity, price and date.
 */
final class OrderAmendmentRequest extends FormRequest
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
            'reason' => ['required', Rule::in(PurchaseOrderAmendment::Reasons)],
            'supplier_note' => ['nullable', 'string', 'max:2000'],
            'proposed_delivery_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:today'],
            'price_adjustment_note' => ['nullable', 'string', 'max:2000'],
            'lines' => ['nullable', 'array', 'max:500'],
            'lines.*.purchase_order_line_id' => ['required', 'uuid', 'distinct'],
            'lines.*.proposed_quantity' => ['nullable', 'numeric', 'gt:0'],
            'lines.*.proposed_unit_price' => ['nullable', 'numeric', 'min:0'],
            'lines.*.proposed_delivery_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:today'],
            'lines.*.note' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
