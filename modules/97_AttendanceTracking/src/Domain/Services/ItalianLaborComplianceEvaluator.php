<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use Modules\AttendanceTracking\Domain\Contracts\LaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Enums\AnomalyCode;
use Modules\AttendanceTracking\Domain\Enums\AnomalySeverity;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborAnomaly;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborInput;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborVerdict;

/**
 * Italian labour law (D.Lgs. 66/2003): the break above six hours (art. 8), the daily rest of 11 consecutive hours (art. 7), the average week
 * of at most 48 hours over a reference period of four months (art. 4), the overtime above the contractual week (art. 5), the meal voucher
 * (buono pasto) and the telework quota of the cross-border commuters. Employee monitoring by the position is out of scope on purpose (art. 4
 * Statuto dei Lavoratori, Garante Privacy): the position is read only at the punch.
 */
final class ItalianLaborComplianceEvaluator implements LaborComplianceEvaluator
{
    public const int BREAK_THRESHOLD_MINUTES = 360;

    public const int MINIMUM_BREAK_MINUTES = 10;

    public const int DAILY_REST_MINUTES = 660;

    /** The reference period of four months, in days. */
    public const int REFERENCE_PERIOD_DAYS = 120;

    public const int AVERAGE_WEEKLY_LIMIT_MINUTES = 2880;

    public function __construct(private readonly FrontierTeleworkMonitor $telework) {}

    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::Italy;
    }

    public function evaluate(LaborInput $input): LaborVerdict
    {
        $anomalies = [];

        if ($input->missingClockOut) {
            $anomalies[] = new LaborAnomaly(AnomalyCode::MissingClockOut, AnomalySeverity::Warning);
        }

        $required = $input->workedMinutes > self::BREAK_THRESHOLD_MINUTES ? self::MINIMUM_BREAK_MINUTES : 0;
        $deducted = 0;

        if ($required > 0 && $input->breakMinutes < $required) {
            $shortfall = $required - $input->breakMinutes;
            $deducted = $input->autoDeductMandatoryBreak ? min($shortfall, $input->workedMinutes) : 0;
            $anomalies[] = new LaborAnomaly(
                AnomalyCode::ItDlgs66Break6hMissing,
                $input->autoDeductMandatoryBreak ? AnomalySeverity::Warning : AnomalySeverity::Violation,
                ['worked_minutes' => $input->workedMinutes, 'required_minutes' => $required, 'recorded_minutes' => $input->breakMinutes, 'shortfall_minutes' => $shortfall, 'deducted_minutes' => $deducted],
            );
        }

        if ($input->firstInAt !== null && $input->previousShiftEndAt !== null) {
            $rest = intdiv($input->firstInAt->getTimestamp() - $input->previousShiftEndAt->getTimestamp(), 60);

            if ($rest < self::DAILY_REST_MINUTES) {
                $anomalies[] = new LaborAnomaly(AnomalyCode::ItDlgs66Rest11hViolation, AnomalySeverity::Violation, ['rest_minutes' => $rest, 'required_minutes' => self::DAILY_REST_MINUTES]);
            }
        }

        $net = max(0, $input->workedMinutes - $deducted);
        $averageWeekly = (int) round(($input->rollingWindowMinutesBefore + $net) * 7 / self::REFERENCE_PERIOD_DAYS);

        if ($averageWeekly > self::AVERAGE_WEEKLY_LIMIT_MINUTES) {
            $anomalies[] = new LaborAnomaly(AnomalyCode::ItDlgs66Weekly48hAvgExceeded, AnomalySeverity::Violation, ['average_weekly_minutes' => $averageWeekly, 'maximum_minutes' => self::AVERAGE_WEEKLY_LIMIT_MINUTES, 'period_days' => self::REFERENCE_PERIOD_DAYS]);
        }

        $teleworkAnomaly = $this->telework->check($input);

        if ($teleworkAnomaly !== null) {
            $anomalies[] = $teleworkAnomaly;
        }

        if ($input->outsideGeofence) {
            $anomalies[] = new LaborAnomaly(AnomalyCode::OutsideGeofence, AnomalySeverity::Warning);
        }

        $overtime = OvertimeSplitter::italian($input->weekMinutesBefore, $net, $input->weeklyContractualMinutes);
        $mealVoucher = $input->mealVoucherEligible && $input->workMode->givesMealVoucher() && $net > 0 && $net >= $input->mealVoucherMinWorkedMinutes;

        return new LaborVerdict($anomalies, $required, $deducted, $net, 0, 0, $overtime, $mealVoucher);
    }
}
