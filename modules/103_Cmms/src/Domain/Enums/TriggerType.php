<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum TriggerType: string
{
    use HasValues;

    case Time = 'time';
    case Usage = 'usage';
    case Hybrid = 'hybrid';
}
