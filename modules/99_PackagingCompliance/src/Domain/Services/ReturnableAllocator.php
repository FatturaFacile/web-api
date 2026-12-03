<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Services;

use Modules\PackagingCompliance\Domain\Enums\BillingStatus;
use Modules\PackagingCompliance\Domain\Support\Dec;

/**
 * First in, first out allocation of returned (or billed) containers to the open delivery batches of a partner: the oldest batch is settled first, so the due
 * dates of the newer deliveries stay accurate.
 */
final class ReturnableAllocator
{
    /**
     * @param  list<array{id: string, open: string}>  $batches  open delivery batches, oldest first
     * @return array{allocations: array<string, string>, remainder: string} the quantity allocated per batch id and what no batch could take
     */
    public function allocate(array $batches, string $quantity): array
    {
        $left = $quantity;
        $allocations = [];

        foreach ($batches as $batch) {
            if (! Dec::isPositive($left)) {
                break;
            }

            if (! Dec::isPositive($batch['open'])) {
                continue;
            }

            $taken = Dec::min($left, $batch['open']);
            $allocations[$batch['id']] = $taken;
            $left = Dec::sub($left, $taken);
        }

        return ['allocations' => $allocations, 'remainder' => $left];
    }

    /** Settlement status of a delivery batch from its quantities. */
    public function statusOf(string $delivered, string $returned, string $billed): BillingStatus
    {
        $open = Dec::sub(Dec::sub($delivered, $returned), $billed);

        if (Dec::isPositive($billed) && ! Dec::isPositive($open)) {
            return BillingStatus::OverdueBilled;
        }

        if (! Dec::isPositive($open)) {
            return BillingStatus::FullyReturned;
        }

        return Dec::isPositive($returned) ? BillingStatus::PartiallyReturned : BillingStatus::Open;
    }
}
