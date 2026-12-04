<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\LogisticUnitType;

/**
 * An advance shipping notice sent from the portal (create or replace a draft): the supplier delivery note, the lines with
 * lot and dates, and the logistic units with their SSCC. The rules that need the order and the warehouse data (open
 * quantity, lot and expiry of the item, SSCC check digit and uniqueness) are checked by the service.
 */
final class AsnRequest extends FormRequest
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
            'purchase_order_id' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid'],
            'supplier_ddt_number' => ['required', 'string', 'max:60'],
            'supplier_ddt_date' => ['nullable', 'date_format:Y-m-d'],
            'ship_date' => ['required', 'date_format:Y-m-d'],
            'expected_arrival_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:ship_date'],
            'carrier_name' => ['nullable', 'string', 'max:150'],
            'tracking_number' => ['nullable', 'string', 'max:100'],
            'packages_count' => ['nullable', 'integer', 'min:1', 'max:100000'],
            'gross_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,3'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'lines' => ['required', 'array', 'min:1', 'max:200'],
            'lines.*.purchase_order_line_id' => ['required', 'uuid'],
            'lines.*.quantity_shipped' => ['required', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4'],
            'lines.*.supplier_lot_number' => ['nullable', 'string', 'max:100'],
            'lines.*.production_date' => ['nullable', 'date_format:Y-m-d'],
            'lines.*.lot_expiry_date' => ['nullable', 'date_format:Y-m-d'],
            'lines.*.notes' => ['nullable', 'string', 'max:1000'],
            'logistic_units' => ['nullable', 'array', 'max:500'],
            'logistic_units.*.sscc' => ['required', 'string', 'max:30'],
            'logistic_units.*.unit_type' => ['required', Rule::in(LogisticUnitType::values())],
            'logistic_units.*.gross_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,3'],
            'logistic_units.*.lines' => ['nullable', 'array', 'max:200'],
            'logistic_units.*.lines.*.line_number' => ['required', 'integer', 'min:1'],
            'logistic_units.*.lines.*.quantity' => ['required', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function messages(): array
    {
        return [
            'expected_arrival_date.after_or_equal' => (string) __('supplier_orders.validation.arrival_after_ship'),
            'lines.*.quantity_shipped.gt' => (string) __('supplier_orders.validation.quantity_positive'),
            'lines.*.quantity_shipped.decimal' => (string) __('supplier_orders.validation.quantity_decimals'),
            'logistic_units.*.lines.*.quantity.gt' => (string) __('supplier_orders.validation.quantity_positive'),
            'lines.required' => (string) __('supplier_orders.validation.lines_required'),
            'lines.min' => (string) __('supplier_orders.validation.lines_required'),
        ];
    }
}
