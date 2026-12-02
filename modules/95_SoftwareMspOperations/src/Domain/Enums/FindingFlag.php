<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Result of the comparison of a distributor line with the billed customer subscriptions.
 */
enum FindingFlag: string
{
    use HasValues;

    case MATCHED = 'matched';
    case UNBILLED_CUSTOMER = 'unbilled_customer';
    case UNBILLED_SEATS = 'unbilled_seats';
    case OVER_BILLED = 'over_billed';
    case MARGIN_LEAK = 'margin_leak';
    case UNMAPPED = 'unmapped';
}
