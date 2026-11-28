<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use DateTimeImmutable;
use Modules\EquineVertical\Domain\Enums\FarrierServiceType;

/**
 * The cyclic farrier visit: next date = performed date + interval (5 or 6 weeks by default).
 */
final class FarrierCycleCalculator
{
    public function defaultWeeks(FarrierServiceType $type): int
    {
        return (int) config('equine_vertical.farrier.intervals.'.$type->value, config('equine_vertical.farrier.default_interval_weeks'));
    }

    public function nextDue(DateTimeImmutable $performedOn, int $weeks): DateTimeImmutable
    {
        return $performedOn->modify('+'.$weeks.' weeks');
    }
}
