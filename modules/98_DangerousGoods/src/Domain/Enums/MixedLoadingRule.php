<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum MixedLoadingRule: string
{
    use HasValues;

    case Allowed = 'allowed';
    case Prohibited = 'prohibited';
    case ConditionalSegregation = 'conditional_segregation';
}
