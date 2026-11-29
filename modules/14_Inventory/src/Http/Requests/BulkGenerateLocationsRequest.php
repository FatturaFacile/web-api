<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\LocationTopologyService;

/**
 * The layout of a zone to generate in one batch: how many aisles, racks, shelves and bins, and the limits and size every
 * generated bin gets.
 */
final class BulkGenerateLocationsRequest extends FormRequest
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
            'zone_code' => ['required', 'string', 'max:50'],
            'zone_name' => ['nullable', 'string', 'max:100'],
            'zone_type' => ['nullable', 'string', 'in:receiving,storage,picking,packing,shipping,quarantine,transit,bulk,cold,hazmat,high_value'],
            'aisles' => ['required', 'integer', 'min:1', 'max:'.LocationTopologyService::MAX_BULK_BINS],
            'racks' => ['required', 'integer', 'min:1', 'max:'.LocationTopologyService::MAX_BULK_BINS],
            'shelves' => ['required', 'integer', 'min:1', 'max:'.LocationTopologyService::MAX_BULK_BINS],
            'bins' => ['required', 'integer', 'min:1', 'max:'.LocationTopologyService::MAX_BULK_BINS],
            'max_weight_kg' => ['nullable', 'numeric', 'gt:0'],
            'max_volume_cbm' => ['nullable', 'numeric', 'gt:0'],
            'max_quantity' => ['nullable', 'numeric', 'gt:0'],
            'length_cm' => ['nullable', 'numeric', 'gt:0'],
            'width_cm' => ['nullable', 'numeric', 'gt:0'],
            'height_cm' => ['nullable', 'numeric', 'gt:0'],
            'spacing' => ['nullable', 'numeric', 'gt:0'],
            'storage_type' => ['nullable', 'string', 'in:'.implode(',', WarehouseBin::STORAGE_TYPES)],
            'min_temp_c' => ['nullable', 'numeric', 'between:-80,80'],
            'max_temp_c' => ['nullable', 'numeric', 'between:-80,80', 'gte:min_temp_c'],
            'is_hazmat_allowed' => ['nullable', 'boolean'],
            'abc_velocity_class' => ['nullable', 'string', 'in:A,B,C'],
            'max_handling_units' => ['nullable', 'integer', 'min:1', 'max:1000'],
        ];
    }
}
