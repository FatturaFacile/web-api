<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;

/**
 * What a supplier sees of its own vendor rating on the portal: tier, score, the four KPI values with their weights and
 * sample sizes, the thresholds of the tiers, its compliance blocks and the improvement hints. It never carries the price
 * benchmark, the non-conformity penalty detail, internal notes or any other supplier. Wraps
 * `['snapshot' => ?VendorRatingSnapshot, 'hints' => list<array>]`.
 *
 * @property array{snapshot: ?VendorRatingSnapshot, hints: list<array<string, mixed>>} $resource
 */
final class SupplierVendorRatingResource extends JsonResource
{
    /**
     * Sample entries a supplier may see per KPI (counts of its own documents; the price benchmark and the penalty stay internal).
     *
     * @var array<string, list<string>>
     */
    private const array VisibleSample = [
        'delivery' => ['lines', 'on_time_lines', 'in_full_lines', 'otif_lines', 'late_or_short_lines'],
        'quality' => ['receipt_lines', 'inspected_lines', 'rejected_lines', 'rejected_lines_percent', 'ncr_count', 'ncr_open'],
        'price' => ['invoice_lines'],
        'compliance' => ['completeness_percent', 'blocking_issues'],
    ];

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var VendorRatingSnapshot|null $snapshot */
        $snapshot = $this->resource['snapshot'];

        if ($snapshot === null) {
            return ['rated' => false, 'tier' => null, 'total_score' => null, 'hints' => $this->resource['hints']];
        }

        $kpis = [];

        foreach ($snapshot->kpis as $key => $kpi) {
            $kpis[] = [
                'key' => $key,
                'value' => $kpi['value'],
                'weight' => $kpi['weight'],
                'effective_weight' => $kpi['effective_weight'],
                'data_available' => $kpi['data_available'],
                'sample' => array_intersect_key($kpi['sample'], array_flip(self::VisibleSample[$key] ?? [])),
            ];
        }

        $profile = $snapshot->weights;

        return [
            'rated' => $snapshot->tier !== null,
            'tier' => $snapshot->tier,
            'total_score' => $snapshot->total_score,
            'previous_tier' => $snapshot->previous_tier,
            'score_delta' => $snapshot->score_delta,
            'period_from' => $snapshot->period_from->toDateString(),
            'period_to' => $snapshot->period_to->toDateString(),
            'computed_at' => $snapshot->computed_at->toIso8601String(),
            'thresholds' => $profile['thresholds'] ?? null,
            'kpis' => $kpis,
            'blocking_reasons' => $snapshot->blocking_reasons ?? [],
            'hints' => $this->resource['hints'],
        ];
    }
}
