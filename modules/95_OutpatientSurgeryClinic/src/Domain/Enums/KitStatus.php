<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Sterility state of an instrument kit.
 */
enum KitStatus: string
{
    use HasValues;

    case STERILE = 'sterile';
    case RESERVED = 'reserved';
    case IN_USE = 'in_use';
    case CONTAMINATED = 'contaminated';
    case IN_STERILIZATION = 'in_sterilization';
}
