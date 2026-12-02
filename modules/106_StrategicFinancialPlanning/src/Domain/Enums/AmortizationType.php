<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Repayment profile of a debt or leasing facility.
 */
enum AmortizationType: string
{
    use HasValues;

    case FRENCH = 'french';
    case ITALIAN = 'italian';
    case BULLET = 'bullet';
}
