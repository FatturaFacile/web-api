<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * International mobility programme.
 */
enum MobilityProgramme: string
{
    use HasValues;

    private const string LABEL_GROUP = 'MOBILITY_PROGRAMME';

    case ErasmusPlus = 'ERASMUS_PLUS';
    case SempCh = 'SEMP_CH';
}
