<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum StockHealth: string
{
    use HasValues;

    case Ok = 'ok';
    case Low = 'low';
    case Critical = 'critical';
}
