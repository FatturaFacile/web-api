<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;

/**
 * A vendor rating snapshot with the breakdown of the four KPIs (internal view).
 *
 * @mixin VendorRatingSnapshot
 */
final class VendorRatingSnapshotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->whenLoaded('supplier', fn () => $this->supplier?->company_name),
            'period_from' => $this->period_from->toDateString(),
            'period_to' => $this->period_to->toDateString(),
            'trigger' => $this->trigger,
            'total_score' => $this->total_score,
            'tier' => $this->tier,
            'previous_score' => $this->previous_score,
            'previous_tier' => $this->previous_tier,
            'score_delta' => $this->score_delta,
            'is_latest' => $this->is_latest,
            'kpis' => self::kpiList($this->kpis),
            'profile' => $this->weights,
            'blocking_reasons' => $this->blocking_reasons ?? [],
            'computed_at' => $this->computed_at->toIso8601String(),
        ];
    }

    /**
     * The KPI map of a snapshot as an ordered list, each entry carrying its key.
     *
     * @param  array<string, array<string, mixed>>  $kpis
     * @return list<array<string, mixed>>
     */
    public static function kpiList(array $kpis): array
    {
        $list = [];

        foreach ($kpis as $key => $kpi) {
            $list[] = ['key' => $key, ...$kpi];
        }

        return $list;
    }
}
