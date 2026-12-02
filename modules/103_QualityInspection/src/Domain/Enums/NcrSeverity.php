<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Severity of a non-conformance.
 */
enum NcrSeverity: string
{
    use HasValues;

    case MINOR = 'minor';
    case MAJOR = 'major';
    case CRITICAL = 'critical';
}
