<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

/**
 * The three ways OLL 1 lets an employer record working time: full recording (art. 73), simplified recording of the daily duration only
 * (art. 73b) and the waiver of the recording for employees with a high degree of autonomy and an annual gross salary above CHF 120,000 (art. 73a).
 * Italy always records fully.
 */
enum SecoRegime: string
{
    use HasValues;

    case FullArt73 = 'full_art_73';
    case SimplifiedArt73b = 'simplified_art_73b';
    case WaiverArt73a = 'waiver_art_73a';

    /** Minimum annual gross salary (CHF) for the waiver of art. 73a OLL 1. */
    public const int WAIVER_MIN_ANNUAL_SALARY = 120000;

    public function recordsPunches(): bool
    {
        return $this === self::FullArt73;
    }

    public function recordsDuration(): bool
    {
        return $this !== self::WaiverArt73a;
    }
}
