<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Live foal guarantee state (foal alive 48 hours after birth).
 */
enum LfgStatus: string
{
    use HasValues;

    case NOT_APPLICABLE = 'NOT_APPLICABLE';
    case PENDING = 'PENDING';
    case LIVE_FOAL_48H = 'LIVE_FOAL_48H';
    case FAILED = 'FAILED';
}
