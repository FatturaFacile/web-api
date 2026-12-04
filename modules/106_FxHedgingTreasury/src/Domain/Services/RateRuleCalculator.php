<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Effective annual rate (percent) of an intercompany rate rule: reference rate + spread (basis points), never below the optional floor.
 */
final class RateRuleCalculator
{
    /**
     * @param  array{reference_rate?: string|null, reference_rate_percent?: string|int|float|null, spread_bps?: int|string|null, floor_percent?: string|int|float|null}  $rule
     */
    public static function effective(array $rule): string
    {
        $reference = Dec::norm((string) ($rule['reference_rate_percent'] ?? '0'));
        $spread = Dec::div((string) ($rule['spread_bps'] ?? '0'), '100');
        $rate = Dec::add($reference, $spread);

        if (isset($rule['floor_percent']) && Dec::cmp((string) $rule['floor_percent'], $rate) > 0) {
            $rate = Dec::norm((string) $rule['floor_percent']);
        }

        return Dec::round($rate, 4);
    }
}
