<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Outcome of one functional test point.
 */
enum CheckResult: string
{
    use ListsValues;

    case OK = 'ok';
    case FAIL = 'fail';
    case NA = 'na';
}
