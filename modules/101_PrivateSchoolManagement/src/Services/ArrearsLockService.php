<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Services;

use Carbon\CarbonImmutable;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;

class ArrearsLockService
{
    /**
     * Evaluate overdue installments and lock contract if overdue exceeds threshold.
     */
    public function evaluateAndLock(StudentEnrollmentContract $contract, int $overdueThresholdCents = 0): bool
    {
        if ($contract->arrears_override_at !== null) {
            return false;
        }

        $today = CarbonImmutable::today()->toDateString();

        $overdueCents = (int) $contract->installments()
            ->whereIn('status', ['pending', 'overdue', 'partial'])
            ->where('due_date', '<', $today)
            ->get()
            ->sum(fn ($inst): int => max(0, $inst->amount_cents + $inst->stamp_duty_cents - $inst->paid_amount_cents));

        $shouldLock = $overdueCents > $overdueThresholdCents;
        $contract->arrears_locked = $shouldLock;
        $contract->save();

        return $shouldLock;
    }

    /**
     * Auditable principal/bursar override to unlock re-enrollment.
     */
    public function overrideLock(StudentEnrollmentContract $contract, string $principalUserId, string $reason): StudentEnrollmentContract
    {
        $contract->arrears_locked = false;
        $contract->arrears_override_by = $principalUserId;
        $contract->arrears_override_reason = $reason;
        $contract->arrears_override_at = CarbonImmutable::now();
        $contract->save();

        return $contract;
    }
}
