<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Severity of a structured warning.
 */
enum AlertSeverity: string
{
    use HasValues;

    case DANGER = 'danger';
    case WARNING = 'warning';
    case INFO = 'info';
}
