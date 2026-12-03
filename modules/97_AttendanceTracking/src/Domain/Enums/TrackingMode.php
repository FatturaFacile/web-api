<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

/**
 * High-level tracking mode aligned with Swiss OLL 1 Art. 73 / 73a / 73b and Italian full recording.
 */
enum TrackingMode: string
{
    use HasValues;

    case StandardDetailed = 'standard_detailed';
    case SimplifiedDailyTotal = 'simplified_daily_total';
    case ExemptWaiver = 'exempt_waiver';

    public function toSecoRegime(): SecoRegime
    {
        return match ($this) {
            self::StandardDetailed => SecoRegime::FullArt73,
            self::SimplifiedDailyTotal => SecoRegime::SimplifiedArt73b,
            self::ExemptWaiver => SecoRegime::WaiverArt73a,
        };
    }

    public static function fromSecoRegime(?SecoRegime $regime): self
    {
        return match ($regime) {
            SecoRegime::SimplifiedArt73b => self::SimplifiedDailyTotal,
            SecoRegime::WaiverArt73a => self::ExemptWaiver,
            default => self::StandardDetailed,
        };
    }
}
