<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\ProjectIntegration;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\HumanResources\Models\TimeRecordingProfile;
use Modules\HumanResources\Services\WorkingTimeCalculator;
use Modules\Projects\Contracts\AttendanceHoursProviderInterface;

/**
 * Adapter of the working time recording (Mod 072) for the project timesheets (Mod 080): the minutes the employee
 * clocked, as evaluated by the working time engine, expressed in hours.
 */
final readonly class HrAttendanceHoursProvider implements AttendanceHoursProviderInterface
{
    public function __construct(private WorkingTimeCalculator $calculator, private TenantContext $tenantContext) {}

    public function clockedHours(string $userId, string $from, string $to): array
    {
        $user = User::query()->find($userId);

        if (! $user instanceof User) {
            return [];
        }

        $hours = [];

        foreach ($this->calculator->evaluate($user, $from, $to)->days as $day) {
            if ($day->workedMinutes > 0) {
                $hours[$day->date->format('Y-m-d')] = number_format($day->workedMinutes / 60, 2, '.', '');
            }
        }

        return $hours;
    }

    public function regime(string $userId): string
    {
        $canton = TimeRecordingProfile::query()->where('user_id', $userId)->value('canton');

        if (is_string($canton) && $canton !== '') {
            return 'CH';
        }

        return $this->tenantCountry() === 'IT' ? 'IT' : 'CH';
    }

    public function isPublicHoliday(string $userId, string $date): bool
    {
        $day = CarbonImmutable::parse($date);

        if ($this->regime($userId) === 'IT') {
            return in_array($day->format('m-d'), ['01-01', '01-06', '04-25', '05-01', '06-02', '08-15', '11-01', '12-08', '12-25', '12-26'], true)
                || $day->toDateString() === $this->easterMonday($day->year)->toDateString();
        }

        $canton = TimeRecordingProfile::query()->where('user_id', $userId)->value('canton');

        foreach ($this->calculator->holidays(is_string($canton) ? $canton : null, $day->year) as $holiday) {
            if ($holiday->date === $day->toDateString()) {
                return true;
            }
        }

        return false;
    }

    private function tenantCountry(): ?string
    {
        $tenantId = $this->tenantContext->getTenantId();

        return $tenantId === null ? null : Tenant::query()->whereKey($tenantId)->value('country');
    }

    /**
     * Easter Monday by the anonymous Gregorian algorithm (Meeus/Jones/Butcher).
     */
    private function easterMonday(int $year): CarbonImmutable
    {
        $a = $year % 19;
        $b = intdiv($year, 100);
        $c = $year % 100;
        $d = intdiv($b, 4);
        $e = $b % 4;
        $f = intdiv($b + 8, 25);
        $g = intdiv($b - $f + 1, 3);
        $h = (19 * $a + $b - $d - $g + 15) % 30;
        $i = intdiv($c, 4);
        $k = $c % 4;
        $l = (32 + 2 * $e + 2 * $i - $h - $k) % 7;
        $m = intdiv($a + 11 * $h + 22 * $l, 451);
        $month = intdiv($h + $l - 7 * $m + 114, 31);
        $day = (($h + $l - 7 * $m + 114) % 31) + 1;

        return CarbonImmutable::create($year, $month, $day)->addDay();
    }
}
