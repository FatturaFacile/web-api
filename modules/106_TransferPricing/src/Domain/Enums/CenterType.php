<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Kind of responsibility center: what the manager answers for.
 */
enum CenterType: string
{
    use HasValues;

    case COST = 'COST';
    case REVENUE = 'REVENUE';
    case PROFIT = 'PROFIT';
    case INVESTMENT = 'INVESTMENT';
}
