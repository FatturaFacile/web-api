<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Level of a degree program: Italian laurea cycles, ITS Academy, AFAM, Swiss BSc/MSc and PhD.
 */
enum DegreeLevel: string
{
    use HasValues;

    private const string LABEL_GROUP = 'DEGREE_LEVEL';

    case Bachelor = 'bachelor';
    case Master = 'master';
    case SingleCycleMaster = 'single_cycle_master';
    case ItsAcademy = 'its_academy';
    case Afam = 'afam';
    case MasterPostgraduate = 'master_postgraduate';
    case Phd = 'phd';
}
