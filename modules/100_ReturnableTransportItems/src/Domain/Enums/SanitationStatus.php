<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum SanitationStatus: string
{
    use HasValues;

    case Scheduled = 'scheduled';
    case InProgress = 'in_progress';
    case Passed = 'passed';
    case FailedQuarantined = 'failed_quarantined';
}
