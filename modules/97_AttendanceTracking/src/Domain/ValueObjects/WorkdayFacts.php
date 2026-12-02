<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\ValueObjects;

use Carbon\CarbonImmutable;

/**
 * What the punches of one working day add up to: worked and break minutes, the first and last punch, the minutes inside the night window and on
 * a Sunday or public holiday, and whether the shift is still open (no clock out).
 */
final readonly class WorkdayFacts
{
    public function __construct(
        public int $workedMinutes,
        public int $breakMinutes,
        public ?CarbonImmutable $firstInAt,
        public ?CarbonImmutable $lastOutAt,
        public bool $open,
        public int $nightMinutes,
        public int $sundayHolidayMinutes,
        public bool $simplified,
    ) {}
}
