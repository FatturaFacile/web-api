<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * State of a staged billing line.
 */
enum BillingLineStatus: string
{
    use HasValues;

    case PENDING = 'pending';
    case INVOICED = 'invoiced';
    case CANCELLED = 'cancelled';
}
