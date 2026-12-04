<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum TierMode: string
{
    use HasValues;

    case PROGRESSIVE = 'PROGRESSIVE';
    case WHOLE_VOLUME = 'WHOLE_VOLUME';
}
