<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Illuminate\Validation\Rule;
use Modules\Wms\Enterprise\Services\WarehouseMapService;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Query filters of the enterprise WMS lists, the map and the overview.
 */
final class EnterpriseFilterRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'page' => ['sometimes', 'integer', 'min:1'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:100'],
            'warehouse_id' => ['sometimes', 'uuid'],
            'bin_id' => ['sometimes', 'uuid'],
            'status' => ['sometimes', 'string', 'max:20'],
            'container_type' => ['sometimes', 'string', 'max:30'],
            'shipping_carrier_id' => ['sometimes', 'uuid'],
            'search' => ['sometimes', 'string', 'max:100'],
            'metric' => ['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)],
            'days' => ['sometimes', 'integer', 'min:1', 'max:31'],
            'limit' => ['sometimes', 'integer', 'min:1', 'max:20'],
            'format' => ['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])],
        ];
    }
}
