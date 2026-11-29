<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Electronic invoicing channel of a billable line.
 */
enum InvoiceChannel: string
{
    use HasValues;

    case FATTURAPA = 'FATTURAPA';
    case QR_BILL = 'QR_BILL';
}
