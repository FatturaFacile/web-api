<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum CriticalityClass: string
{
    use HasValues;

    case A = 'A_CriticalBottleneck';
    case B = 'B_Important';
    case C = 'C_Standard';
}
