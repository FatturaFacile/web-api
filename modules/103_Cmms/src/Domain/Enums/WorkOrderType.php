<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum WorkOrderType: string
{
    use HasValues;

    case Preventive = 'preventive';
    case Predictive = 'predictive';
    case Corrective = 'corrective';
}
