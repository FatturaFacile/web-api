<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use Modules\EquineVertical\Domain\Exceptions\EquineException;

/**
 * Invariant of the syndicate: the active shares of a horse total exactly 100.0000 %. Percentages are compared as integer ten-thousandths
 * so that 33.3333 + 33.3333 + 33.3334 is exact.
 */
final class OwnershipSharesPolicy
{
    public const int FULL = 1_000_000;

    public function toBasisUnits(string|int|float $percentage): int
    {
        return (int) round(((float) $percentage) * 10_000);
    }

    /**
     * @param  list<string|int|float>  $percentages
     *
     * @throws EquineException shares_must_total_100
     */
    public function assertTotals100(array $percentages): void
    {
        $units = array_map(fn (string|int|float $value): int => $this->toBasisUnits($value), $percentages);

        if ($units === [] || min($units) <= 0 || max($units) > self::FULL || array_sum($units) !== self::FULL) {
            throw EquineException::because('shares_must_total_100', ['total' => number_format(array_sum($units) / 10_000, 4, '.', '')]);
        }
    }
}
