<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Illuminate\Validation\Rule;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to register a load unit (the LPN may be given, the SSCC-18 is allocated by the API).
 */
final class LoadUnitRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')],
            'bin_id' => ['nullable', 'uuid', $this->ownRow('warehouse_bins')],
            'container_type' => ['required', 'string', Rule::enum(ContainerType::class)],
            'lpn' => ['nullable', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_load_units', 'lpn')],
            'tare_weight_kg' => ['nullable', 'numeric', 'min:0'],
            'max_weight_kg' => ['nullable', 'numeric', 'gt:0'],
            'length_cm' => ['nullable', 'numeric', 'gt:0'],
            'width_cm' => ['nullable', 'numeric', 'gt:0'],
            'height_cm' => ['nullable', 'numeric', 'gt:0'],
            'is_hazmat' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
