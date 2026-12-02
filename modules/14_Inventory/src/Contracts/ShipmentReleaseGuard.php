<?php

declare(strict_types=1);

namespace Modules\Inventory\Contracts;

use Modules\Inventory\Models\StockPickList;

/**
 * A rule that can stop the shipment of a completed pick list (the quality module blocks it while a pre-shipment inspection is open or
 * failed). Implementations throw an exception that explains why; the guards are asked before the shipment transaction starts.
 */
interface ShipmentReleaseGuard
{
    public function assertCanShip(StockPickList $list): void;
}
