<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Lifecycle of a defective part returned to its supplier.
 */
enum RmaStatus: string
{
    use ListsValues;

    case OPEN = 'OPEN';
    case SHIPPED = 'SHIPPED';
    case CREDITED = 'CREDITED';
    case REJECTED = 'REJECTED';
}
