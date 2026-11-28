<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Services;

use Illuminate\Support\Carbon;

/**
 * Which steps of the unclaimed-device ladder (15 / 30 / 60 / 90 / 180 days after the device is ready) a ticket has reached.
 */
final readonly class UnclaimedReminderPolicy
{
    /**
     * @param  list<int>  $ladder  ascending days
     */
    public function __construct(private array $ladder) {}

    /**
     * @return list<int> every step reached by now, ascending
     */
    public function reachedSteps(Carbon $readyAt, Carbon $now): array
    {
        $days = (int) floor($readyAt->diffInDays($now, false));

        return array_values(array_filter($this->ladder, static fn (int $step): bool => $days >= $step));
    }

    /** The last step announces the disposal of the device (RAEE) and the recovery of the storage cost. */
    public function isFinalStep(int $step): bool
    {
        return $this->ladder !== [] && $step === max($this->ladder);
    }
}
