<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Study plan rule group: Italian TAF A-F (D.M. 270/2004) or Swiss Core/Major/Minor/Elective.
 */
enum CourseCategory: string
{
    use HasValues;

    private const string LABEL_GROUP = 'CATEGORY';

    case TafA = 'TAF_A';
    case TafB = 'TAF_B';
    case TafC = 'TAF_C';
    case TafD = 'TAF_D';
    case TafE = 'TAF_E';
    case TafF = 'TAF_F';
    case Core = 'CORE';
    case Major = 'MAJOR';
    case Minor = 'MINOR';
    case Elective = 'ELECTIVE';
}
