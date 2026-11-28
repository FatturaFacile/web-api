<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Application\Services\ContactLabel;
use Modules\EyewearManufacturing\Domain\Enums\StageStatus;
use Modules\EyewearManufacturing\Models\LotStage;

/**
 * @mixin LotStage
 */
final class LotStageResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'lot_id' => $this->lot_id,
            'sequence' => $this->sequence,
            'stage' => $this->stage->value,
            'status' => $this->status->value,
            'subcontractor_contact_id' => $this->subcontractor_contact_id,
            'subcontractor_name' => $this->relationLoaded('subcontractor') ? ContactLabel::of($this->subcontractor) : null,
            'quantity_in' => $this->quantity_in,
            'quantity_out' => $this->quantity_out,
            'scrap_quantity' => $this->scrap_quantity,
            'scrap_percent' => $this->scrap_percent,
            'expected_scrap_percent' => $this->expected_scrap_percent,
            'scrap_variance' => round(max(0.0, (float) $this->scrap_percent - (float) $this->expected_scrap_percent), 2),
            'scrap_alert' => $this->status === StageStatus::DONE && (float) $this->scrap_percent - (float) $this->expected_scrap_percent > (float) config('eyewear.scrap_variance_alert_points'),
            'expected_end' => $this->expected_end?->toDateString(),
            'started_at' => $this->started_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
        ];
    }
}
