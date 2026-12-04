<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Timeline of an operating room booking: the room is held from the start of the preparation until the end of the surgery plus the turnover and the
 * sanitisation intervals of the room; the recovery bed is held from the end of the surgery for the recovery stay. All intervals are half open
 * [start, end), so two bookings that touch do not conflict.
 */
final class ScheduleCalculator
{
    /**
     * @return array{prep_start_at: CarbonImmutable, surgery_start_at: CarbonImmutable, surgery_end_at: CarbonImmutable, blocked_until_at: CarbonImmutable, recovery_start_at: CarbonImmutable|null, recovery_end_at: CarbonImmutable|null}
     */
    public function timeline(CarbonImmutable $surgeryStart, int $prepMinutes, int $durationMinutes, int $turnoverMinutes, int $sanitizationMinutes, int $recoveryMinutes): array
    {
        $surgeryEnd = $surgeryStart->addMinutes($durationMinutes);

        return [
            'prep_start_at' => $surgeryStart->subMinutes($prepMinutes),
            'surgery_start_at' => $surgeryStart,
            'surgery_end_at' => $surgeryEnd,
            'blocked_until_at' => $surgeryEnd->addMinutes($turnoverMinutes + $sanitizationMinutes),
            'recovery_start_at' => $recoveryMinutes > 0 ? $surgeryEnd : null,
            'recovery_end_at' => $recoveryMinutes > 0 ? $surgeryEnd->addMinutes($recoveryMinutes) : null,
        ];
    }

    public function overlaps(CarbonImmutable $startA, CarbonImmutable $endA, CarbonImmutable $startB, CarbonImmutable $endB): bool
    {
        return $startA < $endB && $startB < $endA;
    }
}
