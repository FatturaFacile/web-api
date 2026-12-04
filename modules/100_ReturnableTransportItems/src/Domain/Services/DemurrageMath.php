<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Services;

use Carbon\CarbonInterface;

/**
 * Day counting and money of the demurrage. A day of custody is a calendar day: an item sent on the 1st and still out on the 31st has been out for 30 days.
 * The free days and the grace days are exempt; only the days beyond them are charged, and a day is never charged twice (days already billed are deducted).
 */
final class DemurrageMath
{
    public function daysHeld(CarbonInterface $from, CarbonInterface $to): int
    {
        $start = $from->copy()->startOfDay();
        $end = $to->copy()->startOfDay();

        return $end->lte($start) ? 0 : (int) $start->diffInDays($end);
    }

    /** Days of custody beyond the exempt days (free period + grace). */
    public function overdueDays(int $daysHeld, int $freeDays, int $graceDays = 0): int
    {
        return max(0, $daysHeld - $freeDays - $graceDays);
    }

    /** Overdue days that have not been billed yet. */
    public function billableDays(int $daysHeld, int $freeDays, int $graceDays, int $alreadyBilledDays): int
    {
        return max(0, $this->overdueDays($daysHeld, $freeDays, $graceDays) - $alreadyBilledDays);
    }

    public function amount(float $quantity, int $billableDays, float $dailyRate): float
    {
        return round($quantity * $billableDays * $dailyRate, 2);
    }

    /** Last day of the free period (the day after is the first chargeable day, once the grace days are over). */
    public function freeUntil(CarbonInterface $from, int $freeDays): CarbonInterface
    {
        return $from->copy()->startOfDay()->addDays($freeDays);
    }

    /** Days left in the free period (negative when overdue), counted at the given day. */
    public function freeDaysRemaining(CarbonInterface $from, int $freeDays, CarbonInterface $at, int $graceDays = 0): int
    {
        return $freeDays + $graceDays - $this->daysHeld($from, $at);
    }

    /** True when the custody has lasted longer than the buyout threshold (null = never). */
    public function buyoutDue(int $daysHeld, ?int $thresholdDays): bool
    {
        return $thresholdDays !== null && $thresholdDays > 0 && $daysHeld > $thresholdDays;
    }
}
