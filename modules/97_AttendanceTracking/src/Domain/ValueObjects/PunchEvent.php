<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\ValueObjects;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;

/**
 * One raw punch as the calculator reads it. The instant is absolute (UTC); a simplified daily entry carries its duration.
 */
final readonly class PunchEvent
{
    public function __construct(
        public ClockEventType $type,
        public CarbonImmutable $at,
        public ?int $durationMinutes = null,
    ) {}
}
