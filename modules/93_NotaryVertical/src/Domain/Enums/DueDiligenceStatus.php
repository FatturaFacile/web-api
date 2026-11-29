<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * State of the customer due diligence (adeguata verifica).
 */
enum DueDiligenceStatus: string
{
    use HasValues;

    case PENDING = 'pending';
    case IN_PROGRESS = 'in_progress';
    case COMPLETED = 'completed';
    case ENHANCED_REQUIRED = 'enhanced_required';
}
