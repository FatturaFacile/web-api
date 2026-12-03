<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Enums;

/**
 * Life cycle of an item schedule: drafted, validated against the time fences and the RCCP, then released to MRP.
 */
enum MpsScheduleStatus: string
{
    case Draft = 'Draft';
    case Validated = 'Validated';
    case ReleasedToMrp = 'ReleasedToMrp';

}
