<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum TrackingMode: string
{
    use HasValues;

    case Serialized = 'serialized';
    case PoolQuantitative = 'pool_quantitative';
}
