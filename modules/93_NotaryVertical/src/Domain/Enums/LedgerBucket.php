<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Purpose of the money held: tax advances, price escrow, accrued interest or professional fees.
 */
enum LedgerBucket: string
{
    use HasValues;

    case TAX_ADVANCE = 'tax_advance';
    case PRICE_ESCROW = 'price_escrow';
    case INTEREST = 'interest';
    case FEES = 'fees';
}
