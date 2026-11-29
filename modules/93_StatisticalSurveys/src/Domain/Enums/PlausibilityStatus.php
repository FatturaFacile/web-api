<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Outcome of the cross checks of a declaration run.
 */
enum PlausibilityStatus: string
{
    use HasValues;

    public const string LABEL_GROUP = 'PLAUSIBILITY_STATUS';

    case PASSED = 'PASSED';
    case WARNINGS = 'WARNINGS';
    case FAILED = 'FAILED';
}
