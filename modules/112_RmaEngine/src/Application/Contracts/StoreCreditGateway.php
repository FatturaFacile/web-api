<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Gift card and loyalty port (Mod 088): issues or tops up the store credit balance of the customer.
 */
interface StoreCreditGateway
{
    public function credit(RmaAuthorization $rma, string $amount): GatewayResult;
}
