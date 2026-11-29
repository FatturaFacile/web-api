<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Services;

/**
 * Decides which point of sale material (couvette counter displays, window displays, branded cases) a B2B optical order earns, and how far
 * the order is from the next one. A rule is earned when every threshold it sets (units, amount, distinct models) is reached.
 *
 * @phpstan-type PopRule array{id: string, code: string, display_type: string, min_quantity: int, min_amount: float|string|null, min_distinct_models: int|null, free_units: int, product_id?: string|null}
 */
final class PopDisplayEvaluator
{
    /**
     * @param  list<PopRule>  $rules
     * @return list<array{rule_id: string, code: string, display_type: string, free_units: int, earned: bool, progress: float, missing_quantity: int, missing_amount: float, missing_models: int}>
     */
    public function evaluate(array $rules, int $quantity, float $amount, int $distinctModels): array
    {
        $result = [];

        foreach ($rules as $rule) {
            $minAmount = $rule['min_amount'] === null ? null : (float) $rule['min_amount'];
            $minModels = $rule['min_distinct_models'];
            $ratios = [];

            if ($rule['min_quantity'] > 0) {
                $ratios[] = $quantity / $rule['min_quantity'];
            }

            if ($minAmount !== null && $minAmount > 0) {
                $ratios[] = $amount / $minAmount;
            }

            if ($minModels !== null && $minModels > 0) {
                $ratios[] = $distinctModels / $minModels;
            }

            $progress = $ratios === [] ? 1.0 : min(1.0, min($ratios));
            $result[] = [
                'rule_id' => (string) $rule['id'],
                'code' => (string) $rule['code'],
                'display_type' => (string) $rule['display_type'],
                'free_units' => (int) $rule['free_units'],
                'earned' => $progress >= 1.0,
                'progress' => round($progress, 4),
                'missing_quantity' => max(0, $rule['min_quantity'] - $quantity),
                'missing_amount' => $minAmount === null ? 0.0 : round(max(0.0, $minAmount - $amount), 2),
                'missing_models' => $minModels === null ? 0 : max(0, $minModels - $distinctModels),
            ];
        }

        usort($result, static fn (array $a, array $b): int => [$b['earned'], $b['progress']] <=> [$a['earned'], $a['progress']]);

        return $result;
    }
}
