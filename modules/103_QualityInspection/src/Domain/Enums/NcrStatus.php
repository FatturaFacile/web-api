<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a non-conformance report.
 */
enum NcrStatus: string
{
    use HasValues;

    case OPEN = 'open';
    case DISPOSITIONED = 'dispositioned';
    case CLOSED = 'closed';
    case CANCELLED = 'cancelled';
}
