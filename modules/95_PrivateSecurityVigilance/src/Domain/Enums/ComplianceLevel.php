<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Overall compliance level of a guard.
 */
enum ComplianceLevel: string
{
    use HasValues;

    case COMPLIANT = 'compliant';
    case EXPIRING_SOON = 'expiring_soon';
    case BLOCKED = 'blocked';
}
