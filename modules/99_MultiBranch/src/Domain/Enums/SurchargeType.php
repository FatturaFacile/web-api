<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Enums;

use Modules\MultiBranch\Domain\Enums\Concerns\HasValues;

enum SurchargeType: string
{
    use HasValues;

    case Fixed = 'Fixed';
    case Percentage = 'Percentage';
    case PerWeightTier = 'PerWeightTier';
}
