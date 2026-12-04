<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum PickupStatus: string
{
    use HasValues;

    case Pending = 'pending';
    case ScheduledOnRoute = 'scheduled_on_route';
    case Completed = 'completed';
    case Cancelled = 'cancelled';

    public function isOpen(): bool
    {
        return $this === self::Pending || $this === self::ScheduledOnRoute;
    }
}
