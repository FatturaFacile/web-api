<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\SoftwareMspOperations\Domain\Contracts\ElapsedMeter;
use Modules\SoftwareMspOperations\Domain\Enums\SlaPhase;
use Modules\SoftwareMspOperations\Domain\Enums\TargetOutcome;
use Modules\SoftwareMspOperations\Domain\ValueObjects\SlaProgress;
use Modules\SoftwareMspOperations\Domain\ValueObjects\SlaSnapshot;

/**
 * Elapsed time and outcome of the first response (FRT) and resolution targets of a ticket. The time spent in a pause (waiting for the customer) is
 * subtracted from the elapsed time, measured with the same meter (wall clock or business hours) as the target.
 */
final class SlaEvaluator
{
    public function evaluate(int $frtTargetMinutes, int $resolutionTargetMinutes, int $warningPercent, SlaProgress $progress, CarbonInterface $now, ElapsedMeter $meter): SlaSnapshot
    {
        $now = CarbonImmutable::instance($now);
        $phase = $progress->resolvedAt !== null ? SlaPhase::COMPLETED : ($progress->isPaused() ? SlaPhase::PAUSED : SlaPhase::RUNNING);

        $frtEnd = $progress->firstResponseAt ?? $now;
        $frtElapsed = $this->elapsed($progress, $frtEnd, $meter);
        $frtOutcome = $this->outcome($progress->firstResponseAt !== null, $frtElapsed, $frtTargetMinutes);

        $resolutionEnd = $progress->resolvedAt ?? $now;
        $resolutionElapsed = $this->elapsed($progress, $resolutionEnd, $meter);
        $resolutionOutcome = $this->outcome($progress->resolvedAt !== null, $resolutionElapsed, $resolutionTargetMinutes);

        return new SlaSnapshot(
            $phase,
            $frtTargetMinutes,
            $frtElapsed,
            $frtOutcome,
            $this->warning($frtOutcome, $frtElapsed, $frtTargetMinutes, $warningPercent),
            $resolutionTargetMinutes,
            $resolutionElapsed,
            $resolutionOutcome,
            $this->warning($resolutionOutcome, $resolutionElapsed, $resolutionTargetMinutes, $warningPercent),
        );
    }

    /**
     * Minutes between the start and the end that count against the target: the pauses (clipped to the window) are left out.
     */
    public function elapsed(SlaProgress $progress, CarbonImmutable $end, ElapsedMeter $meter): int
    {
        $start = $progress->startedAt;

        if ($end->lessThanOrEqualTo($start)) {
            return 0;
        }

        $total = $meter->minutesBetween($start, $end);
        $paused = 0;

        foreach ($progress->pauses as $pause) {
            $from = $pause['from']->greaterThan($start) ? $pause['from'] : $start;
            $to = $pause['to'] ?? $end;
            $to = $to->lessThan($end) ? $to : $end;

            if ($to->greaterThan($from)) {
                $paused += $meter->minutesBetween($from, $to);
            }
        }

        return max(0, $total - $paused);
    }

    private function outcome(bool $reached, int $elapsed, int $target): TargetOutcome
    {
        if ($reached) {
            return $elapsed <= $target ? TargetOutcome::MET : TargetOutcome::BREACHED;
        }

        return $elapsed > $target ? TargetOutcome::BREACHED : TargetOutcome::PENDING;
    }

    private function warning(TargetOutcome $outcome, int $elapsed, int $target, int $warningPercent): bool
    {
        return $outcome === TargetOutcome::PENDING && $target > 0 && ($elapsed * 100) >= ($target * $warningPercent);
    }
}
