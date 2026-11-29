<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * State of a checklist item.
 */
enum ChecklistStatus: string
{
    use HasValues;

    case PENDING = 'pending';
    case RECEIVED = 'received';
    case VERIFIED = 'verified';
    case NOT_APPLICABLE = 'not_applicable';
}
