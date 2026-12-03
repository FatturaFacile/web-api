<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Result of the D8 effectiveness verification.
 */
enum VerificationOutcome: string
{
    use HasValues;

    case PENDING = 'pending';
    case EFFECTIVE = 'effective';
    case NOT_EFFECTIVE = 'not_effective';
}
