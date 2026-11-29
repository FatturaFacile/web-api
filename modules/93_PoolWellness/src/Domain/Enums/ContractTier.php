<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Service tier of a seasonal contract.
 */
enum ContractTier: string
{
    use HasValues;

    case BASIC = 'BASIC';
    case STANDARD = 'STANDARD';
    case PREMIUM = 'PREMIUM';
}
