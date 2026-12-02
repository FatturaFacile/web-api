<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Kind of a quantity change of a cloud subscription.
 */
enum SeatEventType: string
{
    use HasValues;

    case INITIAL = 'initial';
    case UPGRADE = 'upgrade';
    case DOWNGRADE = 'downgrade';
}
