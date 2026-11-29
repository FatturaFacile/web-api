<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CuttingOptimizer\Models\DemandItem;

/**
 * @mixin DemandItem
 */
final class DemandItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'job_id' => $this->job_id,
            'source_type' => $this->source_type->value,
            'source_id' => $this->source_id,
            'source_reference' => $this->source_reference,
            'label' => $this->label,
            'quantity' => $this->quantity,
            'allocated_quantity' => $this->allocated_quantity,
            'length_mm' => $this->length_mm,
            'width_mm' => $this->width_mm,
            'thickness_mm' => $this->thickness_mm,
            'contour_json' => $this->contour_json,
            'left_angle_deg' => $this->left_angle_deg,
            'right_angle_deg' => $this->right_angle_deg,
            'grain_direction' => $this->grain_direction->value,
            'assembly_position' => $this->assembly_position,
            'customer_reference' => $this->customer_reference,
        ];
    }
}
