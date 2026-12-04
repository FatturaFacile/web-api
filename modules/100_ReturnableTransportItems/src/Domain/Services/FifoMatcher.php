<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Services;

/**
 * Matches a return of a pool item against the open outbound movements of the counterparty, oldest first (FIFO). The list of open lots must already be sorted
 * by date, oldest first; the matcher never reorders it, so the caller owns the tie-break. Quantities are kept at three decimals.
 */
final class FifoMatcher
{
    /**
     * @param  list<array{id: string, remaining: float}>  $openLots  oldest first
     * @return array{allocations: list<array{movement_id: string, quantity: float}>, unmatched: float}
     */
    public function match(array $openLots, float $quantity): array
    {
        $left = round($quantity, 3);
        $allocations = [];

        foreach ($openLots as $lot) {
            if ($left <= 0.0) {
                break;
            }

            $available = round($lot['remaining'], 3);

            if ($available <= 0.0) {
                continue;
            }

            $take = round(min($available, $left), 3);
            $allocations[] = ['movement_id' => $lot['id'], 'quantity' => $take];
            $left = round($left - $take, 3);
        }

        return ['allocations' => $allocations, 'unmatched' => max(0.0, $left)];
    }
}
