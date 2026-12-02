<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum RegisterMovementType: string
{
    use HasValues;

    case Dispatch = 'dispatch';
    case Consumption = 'consumption';
    case Return = 'return';
    case ExpiryInvoice = 'expiry_invoice';
}
