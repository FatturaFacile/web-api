<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Weight of a pre-run validation check.
 */
enum Severity: string
{
    use ListsValues;

    case Error = 'error';
    case Warning = 'warning';
    case Info = 'info';

}
