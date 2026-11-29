<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Billing state of a consumable line.
 */
enum BillingStatus: string
{
    use HasValues;

    case INCLUDED = 'INCLUDED';
    case PENDING_INVOICE = 'PENDING_INVOICE';
    case INVOICED = 'INVOICED';
}
