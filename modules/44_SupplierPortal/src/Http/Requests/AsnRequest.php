<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Advance shipping notice: orders, carrier, waybill, arrival date, packages and the shipped lines with batch and expiry.
 * `purchase_order_ids` and `lines` may arrive as JSON text in a multipart body (with the delivery note).
 */
final class AsnRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        foreach (['purchase_order_ids', 'lines'] as $key) {
            $value = $this->input($key);

            if (is_string($value) && $value !== '') {
                $decoded = json_decode($value, true);

                if (is_array($decoded)) {
                    $this->merge([$key => $decoded]);
                }
            }
        }

        if ($this->has('submit')) {
            $this->merge(['submit' => filter_var($this->input('submit'), FILTER_VALIDATE_BOOLEAN)]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'submit' => ['nullable', 'boolean'],
            'purchase_order_ids' => ['required', 'array', 'min:1', 'max:20'],
            'purchase_order_ids.*' => ['uuid', 'distinct'],
            'carrier_name' => ['nullable', 'string', 'max:150'],
            'tracking_number' => ['nullable', 'string', 'max:100'],
            'waybill_number' => ['nullable', 'string', 'max:100'],
            'shipped_at' => ['nullable', 'date_format:Y-m-d'],
            'estimated_arrival_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:shipped_at'],
            'package_count' => ['nullable', 'integer', 'min:1', 'max:100000'],
            'gross_weight_kg' => ['nullable', 'numeric', 'min:0'],
            'net_weight_kg' => ['nullable', 'numeric', 'min:0'],
            'volume_m3' => ['nullable', 'numeric', 'min:0'],
            'length_cm' => ['nullable', 'numeric', 'min:0'],
            'width_cm' => ['nullable', 'numeric', 'min:0'],
            'height_cm' => ['nullable', 'numeric', 'min:0'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'delivery_note' => ['nullable', 'file', 'max:'.(int) config('supplier_portal.upload_max_kilobytes'), 'mimes:pdf,png,jpg,jpeg'],
            'lines' => ['required', 'array', 'min:1', 'max:1000'],
            'lines.*.purchase_order_line_id' => ['required', 'uuid'],
            'lines.*.quantity_shipped' => ['required', 'numeric', 'gt:0'],
            'lines.*.batch_number' => ['nullable', 'string', 'max:100'],
            'lines.*.expiry_date' => ['nullable', 'date_format:Y-m-d'],
            'lines.*.package_reference' => ['nullable', 'string', 'max:100'],
        ];
    }
}
