<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Find My iPhone / iCloud / Google FRP lock state declared or verified at intake.
 */
enum FmiStatus: string
{
    use ListsValues;

    case ON = 'ON';
    case OFF = 'OFF';
    case UNKNOWN = 'UNKNOWN';
    case NOT_APPLICABLE = 'NOT_APPLICABLE';
}
