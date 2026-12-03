<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum IpStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case FILED = 'FILED';
    case PUBLISHED = 'PUBLISHED';
    case GRANTED_REGISTERED = 'GRANTED_REGISTERED';
    case OPPOSED = 'OPPOSED';
    case LAPSED_EXPIRED = 'LAPSED_EXPIRED';
    case ABANDONED = 'ABANDONED';
}
