<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CuttingOptimizer\Models\Placement;

/**
 * @mixin Placement
 */
final class PlacementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'demand_item_id' => $this->demand_item_id,
            'piece_index' => $this->piece_index,
            'x_mm' => $this->x_mm,
            'y_mm' => $this->y_mm,
            'width_mm' => $this->width_mm,
            'height_mm' => $this->height_mm,
            'length_mm' => $this->length_mm,
            'rotation_deg' => $this->rotation_deg,
            'left_angle_deg' => $this->left_angle_deg,
            'right_angle_deg' => $this->right_angle_deg,
            'step_sequence' => $this->step_sequence,
            'guillotine_stage' => $this->guillotine_stage,
            'outline' => $this->outline_json,
            'cut_confirmed' => $this->cut_confirmed,
            'label_ready_at' => $this->label_ready_at?->toIso8601String(),
            'label_printed_at' => $this->label_printed_at?->toIso8601String(),
            'label' => $this->whenLoaded('demandItem', fn (): ?string => $this->demandItem?->label),
            'assembly_position' => $this->whenLoaded('demandItem', fn (): ?string => $this->demandItem?->assembly_position),
            'customer_reference' => $this->whenLoaded('demandItem', fn (): ?string => $this->demandItem?->customer_reference),
            'source_reference' => $this->whenLoaded('demandItem', fn (): ?string => $this->demandItem?->source_reference),
        ];
    }
}
