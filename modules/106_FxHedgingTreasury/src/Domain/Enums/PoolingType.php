<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Cash pooling technique.
 */
enum PoolingType: string
{
    use HasValues;

    case PhysicalZeroBalancing = 'physical_zero_balancing';
    case TargetBalancing = 'target_balancing';
    case NotionalPooling = 'notional_pooling';
}
