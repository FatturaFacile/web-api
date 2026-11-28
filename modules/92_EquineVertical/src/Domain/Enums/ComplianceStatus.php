<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Status of a health / compliance deadline.
 */
enum ComplianceStatus: string
{
    use HasValues;

    case OK = 'OK';
    case DUE_SOON = 'DUE_SOON';
    case OVERDUE = 'OVERDUE';
    case MISSING = 'MISSING';
}
