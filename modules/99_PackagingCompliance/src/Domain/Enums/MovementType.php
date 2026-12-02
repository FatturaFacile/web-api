<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Movement of the returnable container ledger.
 */
enum MovementType: string
{
    use HasValues;

    case DeliveryOut = 'DELIVERY_OUT';
    case ReturnIn = 'RETURN_IN';
    case Adjustment = 'ADJUSTMENT';
    case BilledUnreturned = 'BILLED_UNRETURNED';

    /** @return list<string> the movements a user may record by hand */
    public static function manual(): array
    {
        return [self::DeliveryOut->value, self::ReturnIn->value, self::Adjustment->value];
    }
}
