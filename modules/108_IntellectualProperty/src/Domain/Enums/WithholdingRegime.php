<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum WithholdingRegime: string
{
    use HasValues;

    case NONE = 'NONE';
    case CDI_CH_IT_5_PERCENT = 'CDI_CH_IT_5_PERCENT';
    case EU_INTEREST_ROYALTIES_DIRECTIVE = 'EU_INTEREST_ROYALTIES_DIRECTIVE';
    case CUSTOM = 'CUSTOM';
}
