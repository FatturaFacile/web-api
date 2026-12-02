<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Domain\Services;

use InvalidArgumentException;

/**
 * Pure evaluation of a condition monitoring reading: with direction "above" a value at or over the warning threshold is a warning and at or over the
 * critical threshold is critical; with direction "below" the comparison is reversed (values at or under the thresholds).
 */
final class ConditionEvaluator
{
    public const string Normal = 'normal';

    public const string Warning = 'warning';

    public const string Critical = 'critical';

    public function evaluate(float $value, string $direction, float $warningThreshold, float $criticalThreshold): string
    {
        return match ($direction) {
            'above' => match (true) {
                $value >= $criticalThreshold => self::Critical,
                $value >= $warningThreshold => self::Warning,
                default => self::Normal,
            },
            'below' => match (true) {
                $value <= $criticalThreshold => self::Critical,
                $value <= $warningThreshold => self::Warning,
                default => self::Normal,
            },
            default => throw new InvalidArgumentException("Unknown direction [{$direction}]."),
        };
    }

    /**
     * Whether the thresholds are coherent with the direction (warning is reached before critical).
     */
    public function thresholdsAreCoherent(string $direction, float $warningThreshold, float $criticalThreshold): bool
    {
        return $direction === 'above' ? $warningThreshold <= $criticalThreshold : $warningThreshold >= $criticalThreshold;
    }
}
