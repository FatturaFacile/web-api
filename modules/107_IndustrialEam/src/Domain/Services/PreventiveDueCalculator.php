<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Services;

use DateTimeImmutable;
use Modules\IndustrialEam\Domain\Enums\TriggerType;

/**
 * When a preventive plan is due: on the calendar date, when the running hours or the production strokes of the asset reach the next due value, or when the
 * latest IoT reading of the metric reaches the threshold. After a trigger the next due value moves one interval past the counter at that moment (never into the
 * past), so a late plan does not fire again and again.
 */
final class PreventiveDueCalculator
{
    public function isDue(
        TriggerType $trigger,
        ?DateTimeImmutable $nextDueDate,
        ?float $nextDueHours,
        ?int $nextDueStrokes,
        DateTimeImmutable $now,
        float $currentHours,
        int $currentStrokes,
        ?float $iotValue,
        ?float $iotThreshold,
    ): bool {
        return match ($trigger) {
            TriggerType::CalendarDays => $nextDueDate !== null && $nextDueDate->format('Y-m-d') <= $now->format('Y-m-d'),
            TriggerType::RunningHoursInterval => $nextDueHours !== null && $currentHours >= $nextDueHours,
            TriggerType::ProductionStrokesInterval => $nextDueStrokes !== null && $currentStrokes >= $nextDueStrokes,
            TriggerType::IotThreshold => $iotValue !== null && $iotThreshold !== null && $iotValue >= $iotThreshold,
        };
    }

    /**
     * First due values of a plan from its starting point (the counters of the asset when the plan is created or last triggered).
     *
     * @return array{next_due_date: string|null, next_due_hours: float|null, next_due_strokes: int|null}
     */
    public function nextDue(TriggerType $trigger, DateTimeImmutable $from, float $hours, int $strokes, ?int $intervalDays, ?float $intervalHours, ?int $intervalStrokes): array
    {
        return [
            'next_due_date' => $trigger === TriggerType::CalendarDays && $intervalDays !== null ? $from->modify('+'.$intervalDays.' days')->format('Y-m-d') : null,
            'next_due_hours' => $trigger === TriggerType::RunningHoursInterval && $intervalHours !== null ? round($hours + $intervalHours, 2) : null,
            'next_due_strokes' => $trigger === TriggerType::ProductionStrokesInterval && $intervalStrokes !== null ? $strokes + $intervalStrokes : null,
        ];
    }
}
