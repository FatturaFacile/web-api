<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Enums;

enum ResolutionAction: string
{
    case Pending = 'Pending';
    case Merge = 'Merge';
    case KeepBoth = 'KeepBoth';
    case Discard = 'Discard';
}
