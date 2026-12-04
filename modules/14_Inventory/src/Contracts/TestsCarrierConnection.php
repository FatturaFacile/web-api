<?php

declare(strict_types=1);

namespace Modules\Inventory\Contracts;

use Modules\Inventory\Exceptions\CarrierException;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * Optional capability of a carrier driver: prove that the stored credentials are accepted by the carrier.
 */
interface TestsCarrierConnection
{
    /**
     * @throws CarrierException when the carrier rejects the credentials or cannot be reached
     */
    public function testConnection(ShippingCarrier $carrier): void;
}
