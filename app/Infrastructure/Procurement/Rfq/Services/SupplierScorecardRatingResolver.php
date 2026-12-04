<?php

declare(strict_types=1);

namespace App\Infrastructure\Procurement\Rfq\Services;

use App\Domain\Procurement\Rfq\Contracts\SupplierRatingResolverInterface;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierEvaluation;
use Modules\Procurement\Models\SupplierScorecard;
use Modules\SupplierMaster\Models\RatingSettings;

/**
 * Resolves a normalized 0..100 rating from Mod 043 Supplier Scorecard / Evaluation / Rating grade.
 */
final class SupplierScorecardRatingResolver implements SupplierRatingResolverInterface
{
    public function resolveRating(string $supplierId): float
    {
        return $this->resolveRatings([$supplierId])[$supplierId] ?? 75.0;
    }

    /**
     * @param  list<string>  $supplierIds
     * @return array<string, float>
     */
    public function resolveRatings(array $supplierIds): array
    {
        if ($supplierIds === []) {
            return [];
        }

        $scorecards = SupplierScorecard::query()
            ->whereIn('supplier_id', $supplierIds)
            ->orderByDesc('year')
            ->orderByDesc('quarter')
            ->get()
            ->groupBy('supplier_id')
            ->map(static fn ($group) => $group->first());

        $evaluations = SupplierEvaluation::query()
            ->whereIn('supplier_id', $supplierIds)
            ->orderByDesc('evaluation_period_end')
            ->get()
            ->groupBy('supplier_id')
            ->map(static fn ($group) => $group->first());

        $suppliers = Supplier::query()
            ->whereIn('id', $supplierIds)
            ->get(['id', 'rating', 'rating_score'])
            ->keyBy('id');

        $ratings = [];
        $bands = $this->tierBands();

        foreach ($supplierIds as $supplierId) {
            // The score kept on the supplier by the vendor rating (Mod 043) is the single source of truth.
            $score = $suppliers->get($supplierId)?->rating_score;
            if ($score !== null) {
                $ratings[$supplierId] = round(max(0.0, min(100.0, (float) $score)), 2);

                continue;
            }

            /** @var SupplierScorecard|null $scorecard */
            $scorecard = $scorecards->get($supplierId);
            if ($scorecard !== null) {
                $otif = (float) $scorecard->otif_percentage;
                $compliance = (float) $scorecard->compliance_score;
                $ratings[$supplierId] = round(max(0.0, min(100.0, ($otif + $compliance) / 2.0)), 2);

                continue;
            }

            /** @var SupplierEvaluation|null $evaluation */
            $evaluation = $evaluations->get($supplierId);
            if ($evaluation !== null) {
                $otd = (float) $evaluation->on_time_delivery_rate;
                $quality = (float) $evaluation->quality_acceptance_rate;
                $price = (float) $evaluation->price_competitiveness_score;
                $ratings[$supplierId] = round(max(0.0, min(100.0, ($otd + $quality + $price) / 3.0)), 2);

                continue;
            }

            $grade = strtoupper((string) ($suppliers->get($supplierId)->rating ?? ''));
            $ratings[$supplierId] = match (true) {
                $grade === 'A+' || $grade === 'A' => $bands['A'],
                $grade === 'B' => $bands['B'],
                $grade === 'C' => $bands['C'],
                $grade === 'D' => $bands['D'],
                is_numeric($grade) => round(max(0.0, min(100.0, (float) $grade)), 2),
                default => 75.0,
            };
        }

        return $ratings;
    }

    /**
     * Midpoint of the score band of each tier (A, B, C, D) under the tier thresholds of the company (90/75/60 by default),
     * the stand-in score of a supplier that only has a letter grade.
     *
     * @return array{A: float, B: float, C: float, D: float}
     */
    private function tierBands(): array
    {
        $settings = RatingSettings::query()->first();
        $a = (float) ($settings->tier_a_threshold ?? 90);
        $b = (float) ($settings->tier_b_threshold ?? 75);
        $c = (float) ($settings->tier_c_threshold ?? 60);

        return ['A' => round(($a + 100.0) / 2.0, 2), 'B' => round(($b + $a) / 2.0, 2), 'C' => round(($c + $b) / 2.0, 2), 'D' => round($c / 2.0, 2)];
    }
}
