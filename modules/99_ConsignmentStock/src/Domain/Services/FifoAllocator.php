<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Services;

use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Domain\ValueObjects\LotBalance;

/**
 * Allocates a consumed quantity strictly FIFO against the oldest open lot positions of one product (the lots are tied to the original delivery notes, so every
 * allocation keeps the DDT number and date that the invoice line must cite). Ties on the delivery date keep the order of the given lots.
 */
final class FifoAllocator
{
    private const float EPSILON = 0.00005;

    /**
     * @param  list<LotBalance>  $lots  open lots of ONE product
     * @return list<Allocation>
     */
    public function allocate(array $lots, float $quantity): array
    {
        if ($quantity <= 0.0) {
            throw ConsignmentRuleViolation::because('QUANTITY_POSITIVE');
        }

        $available = array_sum(array_map(static fn (LotBalance $lot): float => $lot->remainingQty, $lots));

        if ($quantity - $available > self::EPSILON) {
            throw ConsignmentRuleViolation::because('INSUFFICIENT_OPEN_QUANTITY', ['requested' => $quantity, 'available' => round($available, 4)]);
        }

        // The original position breaks the ties of the delivery date explicitly.
        $indexed = [];

        foreach (array_values($lots) as $position => $lot) {
            $indexed[] = [$position, $lot];
        }

        usort($indexed, static fn (array $a, array $b): int => [$a[1]->deliveryDate, $a[0]] <=> [$b[1]->deliveryDate, $b[0]]);

        $left = $quantity;
        $allocations = [];

        foreach ($indexed as [, $lot]) {
            if ($left <= self::EPSILON) {
                break;
            }

            $take = round(min($left, $lot->remainingQty), 4);

            if ($take <= 0.0) {
                continue;
            }

            $allocations[] = new Allocation($lot->lotId, $lot->productId, $take, $lot->unitPrice, $lot->taxRate, $lot->ddtNumber, $lot->ddtDate, $lot->batchOrSerialNumber);
            $left = round($left - $take, 4);
        }

        return $allocations;
    }
}
