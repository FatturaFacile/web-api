<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum DispatchChannel: string
{
    use HasValues;

    case Email = 'email';
    case Pec = 'pec';
}
