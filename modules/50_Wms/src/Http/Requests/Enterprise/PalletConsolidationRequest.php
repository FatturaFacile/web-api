<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Illuminate\Validation\Rule;
use Modules\Wms\Enterprise\Services\PalletConsolidationService;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Criteria of a pallet plan or build: the warehouse, optionally the orders, destinations and carrier to consolidate, the
 * container type and the weight and height limits of a pallet, and (when building) the bin the pallets are put in.
 */
final class PalletConsolidationRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')],
            'sales_order_ids' => ['sometimes', 'nullable', 'array', 'max:500'],
            'sales_order_ids.*' => ['uuid', 'distinct', $this->ownRow('sales_orders')],
            'destination_keys' => ['sometimes', 'nullable', 'array', 'max:200'],
            'destination_keys.*' => ['string', 'max:190'],
            'carrier' => ['sometimes', 'nullable', 'string', 'max:120'],
            'group_by' => ['sometimes', 'nullable', 'string', Rule::in([PalletConsolidationService::GroupByPostalCode, PalletConsolidationService::GroupByAddress])],
            'container_type' => ['sometimes', 'nullable', 'string', Rule::in(['euro_pallet', 'industrial_pallet', 'roll_cage'])],
            'max_weight_kg' => ['sometimes', 'nullable', 'numeric', 'gt:0', 'max:100000'],
            'max_height_cm' => ['sometimes', 'nullable', 'numeric', 'gt:0', 'max:1000'],
            'bin_id' => ['sometimes', 'nullable', 'uuid', $this->ownRow('warehouse_bins')],
        ];
    }
}
