<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Enums;

/** Operation journaled on sensitive personal data (nLPD / OFDo art. 4). */
enum DataAccessAction: string
{
    case Read = 'Read';
    case Update = 'Update';
    case Delete = 'Delete';
    case Export = 'Export';
}
