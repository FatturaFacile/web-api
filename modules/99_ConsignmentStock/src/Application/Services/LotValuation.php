<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Services;

use App\Models\Product;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/**
 * Value of the goods of a lot position: own goods at the customer at cost (the fiscal inventory value, OIC 13 / CO Art. 960), the goods of a supplier at our
 * premises at the agreed price (the insurance value). A product without a cost price falls back to the agreed price.
 */
final class LotValuation
{
    public function unitValue(ConsignmentStockLotPosition $lot, ?Product $product, Direction $direction): float
    {
        if ($direction->isOutbound()) {
            $cost = (float) ($product?->cost_price ?? 0);

            return $cost > 0.0 ? $cost : $lot->agreed_unit_price_at_delivery;
        }

        return $lot->agreed_unit_price_at_delivery;
    }

    public function value(ConsignmentStockLotPosition $lot, ?Product $product, Direction $direction): float
    {
        return round($lot->remaining_open_qty_at_partner * $this->unitValue($lot, $product, $direction), 2);
    }
}
