<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum JurisdictionOffice: string
{
    use HasValues;

    case IPI_CH = 'IPI_CH';
    case UIBM_IT = 'UIBM_IT';
    case EPO = 'EPO';
    case EUIPO = 'EUIPO';
    case WIPO_PCT = 'WIPO_PCT';
    case WIPO_MADRID = 'WIPO_MADRID';
    case USPTO = 'USPTO';
    case CNIPA = 'CNIPA';
    case OTHER = 'OTHER';
}
