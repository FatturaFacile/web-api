<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Domain\Services;

use InvalidArgumentException;

/**
 * Pure evaluation of one inspected characteristic against its specification.
 *
 * - quantitative: fail when the value is outside [lsl, usl]; warning_near_limit when it is inside the band but within warning_margin_pct of the
 *   band width from either limit; pass otherwise. With both limits the band width is usl - lsl. With a single limit the reference width is the
 *   distance between the nominal value and that limit (or the absolute limit when no nominal is given).
 * - qualitative: the verdict pass/fail is taken as is.
 * - attribute: fail when the defect count is greater than the allowed maximum (no maximum means zero defects allowed), pass otherwise.
 */
final class ToleranceEvaluator
{
    public const string Pass = 'pass';

    public const string Warning = 'warning_near_limit';

    public const string Fail = 'fail';

    private const float Epsilon = 1.0E-9;

    public function evaluateQuantitative(float $measured, ?float $lsl, ?float $usl, float $warningMarginPct = 10.0, ?float $nominal = null): string
    {
        if ($lsl === null && $usl === null) {
            return self::Pass;
        }

        if (($lsl !== null && $measured < $lsl - self::Epsilon) || ($usl !== null && $measured > $usl + self::Epsilon)) {
            return self::Fail;
        }

        $margin = max(0.0, $warningMarginPct) / 100;

        if ($lsl !== null && $usl !== null) {
            $buffer = ($usl - $lsl) * $margin;

            return ($measured - $lsl < $buffer - self::Epsilon || $usl - $measured < $buffer - self::Epsilon) ? self::Warning : self::Pass;
        }

        $limit = $lsl ?? $usl;
        $reference = $nominal !== null ? abs($nominal - (float) $limit) : abs((float) $limit);
        $buffer = $reference * $margin;

        return abs($measured - (float) $limit) < $buffer - self::Epsilon ? self::Warning : self::Pass;
    }

    public function evaluateQualitative(string $verdict): string
    {
        return match ($verdict) {
            'pass' => self::Pass,
            'fail' => self::Fail,
            default => throw new InvalidArgumentException("Unknown qualitative verdict [{$verdict}]."),
        };
    }

    public function evaluateAttribute(int $defectCount, ?int $maxDefects): string
    {
        return $defectCount > ($maxDefects ?? 0) ? self::Fail : self::Pass;
    }

    /**
     * Dispatches on the inspection type; null when the value needed by that type is missing (the characteristic is not measured yet).
     *
     * @param  array{nominal?: string|float|null, lsl?: string|float|null, usl?: string|float|null, warning_margin_pct?: string|float|null, max_defects?: int|null}  $spec
     */
    public function evaluate(string $inspectionType, array $spec, string|float|null $measuredValue, ?int $defectCount, ?string $qualitativeResult): ?string
    {
        return match ($inspectionType) {
            'quantitative' => $measuredValue === null ? null : $this->evaluateQuantitative(
                (float) $measuredValue,
                $this->number($spec['lsl'] ?? null),
                $this->number($spec['usl'] ?? null),
                $this->number($spec['warning_margin_pct'] ?? null) ?? 10.0,
                $this->number($spec['nominal'] ?? null),
            ),
            'qualitative' => $qualitativeResult === null ? null : $this->evaluateQualitative($qualitativeResult),
            'attribute' => $defectCount === null ? null : $this->evaluateAttribute($defectCount, $spec['max_defects'] ?? null),
            default => throw new InvalidArgumentException("Unknown inspection type [{$inspectionType}]."),
        };
    }

    private function number(string|float|null $value): ?float
    {
        return $value === null || $value === '' ? null : (float) $value;
    }
}
