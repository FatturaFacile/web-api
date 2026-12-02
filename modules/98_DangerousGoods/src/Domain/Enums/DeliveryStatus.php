<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum DeliveryStatus: string
{
    use HasValues;

    case Queued = 'queued';
    case Sent = 'sent';
    case Delivered = 'delivered';
    case Bounced = 'bounced';
    case Failed = 'failed';
}
