<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum OperationalStatus: string
{
    use HasValues;

    case Active = 'active';
    case InMaintenance = 'in_maintenance';
    case Standby = 'standby';
    case Decommissioned = 'decommissioned';
}
