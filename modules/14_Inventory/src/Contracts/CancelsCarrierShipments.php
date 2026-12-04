<?php

declare(strict_types=1);

namespace Modules\Inventory\Contracts;

use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * Optional capability of a carrier driver: void a booked shipment with the carrier.
 */
interface CancelsCarrierShipments
{
    public function cancel(ShippingCarrier $carrier, Shipment $shipment): void;
}
