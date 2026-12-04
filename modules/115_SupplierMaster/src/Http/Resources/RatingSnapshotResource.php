<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierMaster\Models\RatingSnapshot;

/**
 * @property RatingSnapshot $resource
 */
final class RatingSnapshotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $snapshot = $this->resource;

        return [
            'id' => (string) $snapshot->id,
            'calculated_at' => $snapshot->calculated_at->toIso8601String(),
            'trigger' => $snapshot->trigger,
            'score' => (float) $snapshot->score,
            'tier' => $snapshot->tier,
            'components' => [
                'otif' => $snapshot->otif_score === null ? null : (float) $snapshot->otif_score,
                'quality' => $snapshot->quality_score === null ? null : (float) $snapshot->quality_score,
                'price' => $snapshot->price_score === null ? null : (float) $snapshot->price_score,
                'compliance' => $snapshot->compliance_score === null ? null : (float) $snapshot->compliance_score,
            ],
            'weights' => $snapshot->weights,
            'sample' => $snapshot->sample,
        ];
    }
}
