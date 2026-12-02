<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\PlantAssetProfile;

/**
 * Creates or changes the plant profile of an asset (upsert).
 */
final class SaveAssetProfileRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'criticality' => ['sometimes', Rule::in(PlantAssetProfile::Criticalities)],
            'operational_status' => ['sometimes', Rule::in(PlantAssetProfile::OperationalStatuses)],
            'node_type' => ['sometimes', Rule::in(PlantAssetProfile::NodeTypes)],
            'manufacturer' => ['sometimes', 'nullable', 'string', 'max:160'],
            'model' => ['sometimes', 'nullable', 'string', 'max:160'],
            'operating_hours' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'cycle_count' => ['sometimes', 'integer', 'min:0'],
            'hours_meter_code' => ['sometimes', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/'],
            'spare_parts' => ['sometimes', 'nullable', 'array', 'max:200'],
            'spare_parts.*.product_id' => ['required', 'uuid', $this->ownRecord('products')],
            'spare_parts.*.quantity' => ['required', 'numeric', 'min:0'],
            'spare_parts.*.notes' => ['nullable', 'string', 'max:500'],
            'technical_specs' => ['sometimes', 'nullable', 'array'],
        ];
    }
}
