<?php

declare(strict_types=1);

namespace Modules\Inventory\Contracts;

use Modules\Inventory\DTOs\CarrierRate;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * Optional capability of a carrier driver: price a parcel before it is booked.
 */
interface QuotesCarrierRates
{
    /**
     * @return list<CarrierRate>
     */
    public function rates(ShippingCarrier $carrier, Shipment $shipment): array;
}
