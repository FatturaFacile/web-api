<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * State of the mirrored invoice pair of a run.
 */
enum InvoiceLinkStatus: string
{
    use HasValues;

    case PENDING = 'PENDING';
    case ISSUED = 'ISSUED';
    case FAILED = 'FAILED';
    case CREDITED = 'CREDITED';
}
