<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Where the opening balance sheet of a plan comes from.
 */
enum OpeningSource: string
{
    use HasValues;

    case LEDGER = 'ledger';
    case MANUAL = 'manual';
}
