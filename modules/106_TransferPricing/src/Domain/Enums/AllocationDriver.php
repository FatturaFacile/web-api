<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Certified objective key that spreads the shared cost over the recipients.
 */
enum AllocationDriver: string
{
    use HasValues;

    case IT_USERS = 'IT_USERS';
    case HEADCOUNT = 'HEADCOUNT';
    case REVENUE = 'REVENUE';
    case HOURS_LOGGED = 'HOURS_LOGGED';
    case CUSTOM_KEY = 'CUSTOM_KEY';
}
