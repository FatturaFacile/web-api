<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Services;

use InvalidArgumentException;

class GradingScaleService
{
    private const array A_LEVEL_MAP = [
        'A*' => 100.0,
        'A' => 90.0,
        'B' => 80.0,
        'C' => 70.0,
        'D' => 60.0,
        'E' => 50.0,
        'U' => 0.0,
    ];

    /**
     * Parse and validate a raw grade value into a normalized numeric score.
     */
    public function normalizeScore(string $gradingSystem, string $rawValue): float
    {
        $trimmed = strtoupper(trim($rawValue));

        return match ($gradingSystem) {
            'it_decimal' => $this->parseRange($trimmed, 1.0, 10.0),
            'ch_half_point' => $this->parseSwissHalfPoint($trimmed),
            'ib_diploma' => $this->parseIntegerRange($trimmed, 1, 7),
            'a_level' => self::A_LEVEL_MAP[$trimmed] ?? throw new InvalidArgumentException("Invalid A-Level grade: {$rawValue}"),
            default => throw new InvalidArgumentException("Unsupported grading system: {$gradingSystem}"),
        };
    }

    /**
     * Compute weighted average from grade items [['numeric_score' => float, 'weight' => float]].
     *
     * @param  array<int, array{numeric_score: float, weight: float}>  $grades
     */
    public function calculateWeightedAverage(array $grades): float
    {
        $weightedSum = 0.0;
        $totalWeight = 0.0;

        foreach ($grades as $grade) {
            $weight = max(0.0, (float) $grade['weight']);
            $weightedSum += ((float) $grade['numeric_score']) * $weight;
            $totalWeight += $weight;
        }

        if ($totalWeight <= 0.0) {
            return 0.0;
        }

        return round($weightedSum / $totalWeight, 2);
    }

    private function parseRange(string $value, float $min, float $max): float
    {
        if (! is_numeric($value)) {
            throw new InvalidArgumentException("Grade must be numeric: {$value}");
        }

        $num = (float) $value;
        if ($num < $min || $num > $max) {
            throw new InvalidArgumentException("Grade {$num} out of range [{$min}, {$max}]");
        }

        return round($num, 2);
    }

    private function parseSwissHalfPoint(string $value): float
    {
        $num = $this->parseRange($value, 1.0, 6.0);
        $doubled = $num * 2.0;

        if (abs($doubled - round($doubled)) > 0.001) {
            throw new InvalidArgumentException("Swiss grade must be in 0.5 increments: {$value}");
        }

        return $num;
    }

    private function parseIntegerRange(string $value, int $min, int $max): float
    {
        if (! ctype_digit($value)) {
            throw new InvalidArgumentException("IB grade must be an integer: {$value}");
        }

        $num = (int) $value;
        if ($num < $min || $num > $max) {
            throw new InvalidArgumentException("IB grade {$num} out of range [{$min}, {$max}]");
        }

        return (float) $num;
    }
}
