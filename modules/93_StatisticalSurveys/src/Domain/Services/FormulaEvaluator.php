<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Services;

use Modules\StatisticalSurveys\Domain\ValueObjects\FieldDefinition;

/**
 * Evaluates the formula of a derived field on the declared (effective) values of the other fields: a signed sum, or a ratio times a factor (a zero
 * denominator gives zero).
 */
final class FormulaEvaluator
{
    /**
     * @param  array<string, float>  $values
     */
    public function evaluate(FieldDefinition $definition, array $values): float
    {
        $formula = $definition->formula;

        if ($formula === null) {
            return $values[$definition->field] ?? 0.0;
        }

        if ($formula['type'] === 'sum') {
            $sum = 0.0;

            foreach ($formula['terms'] as $field => $sign) {
                $sum += $sign * ($values[$field] ?? 0.0);
            }

            return $sum;
        }

        $denominator = $values[$formula['denominator']] ?? 0.0;

        return $denominator == 0.0 ? 0.0 : ($values[$formula['numerator']] ?? 0.0) / $denominator * $formula['factor'];
    }

    /**
     * Fields a derived field reads.
     *
     * @return list<string>
     */
    public function components(FieldDefinition $definition): array
    {
        $formula = $definition->formula;

        return match (true) {
            $formula === null => [],
            $formula['type'] === 'sum' => array_keys($formula['terms']),
            default => [$formula['numerator'], $formula['denominator']],
        };
    }
}
