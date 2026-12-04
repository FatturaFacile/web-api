<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The change proposal of a supplier on one of its orders, sent from the portal: per line a different quantity, unit price
 * and/or delivery date (only the fields that change), with a note. The portal token authenticates the supplier; the order
 * rules (status, open proposal, received quantities) are checked by the service.
 */
final class ChangeProposalRequest extends FormRequest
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
            'header_note' => ['nullable', 'string', 'max:2000'],
            'lines' => ['required', 'array', 'min:1', 'max:200'],
            'lines.*.purchase_order_line_id' => ['required', 'uuid', 'distinct'],
            'lines.*.quantity' => ['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4'],
            'lines.*.unit_price' => ['nullable', 'numeric', 'min:0', 'max:999999999', 'decimal:0,4'],
            'lines.*.delivery_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:'.now()->toDateString()],
            'lines.*.note' => ['nullable', 'string', 'max:1000'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function messages(): array
    {
        return [
            'lines.*.quantity.gt' => (string) __('supplier_orders.validation.quantity_positive'),
            'lines.*.quantity.decimal' => (string) __('supplier_orders.validation.quantity_decimals'),
            'lines.*.unit_price.min' => (string) __('supplier_orders.validation.price_not_negative'),
            'lines.*.unit_price.decimal' => (string) __('supplier_orders.validation.price_decimals'),
            'lines.*.delivery_date.after_or_equal' => (string) __('supplier_orders.validation.date_not_past'),
            'lines.*.delivery_date.date_format' => (string) __('supplier_orders.validation.date_format'),
            'lines.required' => (string) __('supplier_orders.validation.lines_required'),
            'lines.min' => (string) __('supplier_orders.validation.lines_required'),
        ];
    }
}
