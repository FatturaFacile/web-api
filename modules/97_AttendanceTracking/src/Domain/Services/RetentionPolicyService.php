<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;

/**
 * Legal retention lock for working time records (Swiss Labour Act Art. 46 LL & OLL 1 Art. 73,
 * Italian LUL D.L. 112/2008): no time record younger than 5 years may be deleted.
 */
final class RetentionPolicyService
{
    public const int MINIMUM_RETENTION_YEARS = 5;

    public function effectiveRetentionYears(?int $configuredYears = null): int
    {
        return max(self::MINIMUM_RETENTION_YEARS, $configuredYears ?? self::MINIMUM_RETENTION_YEARS);
    }

    public function lockedUntil(CarbonImmutable $recordDate, ?int $configuredYears = null): CarbonImmutable
    {
        return $recordDate->startOfDay()->addYears($this->effectiveRetentionYears($configuredYears));
    }

    public function isProtected(CarbonImmutable $recordDate, ?CarbonImmutable $referenceDate = null, ?int $configuredYears = null): bool
    {
        $now = ($referenceDate ?? CarbonImmutable::now('UTC'))->startOfDay();

        return $this->lockedUntil($recordDate, $configuredYears)->greaterThan($now);
    }

    /**
     * @throws AttendanceException retention_lock_active
     */
    public function guardDeletable(CarbonImmutable $recordDate, ?CarbonImmutable $referenceDate = null, ?int $configuredYears = null): void
    {
        $years = $this->effectiveRetentionYears($configuredYears);
        $lockedUntil = $this->lockedUntil($recordDate, $years);

        if ($this->isProtected($recordDate, $referenceDate, $years)) {
            throw AttendanceException::because('retention_lock_active', [
                'years' => $years,
                'locked_until' => $lockedUntil->format('Y-m-d'),
            ], 409);
        }
    }
}
