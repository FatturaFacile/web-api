<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;

/**
 * Material lines of a multi-supplier comparison: typed in, or loaded from a quote, a bill of materials or a purchase requisition.
 */
final class EvaluateComparisonRequest extends FormRequest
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
            'lines' => ['nullable', 'array', 'max:500'],
            'lines.*.key' => ['nullable', 'string', 'max:40'],
            'lines.*.item_id' => ['nullable', 'uuid'],
            'lines.*.ean_gtin' => ['nullable', 'string', 'max:20'],
            'lines.*.manufacturer_code' => ['nullable', 'string', 'max:80'],
            'lines.*.manufacturer_name' => ['nullable', 'string', 'max:120'],
            'lines.*.description' => ['nullable', 'string', 'max:500'],
            'lines.*.quantity' => ['required', 'numeric', 'gt:0'],
            'lines.*.max_lead_time_days' => ['nullable', 'integer', 'min:0', 'max:3650'],
            'quote_id' => ['nullable', 'uuid'],
            'bom_id' => ['nullable', 'uuid'],
            'purchase_request_id' => ['nullable', 'uuid'],
            'quantity' => ['nullable', 'numeric', 'gt:0'],
            'overrides' => ['nullable', 'array'],
            'overrides.*' => ['uuid'],
        ];
    }

    public function after(): array
    {
        return [
            function (Validator $validator): void {
                $hasSource = ! empty($this->input('lines')) || $this->filled('quote_id') || $this->filled('bom_id') || $this->filled('purchase_request_id');

                if (! $hasSource) {
                    $validator->errors()->add('lines', __('supplier_catalog.errors.no_material_lines'));
                }
            },
        ];
    }
}
