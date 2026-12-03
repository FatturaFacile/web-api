<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Critical spare part configuration of an asset.
 */
final class SaveSpareRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'asset_id' => [$required, 'uuid'],
            'warehouse_item_id' => [$required, 'uuid'],
            'min_stock_threshold' => [$required, 'numeric', 'min:0'],
            'reorder_qty' => ['nullable', 'numeric', 'min:0'],
            'lead_time_days' => ['nullable', 'integer', 'min:0', 'max:3650'],
            'is_critical_spare' => ['nullable', 'boolean'],
        ];
    }
}
