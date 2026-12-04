<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Services;

use DateTimeInterface;
use Modules\DockScheduling\Domain\Enums\LiabilityClassification;

/**
 * Dwell time and demurrage classification of a truck (Art. 6-bis D.Lgs. 286/2005: 90 minutes of free loading / unloading time, configurable per tenant).
 *
 *  - total dwell: gate arrival to gate exit (to `now` while the truck is still in the yard);
 *  - waiting before the dock: gate arrival to the call to the dock;
 *  - active operation: start to completion of the loading / unloading;
 *  - the minutes a carrier arrives before its slot are not the facility's: they are deducted before the grace period is applied;
 *  - a carrier arriving later than the tolerance after the start of its slot is out of window and the delay is excluded from any claim.
 */
final class DwellComplianceCalculator
{
    /**
     * @return array{carrier_delay_minutes: int, is_carrier_out_of_window: bool, total_yard_dwell_minutes: int, waiting_before_dock_minutes: int, active_operation_minutes: int, grace_period_minutes: int, excess_dwell_minutes: int, liability_classification: string}
     */
    public function calculate(
        ?DateTimeInterface $scheduledStart,
        ?DateTimeInterface $arrival,
        ?DateTimeInterface $calledToDock,
        ?DateTimeInterface $operationsStarted,
        ?DateTimeInterface $operationsCompleted,
        ?DateTimeInterface $exit,
        int $gracePeriodMinutes,
        int $lateToleranceMinutes,
        bool $forceMajeure,
        DateTimeInterface $now,
    ): array {
        if ($arrival === null) {
            return [
                'carrier_delay_minutes' => 0,
                'is_carrier_out_of_window' => false,
                'total_yard_dwell_minutes' => 0,
                'waiting_before_dock_minutes' => 0,
                'active_operation_minutes' => 0,
                'grace_period_minutes' => $gracePeriodMinutes,
                'excess_dwell_minutes' => 0,
                'liability_classification' => $forceMajeure ? LiabilityClassification::ForceMajeure->value : LiabilityClassification::WithinGracePeriod->value,
            ];
        }

        $delay = $scheduledStart !== null ? max(0, $this->minutes($scheduledStart, $arrival)) : 0;
        $early = $scheduledStart !== null ? max(0, $this->minutes($arrival, $scheduledStart)) : 0;
        $outOfWindow = $delay > $lateToleranceMinutes;

        $end = $exit ?? $now;
        $total = max(0, $this->minutes($arrival, $end));
        $waiting = max(0, $this->minutes($arrival, $calledToDock ?? $end));
        $active = $operationsStarted !== null ? max(0, $this->minutes($operationsStarted, $operationsCompleted ?? $end)) : 0;
        $excess = max(0, $total - $early - $gracePeriodMinutes);

        $classification = match (true) {
            $forceMajeure => LiabilityClassification::ForceMajeure,
            $outOfWindow => LiabilityClassification::CarrierLateArrivalExcluded,
            $excess > 0 => LiabilityClassification::FacilityDelayDemurrageRisk,
            default => LiabilityClassification::WithinGracePeriod,
        };

        return [
            'carrier_delay_minutes' => $delay,
            'is_carrier_out_of_window' => $outOfWindow,
            'total_yard_dwell_minutes' => $total,
            'waiting_before_dock_minutes' => $waiting,
            'active_operation_minutes' => $active,
            'grace_period_minutes' => $gracePeriodMinutes,
            'excess_dwell_minutes' => $excess,
            'liability_classification' => $classification->value,
        ];
    }

    /**
     * Whole minutes from `$from` to `$to` (negative when `$to` is earlier).
     */
    private function minutes(DateTimeInterface $from, DateTimeInterface $to): int
    {
        return intdiv($to->getTimestamp() - $from->getTimestamp(), 60);
    }
}
