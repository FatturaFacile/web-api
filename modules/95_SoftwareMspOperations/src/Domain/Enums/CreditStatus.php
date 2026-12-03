<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * State of a service credit computed at the end of a period.
 */
enum CreditStatus: string
{
    use HasValues;

    case COMPUTED = 'computed';
    case APPLIED = 'applied';
    case WAIVED = 'waived';
}
