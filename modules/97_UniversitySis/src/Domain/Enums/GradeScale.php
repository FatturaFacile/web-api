<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Grading scale: Italian 18-30L with a 110 degree scale, or Swiss 1.0-6.0 with 4.0 as pass mark.
 */
enum GradeScale: string
{
    use HasValues;

    private const string LABEL_GROUP = 'GRADE_SCALE';

    case It30110 = 'IT_30_110';
    case Ch16 = 'CH_1_6';
}
