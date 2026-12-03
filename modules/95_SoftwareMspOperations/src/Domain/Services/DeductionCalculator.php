<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Modules\SoftwareMspOperations\Domain\Enums\MultiplierMode;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Enums\TimeBand;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Domain\ValueObjects\DeductionBreakdown;
use Modules\SoftwareMspOperations\Domain\ValueObjects\DeductionPolicy;

/**
 * Hours to take from a prepaid-hours balance for the time worked on a ticket: short-call grace, rounding up to the billing increment,
 * then the multiplier of the time band (after hours, weekend, holiday) and of the ticket priority. One hour of holiday on-call at 2.0x is two hours.
 */
final class DeductionCalculator
{
    public function calculate(int $rawMinutes, DeductionPolicy $policy, TimeBand $band, TicketPriority $priority): DeductionBreakdown
    {
        $raw = max(0, $rawMinutes);
        $bandMultiplier = $policy->bandMultiplier($band);
        $priorityMultiplier = $policy->priorityMultiplier($priority);
        $multiplier = $policy->mode === MultiplierMode::STACK
            ? Decimal::mul($bandMultiplier, $priorityMultiplier, 4)
            : Decimal::max($bandMultiplier, $priorityMultiplier);
        $multiplier = Decimal::round($multiplier, 2);

        $grace = $raw > 0 && $policy->graceMinutes > 0 && $raw <= $policy->graceMinutes;
        $rounded = $grace ? 0 : $this->roundUp($raw, $policy->incrementMinutes);
        $hours = Decimal::hours(Decimal::div(Decimal::mul((string) $rounded, $multiplier, 6), '60', 8));

        return new DeductionBreakdown($raw, $grace, $rounded, $band, $priority, $bandMultiplier, $priorityMultiplier, $multiplier, $hours);
    }

    private function roundUp(int $minutes, int $increment): int
    {
        $step = max(1, $increment);

        return $minutes <= 0 ? 0 : (int) (ceil($minutes / $step) * $step);
    }
}
