<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Type of financing of the ESTV circular.
 */
enum FinancingCategory: string
{
    use HasValues;

    case Operational = 'operational';
    case RealEstate = 'real_estate';
}
