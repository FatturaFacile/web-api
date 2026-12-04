<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Kind of valued stock item.
 */
enum WipItemType: string
{
    use HasValues;

    case WIP_SEMILAVORATO = 'WIP_SEMILAVORATO';
    case FINISHED_GOOD = 'FINISHED_GOOD';
}
