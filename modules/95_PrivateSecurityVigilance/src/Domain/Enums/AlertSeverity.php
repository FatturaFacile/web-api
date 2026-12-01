<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Severity of an operational alert.
 */
enum AlertSeverity: string
{
    use HasValues;

    case CRITICAL = 'critical';
    case HIGH = 'high';
    case MEDIUM = 'medium';
}
