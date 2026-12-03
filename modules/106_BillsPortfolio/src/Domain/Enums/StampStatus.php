<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * Compliance of the stamp duty declared on a bill against the statutory amount.
 */
enum StampStatus: string
{
    use HasValues;

    case REGOLARE = 'REGOLARE';
    case INSUFFICIENTE = 'INSUFFICIENTE';
    case NON_DOVUTO = 'NON_DOVUTO';
}
