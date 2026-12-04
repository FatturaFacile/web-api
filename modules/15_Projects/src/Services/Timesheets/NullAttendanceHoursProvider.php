<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Modules\Projects\Contracts\AttendanceHoursProviderInterface;

/**
 * Default binding when no working time recording is available: no day has clocked hours.
 */
final class NullAttendanceHoursProvider implements AttendanceHoursProviderInterface
{
    public function clockedHours(string $userId, string $from, string $to): array
    {
        return [];
    }

    public function regime(string $userId): string
    {
        return 'CH';
    }

    public function isPublicHoliday(string $userId, string $date): bool
    {
        return false;
    }
}
