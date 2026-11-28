<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Where a medication lot is kept.
 */
enum LotLocation: string
{
    use HasValues;

    case CLINIC = 'CLINIC';
    case VAN = 'VAN';
}
