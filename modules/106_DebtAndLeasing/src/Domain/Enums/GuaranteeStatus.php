<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum GuaranteeStatus: string
{
    use HasValues;

    case ACTIVE = 'active';
    case EXPIRING_SOON = 'expiring_soon';
    case PENDING_RELEASE = 'pending_release';
    case RELEASED_RETURNED = 'released_returned';
    case CALLED_ESCUSSED = 'called_escussed';
}
