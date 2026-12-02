<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum SdsStatus: string
{
    use HasValues;

    case Draft = 'draft';
    case Active = 'active';
    case Superseded = 'superseded';
}
