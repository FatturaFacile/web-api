<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\Cmms\Domain\Enums\TimeUnit;
use Modules\Cmms\Domain\Enums\TriggerType;

/**
 * When a preventive plan falls due. A calendar trigger is due from "next due date − advance notice"; a usage trigger once the meter reaches
 * "anchor reading + usage interval"; a hybrid trigger whichever comes first.
 */
final class PlanScheduler
{
    public function nextDueDate(CarbonImmutable $anchor, int $interval, TimeUnit $unit): CarbonImmutable
    {
        $interval = max(1, $interval);

        return match ($unit) {
            TimeUnit::Days => $anchor->addDays($interval),
            TimeUnit::Weeks => $anchor->addWeeks($interval),
            TimeUnit::Months => $anchor->addMonthsNoOverflow($interval),
            TimeUnit::Years => $anchor->addYearsNoOverflow($interval),
        };
    }

    public function nextDueReading(float $anchorReading, float $usageInterval): float
    {
        return round($anchorReading + max(0.0, $usageInterval), 3);
    }

    /**
     * @return array{due: bool, reason: string|null, overdue: bool}
     */
    public function evaluate(TriggerType $trigger, ?CarbonImmutable $nextDueDate, ?float $nextDueReading, float $currentReading, CarbonImmutable $today, int $advanceNoticeDays, int $toleranceDays): array
    {
        $timeDue = false;
        $usageDue = false;
        $overdue = false;

        if ($trigger !== TriggerType::Usage && $nextDueDate !== null) {
            $timeDue = $today->greaterThanOrEqualTo($nextDueDate->subDays(max(0, $advanceNoticeDays))->startOfDay());
            $overdue = $today->greaterThan($nextDueDate->addDays(max(0, $toleranceDays))->startOfDay());
        }

        if ($trigger !== TriggerType::Time && $nextDueReading !== null) {
            $usageDue = $currentReading >= $nextDueReading;
            $overdue = $overdue || $usageDue;
        }

        $reason = match (true) {
            $timeDue && $usageDue => 'time_and_usage',
            $timeDue => 'time',
            $usageDue => 'usage',
            default => null,
        };

        return ['due' => $reason !== null, 'reason' => $reason, 'overdue' => $overdue];
    }
}
