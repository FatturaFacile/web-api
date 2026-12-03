<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Services;

use DateTimeImmutable;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;

/**
 * Traffic light of a deadline: expired (black), critical (red) when five days or fewer remain or the act takes effect at once (garnishment), warning
 * (amber) up to fifteen days and normal (green) beyond.
 */
final class UrgencyClassifier
{
    public const int CriticalDays = 5;

    public const int WarningDays = 15;

    public function classify(DateTimeImmutable $now, DateTimeImmutable $dueAt, bool $immediate = false, bool $resolved = false): UrgencyLevel
    {
        $days = $this->daysRemaining($now, $dueAt);

        // An act that takes effect at once (a garnishment) is critical until somebody resolves it, whatever the day of the notification.
        if ($immediate && ! $resolved) {
            return UrgencyLevel::CriticalRed;
        }

        if (! $resolved && $days < 0) {
            return UrgencyLevel::ExpiredBlack;
        }

        if ($immediate || $days <= self::CriticalDays) {
            return UrgencyLevel::CriticalRed;
        }

        return $days <= self::WarningDays ? UrgencyLevel::WarningAmber : UrgencyLevel::NormalGreen;
    }

    /**
     * Whole calendar days from today to the end of the due day (negative once the due day has passed).
     */
    public function daysRemaining(DateTimeImmutable $now, DateTimeImmutable $dueAt): int
    {
        $today = $now->setTime(0, 0);
        $due = $dueAt->setTime(0, 0);

        return (int) $today->diff($due)->format('%r%a');
    }
}
