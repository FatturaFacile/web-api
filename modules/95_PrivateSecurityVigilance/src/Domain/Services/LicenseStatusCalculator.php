<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Services;

use DateTimeImmutable;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;
use Modules\PrivateSecurityVigilance\Domain\ValueObjects\LicenseSnapshot;

/**
 * Effective status of a regulatory document on a given day. Suspension and revocation are decided by the authority and never lapse by themselves;
 * every other document is valid until the end of its expiry day plus the grace days (zero by default: strict compliance).
 */
final class LicenseStatusCalculator
{
    public function status(LicenseSnapshot $license, DateTimeImmutable $on, int $expiringSoonDays = 30): VerificationStatus
    {
        if (in_array($license->storedStatus, [VerificationStatus::SUSPENDED, VerificationStatus::REVOKED], true)) {
            return $license->storedStatus;
        }

        if ($this->day($on) > $this->lastValidDay($license)) {
            return VerificationStatus::EXPIRED;
        }

        return $this->daysRemaining($license->expiryDate, $on) <= $expiringSoonDays ? VerificationStatus::EXPIRING_SOON : VerificationStatus::VALID;
    }

    /**
     * Whole days from the day to the expiry day (negative once the expiry day is over).
     */
    public function daysRemaining(DateTimeImmutable $expiry, DateTimeImmutable $on): int
    {
        $days = (int) $this->day($on)->diff($this->day($expiry))->format('%r%a');

        return $days;
    }

    /**
     * @return int days past the last valid day (grace included), 0 when still valid
     */
    public function daysOverdue(LicenseSnapshot $license, DateTimeImmutable $on): int
    {
        $overdue = (int) $this->lastValidDay($license)->diff($this->day($on))->format('%r%a');

        return max(0, $overdue);
    }

    private function lastValidDay(LicenseSnapshot $license): DateTimeImmutable
    {
        return $this->day($license->expiryDate)->modify('+'.max(0, $license->graceDays).' days');
    }

    private function day(DateTimeImmutable $moment): DateTimeImmutable
    {
        return $moment->setTime(0, 0);
    }
}
