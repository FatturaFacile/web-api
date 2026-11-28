<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Services;

use Modules\EyewearManufacturing\Domain\Enums\BagItemStatus;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;

/**
 * End of season reconciliation of an agent sample bag: counts the frames by position and values the ones that are not accounted for
 * (the amount invoiced to the agent or deducted from the commissions). Amounts are computed in cents.
 */
final class SampleBagReconciler
{
    /**
     * @param  list<array{status: string, unit_price: float|string}>  $items
     * @return array{counts: array<string, int>, returned: int, outlet: int, missing: int, missing_cents: int, sold: int, open: int}
     */
    public function summarize(array $items): array
    {
        $counts = array_fill_keys(BagItemStatus::values(), 0);
        $missingCents = 0;

        foreach ($items as $item) {
            $status = BagItemStatus::from((string) $item['status']);
            $counts[$status->value]++;

            if ($status === BagItemStatus::MISSING_UNACCOUNTED) {
                $missingCents += (int) round((float) $item['unit_price'] * 100);
            }
        }

        return [
            'counts' => $counts,
            'returned' => $counts[BagItemStatus::RETURNED_GOOD->value] + $counts[BagItemStatus::RETURNED_OUTLET_SECOND_CHOICE->value],
            'outlet' => $counts[BagItemStatus::RETURNED_OUTLET_SECOND_CHOICE->value],
            'missing' => $counts[BagItemStatus::MISSING_UNACCOUNTED->value],
            'missing_cents' => $missingCents,
            'sold' => $counts[BagItemStatus::SOLD_TO_OPTICIAN->value],
            'open' => $counts[BagItemStatus::IN_CONSIGNMENT->value],
        ];
    }

    /**
     * The position a frame may be moved to by the reconciliation: only a frame still in consignment, to any other position.
     *
     * @throws EyewearException bag_item_not_in_consignment
     */
    public function assertCanResolve(BagItemStatus $current, BagItemStatus $target): void
    {
        if ($current !== BagItemStatus::IN_CONSIGNMENT || $target === BagItemStatus::IN_CONSIGNMENT) {
            throw EyewearException::because('bag_item_not_in_consignment', ['status' => $current->value]);
        }
    }
}
