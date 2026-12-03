<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * What a tariff rate multiplies: the weight (kg) or the number of units.
 */
enum TariffBasis: string
{
    use HasValues;

    case Weight = 'WEIGHT';
    case Unit = 'UNIT';
}
