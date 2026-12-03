<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

/**
 * Splits the minutes of a day into the overtime categories from the running total of the week: the overtime of a day is the overtime of the
 * week up to that day minus the overtime of the week up to the day before, so the days add up to the weekly figure whatever order they are
 * evaluated in.
 */
final class OvertimeSplitter
{
    /**
     * Switzerland. Above the weekly contract and up to the legal cap: contractual overtime (Ueberstunden, art. 321c CO). Above the legal cap
     * (45 or 50 hours): statutory overtime (Ueberzeit, art. 12/13 ArG).
     *
     * @return array{0: int, 1: int} [ueberstunden, ueberzeit]
     */
    public static function swiss(int $weekMinutesBefore, int $dayMinutes, int $contractualMinutes, int $legalCapMinutes): array
    {
        $contractual = min($contractualMinutes, $legalCapMinutes);
        $overtimeUpTo = static fn (int $total): array => [max(0, min($total, $legalCapMinutes) - $contractual), max(0, $total - $legalCapMinutes)];

        [$beforeContractual, $beforeStatutory] = $overtimeUpTo($weekMinutesBefore);
        [$afterContractual, $afterStatutory] = $overtimeUpTo($weekMinutesBefore + $dayMinutes);

        return [$afterContractual - $beforeContractual, $afterStatutory - $beforeStatutory];
    }

    /**
     * Italy: the minutes above the contractual week are overtime (lavoro straordinario, art. 5 D.Lgs. 66/2003).
     */
    public static function italian(int $weekMinutesBefore, int $dayMinutes, int $contractualMinutes): int
    {
        return max(0, $weekMinutesBefore + $dayMinutes - $contractualMinutes) - max(0, $weekMinutesBefore - $contractualMinutes);
    }
}
