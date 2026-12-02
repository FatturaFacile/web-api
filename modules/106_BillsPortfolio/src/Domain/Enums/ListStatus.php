<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of a bank presentation list.
 */
enum ListStatus: string
{
    use HasValues;

    case BOZZA = 'BOZZA';
    case PRESENTATA = 'PRESENTATA';
    case ACCREDITATA = 'ACCREDITATA';
    case CHIUSA = 'CHIUSA';
}
