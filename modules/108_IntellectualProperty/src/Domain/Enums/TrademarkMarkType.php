<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum TrademarkMarkType: string
{
    use HasValues;

    case WORD = 'WORD';
    case FIGURATIVE = 'FIGURATIVE';
    case COMBINED = 'COMBINED';
    case THREE_D = '3D';
    case SOUND = 'SOUND';
}
