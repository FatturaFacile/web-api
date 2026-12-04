<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use Modules\AttendanceTracking\Domain\Enums\AnomalyCode;
use Modules\AttendanceTracking\Domain\Enums\AnomalySeverity;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborAnomaly;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborInput;

/**
 * The telework quota of the cross-border commuters (frontalieri Italy-Switzerland, Mod 068): above the share of working days agreed between
 * the two States (25% by default) the employment income is no longer taxed only in the State of the employer. A remote day raises the ratio
 * of the year: the monitor warns from 80% of the quota (20% for a 25% quota) and reports a violation above it. A year with fewer working days
 * than the minimum sample gives no signal: one remote day in the first week would read as 100%.
 */
final class FrontierTeleworkMonitor
{
    public const int MINIMUM_WORKING_DAYS = 10;

    public const float WARNING_SHARE_OF_QUOTA = 0.8;

    public function check(LaborInput $input): ?LaborAnomaly
    {
        if (! $input->crossBorderCommuter || $input->workMode !== WorkMode::RemoteSmartWorking || $input->workingDaysYtd < self::MINIMUM_WORKING_DAYS) {
            return null;
        }

        $percentage = round($input->teleworkDaysYtd * 100 / $input->workingDaysYtd, 2);
        $params = [
            'percentage' => $percentage,
            'maximum' => $input->teleworkMaxPercentage,
            'telework_days' => $input->teleworkDaysYtd,
            'working_days' => $input->workingDaysYtd,
        ];

        if ($percentage > $input->teleworkMaxPercentage) {
            return new LaborAnomaly(AnomalyCode::FrontaliereTelework25PctThresholdWarning, AnomalySeverity::Violation, $params);
        }

        if ($percentage >= $input->teleworkMaxPercentage * self::WARNING_SHARE_OF_QUOTA) {
            return new LaborAnomaly(AnomalyCode::FrontaliereTelework25PctThresholdWarning, AnomalySeverity::Warning, $params);
        }

        return null;
    }
}
