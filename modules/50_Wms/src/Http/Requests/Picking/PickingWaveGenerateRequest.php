<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\DeliveryPriority;
use Modules\Wms\Picking\Enums\PickingStrategy;

/**
 * Filters of a wave, to simulate it or to create it: typed in, or a saved wave rule (rule_id, also the id of the
 * preview route of a rule) whose values the filters sent here override.
 */
final class PickingWaveGenerateRequest extends WmsFormRequest
{
    protected function prepareForValidation(): void
    {
        if ($this->route('id') !== null && ! $this->has('rule_id')) {
            $this->merge(['rule_id' => (string) $this->route('id')]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'rule_id' => ['nullable', 'uuid', $this->ownRow('picking_wave_rules')],
            'warehouse_id' => ['required_without:rule_id', 'nullable', 'uuid', $this->ownRow('warehouses')],
            'strategy' => ['nullable', 'string', Rule::enum(PickingStrategy::class)],
            'customer_id' => ['nullable', 'uuid', $this->ownRow('contacts')],
            'carrier_ids' => ['nullable', 'array', 'max:50'],
            'carrier_ids.*' => ['uuid', $this->ownRow('shipping_carriers')],
            'delivery_date_from' => ['nullable', 'date'],
            'delivery_date_to' => ['nullable', 'date', 'after_or_equal:delivery_date_from'],
            'cutoff_time' => ['nullable', 'date_format:H:i'],
            'product_category_id' => ['nullable', 'uuid', $this->ownRow('stock_item_categories')],
            'single_line_only' => ['nullable', 'boolean'],
            'shipping_zone' => ['nullable', 'string', 'max:60'],
            'country_codes' => ['nullable', 'array', 'max:60'],
            'country_codes.*' => ['string', 'size:2', 'alpha'],
            'postal_code_prefixes' => ['nullable', 'array', 'max:100'],
            'postal_code_prefixes.*' => ['string', 'max:10'],
            'delivery_priority' => ['nullable', 'string', Rule::enum(DeliveryPriority::class)],
            'max_orders' => ['nullable', 'integer', 'min:1', 'max:5000'],
            'max_lines' => ['nullable', 'integer', 'min:1', 'max:50000'],
            'max_weight_kg' => ['nullable', 'numeric', 'min:0.001', 'max:999999999'],
            'sales_order_ids' => ['nullable', 'array', 'max:5000'],
            'sales_order_ids.*' => ['uuid', $this->ownRow('sales_orders')],
            'cart_id' => ['nullable', 'uuid', $this->ownRow('picking_carts')],
            'staging_bin_id' => ['nullable', 'uuid', $this->ownRow('warehouse_bins')],
            'assigned_user_id' => ['nullable', 'uuid'],
            'planned_start_at' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:5000'],
            'auto_release' => ['nullable', 'boolean'],
        ];
    }
}
