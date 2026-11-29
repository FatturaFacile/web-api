<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Pricing model of a seasonal contract.
 */
enum ContractType: string
{
    use HasValues;

    case FIXED_ALL_INCLUSIVE = 'FIXED_ALL_INCLUSIVE';
    case BASE_PLUS_USAGE = 'BASE_PLUS_USAGE';
}
