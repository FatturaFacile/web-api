<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Support\Collection;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Domain\Enums\RatingTier;
use Modules\SupplierMaster\Models\RatingSettings;
use Modules\SupplierMaster\Models\RatingSnapshot;

/**
 * Calculates, stores and reads the vendor rating. Each recalculation writes a snapshot (the history) and refreshes the
 * score and tier kept on the supplier, which the lists and the purchase order gate read.
 */
final readonly class VendorRatingService
{
    public function __construct(
        private VendorRatingCalculator $calculator,
        private RatingSettingsService $settings,
    ) {}

    /**
     * Recalculates the supplier and stores a snapshot when something changed since the previous one (or when forced).
     *
     * @return array{snapshot: ?RatingSnapshot, score: ?float, tier: ?string, components: array<string, ?float>, weights: array<string, int>, sample: array<string, int>}
     */
    public function recalculate(Supplier $supplier, string $trigger = 'manual', bool $force = false): array
    {
        $settings = $this->settings->current();
        $result = $this->calculator->calculate($supplier, $settings);

        if ($result['score'] === null) {
            return ['snapshot' => null, 'score' => null, 'tier' => null, 'components' => $result['components'], 'weights' => $result['weights'], 'sample' => $result['sample']];
        }

        $tier = $this->tierFor($result['score'], $settings);
        $last = $this->latest($supplier);
        $unchanged = $last !== null
            && (float) $last->score === $result['score']
            && $last->tier === $tier->value
            && $this->sameComponents($last, $result['components']);

        $snapshot = $last;

        if ($force || ! $unchanged) {
            $snapshot = RatingSnapshot::query()->create([
                'supplier_id' => $supplier->id,
                'calculated_at' => now(),
                'trigger' => $trigger,
                'score' => $result['score'],
                'tier' => $tier->value,
                'otif_score' => $result['components']['otif'],
                'quality_score' => $result['components']['quality'],
                'price_score' => $result['components']['price'],
                'compliance_score' => $result['components']['compliance'],
                'weights' => $result['weights'],
                'sample' => $result['sample'],
            ]);
        }

        // The supplier row is a derived cache of the latest snapshot: written without model events or audit noise.
        Supplier::query()->whereKey($supplier->id)->update(['rating' => $tier->value, 'rating_score' => $result['score']]);

        return ['snapshot' => $snapshot, 'score' => $result['score'], 'tier' => $tier->value, 'components' => $result['components'], 'weights' => $result['weights'], 'sample' => $result['sample']];
    }

    /**
     * Recalculates every supplier of the active company.
     *
     * @return int number of suppliers with a rating
     */
    public function recalculateAll(string $trigger = 'batch'): int
    {
        $rated = 0;

        Supplier::query()->orderBy('id')->each(function (Supplier $supplier) use ($trigger, &$rated): void {
            if ($this->recalculate($supplier, $trigger)['score'] !== null) {
                $rated++;
            }
        });

        return $rated;
    }

    public function tierFor(float $score, RatingSettings $settings): RatingTier
    {
        return RatingTier::fromScore($score, $settings->tier_a_threshold, $settings->tier_b_threshold, $settings->tier_c_threshold);
    }

    public function latest(Supplier $supplier): ?RatingSnapshot
    {
        return RatingSnapshot::query()->where('supplier_id', $supplier->id)->orderByDesc('calculated_at')->orderByDesc('id')->first();
    }

    /**
     * @return Collection<int, RatingSnapshot>
     */
    public function history(Supplier $supplier, int $limit = 60): Collection
    {
        return RatingSnapshot::query()->where('supplier_id', $supplier->id)->orderByDesc('calculated_at')->limit($limit)->get()->reverse()->values();
    }

    /**
     * @param  array<string, ?float>  $components
     */
    private function sameComponents(RatingSnapshot $snapshot, array $components): bool
    {
        $stored = ['otif' => $snapshot->otif_score, 'quality' => $snapshot->quality_score, 'price' => $snapshot->price_score, 'compliance' => $snapshot->compliance_score];

        foreach ($components as $key => $value) {
            if (($stored[$key] === null) !== ($value === null) || ($value !== null && abs((float) $stored[$key] - $value) > 0.004)) {
                return false;
            }
        }

        return true;
    }
}
