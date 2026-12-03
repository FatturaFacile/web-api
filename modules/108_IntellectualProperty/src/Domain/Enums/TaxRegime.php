<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum TaxRegime: string
{
    use HasValues;

    case CH_LAID_ART_24A_CANTONAL = 'CH_LAID_ART_24A_CANTONAL';
    case IT_DL_146_2021_SUPER_DEDUCTION_110 = 'IT_DL_146_2021_SUPER_DEDUCTION_110';
}
