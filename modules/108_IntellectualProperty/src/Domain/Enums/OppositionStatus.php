<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum OppositionStatus: string
{
    use HasValues;

    case NONE = 'NONE';
    case PENDING_ACTIVE = 'PENDING_ACTIVE';
    case PENDING_DEFENSIVE = 'PENDING_DEFENSIVE';
    case RESOLVED = 'RESOLVED';
}
