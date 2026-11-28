<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Moment of a diagnostic checklist.
 */
enum ChecklistPhase: string
{
    use ListsValues;

    case INTAKE = 'intake';
    case POST_REPAIR = 'post_repair';
}
