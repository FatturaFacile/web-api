<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialEam\Models\EamAsset;

/**
 * @mixin EamAsset
 */
final class AssetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'parent_asset_id' => $this->parent_asset_id,
            'hierarchy_level' => $this->hierarchy_level->value,
            'work_center_id' => $this->work_center_id,
            'work_center_name' => $this->getAttribute('work_center_name'),
            'fixed_asset_id' => $this->fixed_asset_id,
            'asset_code' => $this->asset_code,
            'asset_tag_qr' => $this->asset_tag_qr,
            'name' => $this->name,
            'manufacturer' => $this->manufacturer,
            'model' => $this->model,
            'serial_number' => $this->serial_number,
            'commissioning_date' => $this->commissioning_date?->toDateString(),
            'status' => $this->status->value,
            'criticality_class' => $this->criticality_class->value,
            'jurisdiction' => $this->jurisdiction->value,
            'equipment_class' => $this->equipment_class,
            'running_hours_counter' => $this->running_hours_counter,
            'cycles_stroke_counter' => $this->cycles_stroke_counter,
            'last_counter_at' => $this->last_counter_at?->toIso8601String(),
            'iot_metrics' => $this->iot_metrics_json ?? (object) [],
            'mtbf_hours' => $this->mtbf_hours,
            'mttr_minutes' => $this->mttr_minutes,
            'availability_percentage' => $this->availability_percentage,
            'replacement_value' => $this->replacement_value,
            'annual_cost_ratio_percentage' => $this->annual_cost_ratio_percentage,
            'tax_credit_program' => $this->tax_credit_program->value,
            'sworn_appraisal_reference' => $this->sworn_appraisal_reference,
            'sworn_appraisal_date' => $this->sworn_appraisal_date?->toDateString(),
            'responsible_user_id' => $this->responsible_user_id,
            'children_count' => (int) ($this->getAttribute('children_count') ?? 0),
            'open_work_orders' => (int) ($this->getAttribute('open_work_orders') ?? 0),
            'created_at' => $this->created_at?->toIso8601String(),
            'children' => self::collection($this->whenLoaded('children')),
        ];
    }
}
