<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Support;

use Carbon\CarbonImmutable;
use Modules\Contracts\Domain\Enums\RenewalType;

/**
 * Pure domain calculator for contract cancellation notice deadlines and radar buckets.
 */
final class CancellationDeadlineCalculator
{
    public const string BUCKET_CRITICAL_30 = 'critical_30';

    public const string BUCKET_WARNING_60 = 'warning_60';

    public const string BUCKET_WATCH_90 = 'watch_90';

    public const string BUCKET_OVERDUE = 'overdue_or_auto_renewed';

    public const string BUCKET_SAFE = 'safe';

    public static function calculate(
        ?CarbonImmutable $initialEndDate,
        int $terminationNoticeDays,
        RenewalType $renewalType,
    ): ?CarbonImmutable {
        if ($renewalType === RenewalType::Perpetual || $initialEndDate === null) {
            return null;
        }

        $noticeDays = max(0, $terminationNoticeDays);

        return $initialEndDate->subDays($noticeDays);
    }

    public static function daysRemaining(?CarbonImmutable $lastValidCancellationDate, CarbonImmutable $today): ?int
    {
        if ($lastValidCancellationDate === null) {
            return null;
        }

        return (int) $today->startOfDay()->diffInDays($lastValidCancellationDate->startOfDay(), false);
    }

    public static function classifyBucket(?CarbonImmutable $lastValidCancellationDate, CarbonImmutable $today): ?string
    {
        $days = self::daysRemaining($lastValidCancellationDate, $today);

        if ($days === null) {
            return null;
        }

        return match (true) {
            $days < 0 => self::BUCKET_OVERDUE,
            $days <= 30 => self::BUCKET_CRITICAL_30,
            $days <= 60 => self::BUCKET_WARNING_60,
            $days <= 90 => self::BUCKET_WATCH_90,
            default => self::BUCKET_SAFE,
        };
    }
}
