<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Services;

use DateTimeImmutable;

/**
 * Expected time of a checkpoint: the tour starts at its scheduled time of day on the day of the shift (the next day when that time is before the start
 * of the shift, as for a night round of a shift that starts in the evening) and the checkpoint is reached `offset` minutes later.
 */
final class PatrolSchedule
{
    public function tourStart(DateTimeImmutable $shiftStart, string $timeOfDay): DateTimeImmutable
    {
        [$hour, $minute] = array_map('intval', explode(':', $timeOfDay) + [0, 0]);
        $start = $shiftStart->setTime($hour, $minute);

        return $start < $shiftStart ? $start->modify('+1 day') : $start;
    }

    public function expectedAt(DateTimeImmutable $shiftStart, string $timeOfDay, int $offsetMinutes): DateTimeImmutable
    {
        return $this->tourStart($shiftStart, $timeOfDay)->modify('+'.max(0, $offsetMinutes).' minutes');
    }
}
