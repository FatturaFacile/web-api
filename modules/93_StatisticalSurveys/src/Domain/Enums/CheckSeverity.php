<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Severity of a plausibility check result (OK is a passed check).
 */
enum CheckSeverity: string
{
    use HasValues;

    public const string LABEL_GROUP = 'SEVERITY';

    case ERROR = 'ERROR';
    case WARNING = 'WARNING';
    case OK = 'OK';
}
