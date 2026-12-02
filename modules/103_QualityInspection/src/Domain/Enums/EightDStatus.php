<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of an 8D / CAPA investigation.
 */
enum EightDStatus: string
{
    use HasValues;

    case OPEN = 'open';
    case IN_PROGRESS = 'in_progress';
    case CLOSED = 'closed';
    case CANCELLED = 'cancelled';
}
