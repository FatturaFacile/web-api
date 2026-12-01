<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\ValueObjects;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * Everything the labour law evaluators need to judge one working day. The application layer assembles it from the punches, the employee
 * profile and the neighbouring days; the evaluators stay free of any storage.
 */
final readonly class LaborInput
{
    public function __construct(
        public Jurisdiction $jurisdiction,
        public ?SecoRegime $regime,
        public CarbonImmutable $workDate,
        public WorkMode $workMode,
        /** Worked minutes of the day before the deduction of a missing mandatory break. */
        public int $workedMinutes,
        public int $breakMinutes,
        public ?CarbonImmutable $firstInAt,
        public ?CarbonImmutable $lastOutAt,
        public ?CarbonImmutable $previousShiftEndAt,
        public bool $missingClockOut,
        /** Net worked minutes of the earlier days of the same ISO week. */
        public int $weekMinutesBefore,
        /** Net worked minutes of the 119 days before this day (the Italian reference period of four months). */
        public int $rollingWindowMinutesBefore,
        public int $weeklyContractualMinutes,
        public int $swissMaxWeeklyLegalMinutes,
        public bool $autoDeductMandatoryBreak,
        public bool $mealVoucherEligible,
        public int $mealVoucherMinWorkedMinutes,
        public bool $crossBorderCommuter,
        public float $teleworkMaxPercentage,
        /** Remote working days of the year, this day included. */
        public int $teleworkDaysYtd,
        /** Days with worked time of the year, this day included. */
        public int $workingDaysYtd,
        public bool $outsideGeofence,
    ) {}
}
