<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Outcome of one campaign dispatch.
 */
enum DispatchStatus: string
{
    use HasValues;

    case PENDING = 'pending';
    case SENT = 'sent';
    case FAILED = 'failed';
    case SKIPPED = 'skipped';
}
