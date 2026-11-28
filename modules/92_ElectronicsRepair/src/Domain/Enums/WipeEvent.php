<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Entry kinds of the credential audit trail.
 */
enum WipeEvent: string
{
    use ListsValues;

    case WIPED = 'WIPED';
    case VIEWED = 'VIEWED';
}
