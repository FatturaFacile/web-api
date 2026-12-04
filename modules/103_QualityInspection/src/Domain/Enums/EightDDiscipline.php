<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * The eight disciplines of an 8D report.
 */
enum EightDDiscipline: string
{
    use HasValues;

    case D1 = 'd1';
    case D2 = 'd2';
    case D3 = 'd3';
    case D4 = 'd4';
    case D5 = 'd5';
    case D6 = 'd6';
    case D7 = 'd7';
    case D8 = 'd8';
}
