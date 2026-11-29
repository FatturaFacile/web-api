<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of a statistical survey obligation.
 */
enum ObligationStatus: string
{
    use HasValues;

    public const string LABEL_GROUP = 'STATUS';

    case PENDING = 'PENDING';
    case DRAFT_COMPILED = 'DRAFT_COMPILED';
    case PLAUSIBILITY_WARNING = 'PLAUSIBILITY_WARNING';
    case VALIDATED = 'VALIDATED';
    case SUBMITTED = 'SUBMITTED';
    case ACKNOWLEDGED = 'ACKNOWLEDGED';

    /**
     * A submitted or acknowledged obligation is frozen: its declaration runs can no longer change.
     */
    public function isFrozen(): bool
    {
        return $this === self::SUBMITTED || $this === self::ACKNOWLEDGED;
    }
}
