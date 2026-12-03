<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Services;

use Modules\TransferPricing\Domain\Enums\CorridorStatus;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;

/**
 * Position of a profit level indicator against the OECD arm's length interquartile range (Q1 - median - Q3), and the true-up / true-down that brings a
 * tested party back to the median: the practice of the Italian tax authority (art. 110 para. 7 TUIR) and of the ESTV when the result is outside the range.
 * ROS, net cost plus and ROCE are percentages; the Berry ratio is a ratio (1.10 = 110%).
 */
final class CorridorEvaluator
{
    /**
     * @param  float  $bufferPct  width of the warning zone, in percent of the interquartile range, measured inwards from Q1 and Q3
     */
    public function status(float $value, float $q1, float $q3, float $bufferPct): CorridorStatus
    {
        if ($value < $q1) {
            return CorridorStatus::OUT_OF_RANGE_BELOW_Q1;
        }

        if ($value > $q3) {
            return CorridorStatus::OUT_OF_RANGE_ABOVE_Q3;
        }

        $buffer = ($q3 - $q1) * max(0.0, $bufferPct) / 100;

        return ($value - $q1 <= $buffer || $q3 - $value <= $buffer) ? CorridorStatus::WARNING_NEAR_BOUNDARY : CorridorStatus::WITHIN_IQR;
    }

    /**
     * The value of the indicator for the figures of the tested party.
     *
     * @return float|null null when the denominator is zero
     */
    public function indicator(ProfitLevelIndicator $indicator, int $markupCents, int $eligibleBaseCents, int $passThroughCents, int $capitalCents = 0): ?float
    {
        return match ($indicator) {
            ProfitLevelIndicator::NET_COST_PLUS => Cents::ratioPercent($markupCents, $eligibleBaseCents),
            ProfitLevelIndicator::ROS => Cents::ratioPercent($markupCents, $eligibleBaseCents + $passThroughCents + $markupCents),
            // Berry ratio = gross profit / operating expenses; the pass-through cost is the cost of sales of the service provider.
            ProfitLevelIndicator::BERRY_RATIO => $eligibleBaseCents === 0 ? null : round(($eligibleBaseCents + $markupCents) / $eligibleBaseCents, 4),
            ProfitLevelIndicator::ROCE => Cents::ratioPercent($markupCents, $capitalCents),
        };
    }

    /**
     * Mark-up (cents) that makes the indicator equal to the target.
     */
    public function markupForTarget(ProfitLevelIndicator $indicator, float $target, int $eligibleBaseCents, int $passThroughCents, int $capitalCents = 0): int
    {
        $markup = match ($indicator) {
            ProfitLevelIndicator::NET_COST_PLUS => $eligibleBaseCents * $target / 100,
            ProfitLevelIndicator::ROS => $target >= 100 ? 0.0 : ($eligibleBaseCents + $passThroughCents) * ($target / 100) / (1 - $target / 100),
            ProfitLevelIndicator::BERRY_RATIO => ($target - 1) * $eligibleBaseCents,
            ProfitLevelIndicator::ROCE => $capitalCents * $target / 100,
        };

        return (int) round($markup + ($markup <=> 0.0) * 1e-7);
    }

    /**
     * Year-end transfer pricing adjustment to the median: positive is a true-up (additional charge), negative a true-down (credit).
     *
     * @return array{target: float, required_markup_cents: int, adjustment_cents: int, direction: string}
     */
    public function adjustmentToMedian(ProfitLevelIndicator $indicator, float $median, int $recoveredMarkupCents, int $eligibleBaseCents, int $passThroughCents, int $capitalCents = 0): array
    {
        $required = $this->markupForTarget($indicator, $median, $eligibleBaseCents, $passThroughCents, $capitalCents);
        $adjustment = $required - $recoveredMarkupCents;

        return [
            'target' => $median,
            'required_markup_cents' => $required,
            'adjustment_cents' => $adjustment,
            'direction' => $adjustment > 0 ? 'TRUE_UP' : ($adjustment < 0 ? 'TRUE_DOWN' : 'NONE'),
        ];
    }
}
