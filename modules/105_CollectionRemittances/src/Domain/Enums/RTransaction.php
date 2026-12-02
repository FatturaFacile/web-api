<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * SEPA R-transaction kind.
 */
enum RTransaction: string
{
    use HasValues;

    case REJECT = 'REJECT';
    case RETURN = 'RETURN';
    case REFUND = 'REFUND';
    case REVERSAL = 'REVERSAL';
    case REVOCATION = 'REVOCATION';
}
