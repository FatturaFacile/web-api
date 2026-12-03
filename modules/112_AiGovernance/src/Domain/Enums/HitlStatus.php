<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * Human review of an AI result that would change accounting, tax or HR data.
 */
enum HitlStatus: string
{
    use HasValues;

    case NOT_REQUIRED = 'not_required';
    case PENDING = 'pending';
    case APPROVED = 'approved';
    case REJECTED = 'rejected';
}
