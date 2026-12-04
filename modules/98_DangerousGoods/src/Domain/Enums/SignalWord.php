<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum SignalWord: string
{
    use HasValues;

    case Danger = 'danger';
    case Warning = 'warning';
    case None = 'none';
}
