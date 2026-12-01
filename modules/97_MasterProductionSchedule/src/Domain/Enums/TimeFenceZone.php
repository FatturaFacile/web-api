<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Enums;

/**
 * Planning zone of a bucket, counted from the anchor date: only firm orders and management overrides inside the Frozen zone, warnings in the Slushy zone, statistical forecast plus firm orders in the Liquid zone.
 */
enum TimeFenceZone: string
{
    case Frozen = 'Frozen';
    case Slushy = 'Slushy';
    case Liquid = 'Liquid';

}
