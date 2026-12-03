<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum AwardRegime: string
{
    use HasValues;

    case IT_ART_64_CPI = 'IT_ART_64_CPI';
    case CH_ART_332_CO = 'CH_ART_332_CO';
    case CONTRACTUAL = 'CONTRACTUAL';
}
