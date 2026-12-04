<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

/**
 * Charge: deposit collected at the shipment. Refund: returned with the containers. Forfeit: kept because the containers were declared lost.
 */
enum DepositEntryType: string
{
    use HasValues;

    case Charge = 'charge';
    case Refund = 'refund';
    case Forfeit = 'forfeit';
}
