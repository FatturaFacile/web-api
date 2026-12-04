<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\ValueObjects;

use Modules\AttendanceTracking\Domain\Enums\AnomalySeverity;
use Modules\AttendanceTracking\Domain\Enums\ComplianceStatus;

/**
 * The outcome of the labour law evaluation of a day.
 */
final readonly class LaborVerdict
{
    /**
     * @param  list<LaborAnomaly>  $anomalies
     */
    public function __construct(
        public array $anomalies,
        public int $requiredBreakMinutes,
        public int $deductedBreakMinutes,
        /** Worked minutes after the deduction of the missing mandatory break. */
        public int $netWorkedMinutes,
        /** Contractual overtime above the weekly contract, up to the legal weekly cap (art. 321c CO). */
        public int $ueberstundenMinutes,
        /** Statutory overtime above the legal weekly cap (art. 12/13 ArG). */
        public int $ueberzeitMinutes,
        /** Italian overtime (lavoro straordinario) above the contractual week. */
        public int $italianOvertimeMinutes,
        public bool $mealVoucherEligible,
    ) {}

    public function status(): ComplianceStatus
    {
        $worst = ComplianceStatus::Compliant;

        foreach ($this->anomalies as $anomaly) {
            if ($anomaly->severity === AnomalySeverity::Violation) {
                return ComplianceStatus::Violation;
            }

            $worst = ComplianceStatus::Warning;
        }

        return $worst;
    }
}
