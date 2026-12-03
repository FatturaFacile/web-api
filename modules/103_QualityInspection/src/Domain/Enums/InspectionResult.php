<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Outcome of an inspection; conditional_pass is an accepted deviation (concession).
 */
enum InspectionResult: string
{
    use HasValues;

    case PENDING = 'pending';
    case PASS = 'pass';
    case CONDITIONAL_PASS = 'conditional_pass';
    case FAIL = 'fail';
}
