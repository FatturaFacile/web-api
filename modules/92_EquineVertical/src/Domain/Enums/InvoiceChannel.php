<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Electronic invoicing channel of an issued invoice.
 */
enum InvoiceChannel: string
{
    use HasValues;

    case FATTURAPA = 'FATTURAPA';
    case QR_BILL = 'QR_BILL';
}
