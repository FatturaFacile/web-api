<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Food chain destination of a horse: DPA (destined for food production) or NON_DPA (excluded from human consumption, irreversible).
 */
enum FoodChainStatus: string
{
    use HasValues;

    case DPA = 'DPA';
    case NON_DPA = 'NON_DPA';
}
