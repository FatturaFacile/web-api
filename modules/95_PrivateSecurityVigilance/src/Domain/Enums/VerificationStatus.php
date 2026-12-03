<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Verification status of a regulatory document.
 */
enum VerificationStatus: string
{
    use HasValues;

    case VALID = 'valid';
    case EXPIRING_SOON = 'expiring_soon';
    case EXPIRED = 'expired';
    case SUSPENDED = 'suspended';
    case REVOKED = 'revoked';
}
