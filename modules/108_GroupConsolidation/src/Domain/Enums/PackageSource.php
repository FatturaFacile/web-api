<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * How a reporting package reached the module.
 */
enum PackageSource: string
{
    use ListsValues;

    case Internal = 'internal';
    case Csv = 'csv';
    case Xlsx = 'xlsx';
    case Json = 'json';

}
