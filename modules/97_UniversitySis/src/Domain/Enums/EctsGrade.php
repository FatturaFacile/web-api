<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * ECTS relative grade used by the host institution transcript of records.
 */
enum EctsGrade: string
{
    use HasValues;

    private const string LABEL_GROUP = 'ECTS_GRADE';

    case A = 'A';
    case B = 'B';
    case C = 'C';
    case D = 'D';
    case E = 'E';
    case F = 'F';
}
