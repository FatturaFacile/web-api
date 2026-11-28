<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Outcome of an unclaimed-device reminder.
 */
enum ReminderStatus: string
{
    use ListsValues;

    case SENT = 'SENT';
    case FAILED = 'FAILED';
}
