<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Cancellation notice alerts of a policy. The notice deadline is the expiration date minus the notice days: a policy with tacit renewal that is not
 * cancelled by then renews for another term. The alert level is the tightest threshold (default 90, 60, 30 days) the days left to the deadline fall
 * within; `lapsed` marks a deadline already gone.
 */
final class CancellationAlertCalculator
{
    /**
     * @param  list<int>  $thresholds  days before the notice deadline
     * @return array{notice_deadline: string, days_to_deadline: int, days_to_expiration: int, alert_level: int|null, lapsed: bool, tacit_renewal: bool}
     */
    public function evaluate(CarbonImmutable $expiration, int $noticeDays, array $thresholds, bool $tacitRenewal, CarbonImmutable $today): array
    {
        $deadline = $expiration->startOfDay()->subDays($noticeDays);
        $daysToDeadline = (int) $today->startOfDay()->diffInDays($deadline, false);
        $daysToExpiration = (int) $today->startOfDay()->diffInDays($expiration->startOfDay(), false);

        sort($thresholds);
        $level = null;

        if ($daysToDeadline >= 0) {
            foreach ($thresholds as $threshold) {
                if ($daysToDeadline <= $threshold) {
                    $level = $threshold;
                    break;
                }
            }
        }

        return [
            'notice_deadline' => $deadline->toDateString(),
            'days_to_deadline' => $daysToDeadline,
            'days_to_expiration' => $daysToExpiration,
            'alert_level' => $level,
            'lapsed' => $daysToDeadline < 0,
            'tacit_renewal' => $tacitRenewal,
        ];
    }
}
