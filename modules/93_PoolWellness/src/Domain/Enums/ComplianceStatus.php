<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Result of the normative evaluation.
 */
enum ComplianceStatus: string
{
    use HasValues;

    case COMPLIANT = 'COMPLIANT';
    case WARNING = 'WARNING';
    case NON_COMPLIANT_CRITICAL = 'NON_COMPLIANT_CRITICAL';
}
