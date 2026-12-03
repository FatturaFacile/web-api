<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum DossierStatus: string
{
    use HasValues;

    case NOT_STARTED = 'NOT_STARTED';
    case IN_PROGRESS = 'IN_PROGRESS';
    case READY_FOR_TIMESTAMP = 'READY_FOR_TIMESTAMP';
    case TIMESTAMPED_ARCHIVED = 'TIMESTAMPED_ARCHIVED';
}
