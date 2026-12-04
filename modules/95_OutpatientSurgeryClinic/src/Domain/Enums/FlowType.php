<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Regulatory exchange flow.
 */
enum FlowType: string
{
    use HasValues;

    case MEDIDATA = 'medidata';
    case SISTEMA_TS = 'sistema_ts';
    case SDO_ASA = 'sdo_asa';
}
