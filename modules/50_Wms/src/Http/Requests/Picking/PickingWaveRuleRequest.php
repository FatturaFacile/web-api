<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\DeliveryPriority;
use Modules\Wms\Picking\Enums\PickingStrategy;

/**
 * Payload to create or change a picking wave rule.
 */
final class PickingWaveRuleRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'name' => ['required', 'string', 'max:120'],
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('picking_wave_rules', 'code')],
            'is_active' => ['boolean'],
            'priority' => ['integer', 'min:0', 'max:1000'],
            'carrier_ids' => ['nullable', 'array', 'max:50'],
            'carrier_ids.*' => ['uuid', $this->ownRow('shipping_carriers')],
            'cutoff_time' => ['nullable', 'date_format:H:i'],
            'delivery_priority' => ['string', Rule::enum(DeliveryPriority::class)],
            'shipping_zone' => ['nullable', 'string', 'max:60'],
            'country_codes' => ['nullable', 'array', 'max:60'],
            'country_codes.*' => ['string', 'size:2', 'alpha'],
            'postal_code_prefixes' => ['nullable', 'array', 'max:100'],
            'postal_code_prefixes.*' => ['string', 'max:10'],
            'single_line_only' => ['boolean'],
            'max_orders_per_wave' => ['nullable', 'integer', 'min:1', 'max:5000'],
            'max_lines_per_wave' => ['nullable', 'integer', 'min:1', 'max:50000'],
            'max_total_weight_kg' => ['nullable', 'numeric', 'min:0.001', 'max:999999999'],
            'default_picking_strategy' => ['string', Rule::enum(PickingStrategy::class)],
            'auto_release' => ['boolean'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ]);

        return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;
    }
}
