<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\ValueObjects;

use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\Enums\VendorRatingTier;

/**
 * Weighting and threshold profile of the vendor rating of a company: the weight of every KPI (they add up to 100), the
 * lower bounds of tiers A, B and C and the length of the rolling window in months.
 */
final readonly class RatingProfile
{
    public const string DefaultThresholdA = '85.00';

    public const string DefaultThresholdB = '70.00';

    public const string DefaultThresholdC = '50.00';

    public const int DefaultWindowMonths = 12;

    /**
     * @var array<string, string> Default weights by KPI value.
     */
    public const array DefaultWeights = ['delivery' => '40.00', 'quality' => '30.00', 'price' => '15.00', 'compliance' => '15.00'];

    /**
     * @param  array<string, string>  $weights  weight by KPI value, percent
     */
    public function __construct(
        public array $weights,
        public string $thresholdA,
        public string $thresholdB,
        public string $thresholdC,
        public int $windowMonths,
    ) {}

    public static function defaults(): self
    {
        return new self(self::DefaultWeights, self::DefaultThresholdA, self::DefaultThresholdB, self::DefaultThresholdC, self::DefaultWindowMonths);
    }

    public function weight(VendorRatingKpi $kpi): string
    {
        return $this->weights[$kpi->value] ?? '0.00';
    }

    /**
     * Tier of a score: A from threshold A, B from threshold B, C from threshold C, BLOCKED below.
     */
    public function tierFor(Score $score): VendorRatingTier
    {
        return match (true) {
            $score->atLeast($this->thresholdA) => VendorRatingTier::A,
            $score->atLeast($this->thresholdB) => VendorRatingTier::B,
            $score->atLeast($this->thresholdC) => VendorRatingTier::C,
            default => VendorRatingTier::Blocked,
        };
    }

    /**
     * Checks a profile and returns the error codes (translation keys under vendor_rating.errors): every weight between 0
     * and 100 and a total of exactly 100, thresholds strictly descending within 0..100, window 1 to 60 months.
     *
     * @param  array<string, string>  $weights
     * @return list<string>
     */
    public static function violations(array $weights, string $thresholdA, string $thresholdB, string $thresholdC, int $windowMonths): array
    {
        $errors = [];
        $total = '0';

        foreach (VendorRatingKpi::cases() as $kpi) {
            $weight = $weights[$kpi->value] ?? '0';

            if (Decimal::cmp($weight, '0', 2) < 0 || Decimal::cmp($weight, '100', 2) > 0) {
                $errors[] = 'weight_out_of_range';
            }

            $total = Decimal::add($total, $weight, 2);
        }

        if (Decimal::cmp($total, '100', 2) !== 0) {
            $errors[] = 'weights_must_sum_to_100';
        }

        $ordered = Decimal::cmp($thresholdC, '0', 2) > 0
            && Decimal::cmp($thresholdB, $thresholdC, 2) > 0
            && Decimal::cmp($thresholdA, $thresholdB, 2) > 0
            && Decimal::cmp($thresholdA, '100', 2) <= 0;

        if (! $ordered) {
            $errors[] = 'thresholds_must_descend';
        }

        if ($windowMonths < 1 || $windowMonths > 60) {
            $errors[] = 'window_out_of_range';
        }

        return array_values(array_unique($errors));
    }

    /**
     * @return array{weights: array<string, string>, thresholds: array{a: string, b: string, c: string}, window_months: int}
     */
    public function toArray(): array
    {
        return [
            'weights' => $this->weights,
            'thresholds' => ['a' => $this->thresholdA, 'b' => $this->thresholdB, 'c' => $this->thresholdC],
            'window_months' => $this->windowMonths,
        ];
    }
}
