<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Services;

use DateTimeImmutable;

/**
 * Response time measurement of an alarm intervention against the SLA of the contract.
 *
 * dispatch reaction = dispatched - received; travel = arrived - dispatched; total response = arrived - received (minutes, 2 decimals).
 * The SLA is met when the total response does not exceed the target; it stays unknown (null) until the guard has arrived.
 */
final class AlarmSlaCalculator
{
    /**
     * @return array{dispatch_reaction_seconds: int|null, travel_seconds: int|null, total_response_minutes: float|null, sla_met: bool|null}
     */
    public function measure(
        DateTimeImmutable $received,
        ?DateTimeImmutable $dispatched,
        ?DateTimeImmutable $arrived,
        ?int $targetMinutes,
    ): array {
        $reaction = $dispatched === null ? null : max(0, $dispatched->getTimestamp() - $received->getTimestamp());
        $travel = $dispatched === null || $arrived === null ? null : max(0, $arrived->getTimestamp() - $dispatched->getTimestamp());
        $totalSeconds = $arrived === null ? null : max(0, $arrived->getTimestamp() - $received->getTimestamp());
        $total = $totalSeconds === null ? null : round($totalSeconds / 60, 2);

        return [
            'dispatch_reaction_seconds' => $reaction,
            'travel_seconds' => $travel,
            'total_response_minutes' => $total,
            'sla_met' => $total === null || $targetMinutes === null ? null : $totalSeconds <= $targetMinutes * 60,
        ];
    }
}
