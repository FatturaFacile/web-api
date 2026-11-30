<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Kind of bookable room.
 */
enum RoomType: string
{
    use HasValues;

    case OPERATING_ROOM = 'operating_room';
    case RECOVERY_BED = 'recovery_bed';
}
