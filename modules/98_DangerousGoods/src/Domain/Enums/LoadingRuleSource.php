<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum LoadingRuleSource: string
{
    use HasValues;

    case Adr752 = 'adr_7_5_2';
    case SuvaVkf = 'suva_vkf';
    case Dlgs8108 = 'dlgs_81_08';
}
