<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use Modules\AttendanceTracking\Domain\Contracts\LaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Enums\AnomalyCode;
use Modules\AttendanceTracking\Domain\Enums\AnomalySeverity;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborAnomaly;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborInput;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborVerdict;

/**
 * Swiss labour law (Arbeitsgesetz ArG, Verordnung 1 OLL 1, Code of Obligations CO) over the three recording regimes of the SECO.
 *
 * - Full recording (art. 73 OLL 1): the breaks (art. 15 ArG), the daily rest of 11 hours (art. 15a ArG), the weekly cap and the overtime split
 *   are all checked from the punches.
 * - Simplified recording (art. 73b OLL 1): only the daily duration exists; breaks and rest cannot be judged, the weekly cap and the overtime
 *   split still apply.
 * - Waiver (art. 73a OLL 1, above CHF 120,000, high autonomy): no daily recording; the day carries no hours, only the Sunday and night work
 *   (recorded by the employee on the days worked) and the annual telework counters.
 */
final class SwissLaborComplianceEvaluator implements LaborComplianceEvaluator
{
    /** Minutes of the daily rest between two shifts (art. 15a ArG). */
    public const int DAILY_REST_MINUTES = 660;

    public function __construct(private readonly FrontierTeleworkMonitor $telework) {}

    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::Switzerland;
    }

    /**
     * The break an employer owes by the length of the working day (art. 15 ArG): 15 minutes above 5.5 hours, 30 above 7, 60 above 9.
     */
    public static function requiredBreakMinutes(int $workedMinutes): int
    {
        return match (true) {
            $workedMinutes > 540 => 60,
            $workedMinutes > 420 => 30,
            $workedMinutes > 330 => 15,
            default => 0,
        };
    }

    public function evaluate(LaborInput $input): LaborVerdict
    {
        $regime = $input->regime ?? SecoRegime::FullArt73;
        $anomalies = [];

        $teleworkAnomaly = $this->telework->check($input);

        if ($teleworkAnomaly !== null) {
            $anomalies[] = $teleworkAnomaly;
        }

        if ($regime === SecoRegime::WaiverArt73a) {
            return new LaborVerdict($anomalies, 0, 0, 0, 0, 0, 0, false);
        }

        $required = self::requiredBreakMinutes($input->workedMinutes);
        $deducted = 0;

        if ($regime === SecoRegime::FullArt73) {
            if ($input->missingClockOut) {
                $anomalies[] = new LaborAnomaly(AnomalyCode::MissingClockOut, AnomalySeverity::Warning);
            }

            if ($input->workedMinutes > 0 && $input->breakMinutes < $required) {
                $shortfall = $required - $input->breakMinutes;
                $deducted = $input->autoDeductMandatoryBreak ? min($shortfall, $input->workedMinutes) : 0;
                $anomalies[] = new LaborAnomaly(
                    AnomalyCode::ChArgArt15BreakShortfall,
                    $input->autoDeductMandatoryBreak ? AnomalySeverity::Warning : AnomalySeverity::Violation,
                    ['worked_minutes' => $input->workedMinutes, 'required_minutes' => $required, 'recorded_minutes' => $input->breakMinutes, 'shortfall_minutes' => $shortfall, 'deducted_minutes' => $deducted],
                );
            }

            if ($input->firstInAt !== null && $input->previousShiftEndAt !== null) {
                $rest = intdiv($input->firstInAt->getTimestamp() - $input->previousShiftEndAt->getTimestamp(), 60);

                if ($rest < self::DAILY_REST_MINUTES) {
                    $anomalies[] = new LaborAnomaly(AnomalyCode::ChArgDailyRestUnder11h, AnomalySeverity::Violation, ['rest_minutes' => $rest, 'required_minutes' => self::DAILY_REST_MINUTES]);
                }
            }
        }

        $net = max(0, $input->workedMinutes - $deducted);
        $weekTotal = $input->weekMinutesBefore + $net;

        if ($weekTotal > $input->swissMaxWeeklyLegalMinutes) {
            $anomalies[] = new LaborAnomaly(AnomalyCode::ChArgWeeklyMaxExceeded, AnomalySeverity::Violation, ['week_minutes' => $weekTotal, 'maximum_minutes' => $input->swissMaxWeeklyLegalMinutes]);
        }

        [$ueberstunden, $ueberzeit] = OvertimeSplitter::swiss($input->weekMinutesBefore, $net, $input->weeklyContractualMinutes, $input->swissMaxWeeklyLegalMinutes);

        if ($input->outsideGeofence) {
            $anomalies[] = new LaborAnomaly(AnomalyCode::OutsideGeofence, AnomalySeverity::Warning);
        }

        $mealVoucher = $input->mealVoucherEligible && $input->workMode->givesMealVoucher() && $net >= $input->mealVoucherMinWorkedMinutes && $net > 0;

        return new LaborVerdict($anomalies, $required, $deducted, $net, $ueberstunden, $ueberzeit, 0, $mealVoucher);
    }
}
