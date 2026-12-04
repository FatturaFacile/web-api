<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Carbon;
use Modules\DockScheduling\Domain\Enums\DwellMilestone;
use Modules\DockScheduling\Domain\Services\DwellComplianceCalculator;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\DwellTimeLog;
use Modules\DockScheduling\Models\DwellTimeMilestone;

/**
 * Append-only ledger of the milestones of a truck in the yard. Each entry carries the SHA-256 of its content and of the previous entry, so changing or
 * removing one is detected by verify(); the compliance record (DwellTimeLog) is recalculated from the milestones after every entry.
 */
final class DwellLedger
{
    public function __construct(private readonly DwellComplianceCalculator $calculator, private readonly DockSettingsService $settings) {}

    /**
     * Records a milestone once: a second call for the same milestone returns the entry already written.
     *
     * @param  array<string, mixed>  $context
     */
    public function record(DockAppointment $appointment, DwellMilestone $milestone, CarbonImmutable $at, array $context = [], ?string $userId = null): DwellTimeMilestone
    {
        $existing = DwellTimeMilestone::query()->where('dock_appointment_id', $appointment->id)->where('milestone', $milestone->value)->first();

        if ($existing !== null) {
            return $existing;
        }

        $last = DwellTimeMilestone::query()->where('dock_appointment_id', $appointment->id)->orderByDesc('sequence')->first();
        $sequence = $last === null ? 1 : $last->sequence + 1;
        $previous = $last?->hash;

        $entry = new DwellTimeMilestone([
            'dock_appointment_id' => $appointment->id,
            'sequence' => $sequence,
            'milestone' => $milestone->value,
            'occurred_at' => $at,
            'previous_hash' => $previous,
            'hash' => $this->digest((string) $appointment->id, $sequence, $milestone->value, $at, $previous, $context),
            'context' => $context,
            'recorded_by' => $userId,
        ]);
        $entry->created_by = $userId;
        $entry->save();

        $this->recalculate($appointment);

        return $entry;
    }

    /**
     * The compliance record rebuilt from the milestones (the dwell of a truck still in the yard runs to now).
     */
    public function recalculate(DockAppointment $appointment): DwellTimeLog
    {
        $times = $this->times($appointment);
        $log = DwellTimeLog::query()->firstOrNew(['dock_appointment_id' => $appointment->id]);

        $log->fill($this->metrics($appointment, $times, $log) + [
            'scheduled_window_start' => $appointment->scheduled_start_at,
            'scheduled_window_end' => $appointment->scheduled_end_at,
            'actual_arrival_at' => $times[DwellMilestone::ArrivedAtGate->value] ?? null,
            'is_closed' => isset($times[DwellMilestone::ExitedGate->value]),
        ]);

        if ($log->certificate_number === null || $log->certificate_number === '') {
            $log->certificate_number = 'DTC-'.now()->format('Y').'-'.strtoupper(substr(hash('sha256', (string) $appointment->id), 0, 8));
        }

        $log->save();

        return $log;
    }

    /**
     * Dwell metrics of the appointment as of now, without writing anything (the yard board runs on it).
     *
     * @param  array<string, Carbon>|null  $times  milestones already read
     * @return array{carrier_delay_minutes: int, is_carrier_out_of_window: bool, total_yard_dwell_minutes: int, waiting_before_dock_minutes: int, active_operation_minutes: int, grace_period_minutes: int, excess_dwell_minutes: int, liability_classification: string}
     */
    public function metrics(DockAppointment $appointment, ?array $times = null, ?DwellTimeLog $log = null): array
    {
        $times ??= $this->times($appointment);
        $log ??= DwellTimeLog::query()->where('dock_appointment_id', $appointment->id)->first();
        $settings = $this->settings->current();

        return $this->calculator->calculate(
            $appointment->scheduled_start_at,
            $times[DwellMilestone::ArrivedAtGate->value] ?? null,
            $times[DwellMilestone::CalledToDock->value] ?? null,
            $times[DwellMilestone::OperationsStarted->value] ?? null,
            $times[DwellMilestone::OperationsCompleted->value] ?? null,
            $times[DwellMilestone::ExitedGate->value] ?? null,
            $log !== null && $log->exists ? (int) $log->grace_period_minutes : $settings['grace_period_minutes'],
            $settings['late_arrival_tolerance_minutes'],
            $log !== null && (string) $log->force_majeure_reason !== '',
            Carbon::now(),
        );
    }

    /**
     * Flags the stay as force majeure (weather, strike, breakdown of the carrier ...): the demurrage is not claimable.
     */
    public function markForceMajeure(DockAppointment $appointment, string $reason): DwellTimeLog
    {
        $log = DwellTimeLog::query()->firstOrNew(['dock_appointment_id' => $appointment->id]);
        $log->force_majeure_reason = $reason;
        $log->save();

        return $this->recalculate($appointment);
    }

    /**
     * True when every entry of the chain has the hash of its content and points to the hash of the previous entry.
     */
    public function verify(DockAppointment $appointment): bool
    {
        $previous = null;

        foreach (DwellTimeMilestone::query()->where('dock_appointment_id', $appointment->id)->orderBy('sequence')->get() as $entry) {
            $expected = $this->digest((string) $appointment->id, (int) $entry->sequence, (string) $entry->milestone, $entry->occurred_at, $previous, (array) $entry->context);

            if ($entry->previous_hash !== $previous || ! hash_equals($expected, (string) $entry->hash)) {
                return false;
            }

            $previous = (string) $entry->hash;
        }

        return true;
    }

    /**
     * @return array<string, Carbon> milestone => moment
     */
    public function times(DockAppointment $appointment): array
    {
        $times = [];

        foreach (DwellTimeMilestone::query()->where('dock_appointment_id', $appointment->id)->orderBy('sequence')->get() as $entry) {
            $times[(string) $entry->milestone] = $entry->occurred_at;
        }

        return $times;
    }

    /**
     * @param  array<string, mixed>  $context
     */
    private function digest(string $appointmentId, int $sequence, string $milestone, \DateTimeInterface $at, ?string $previous, array $context): string
    {
        ksort($context);

        return hash('sha256', json_encode([$appointmentId, $sequence, $milestone, $at->getTimestamp(), $previous, $context], JSON_THROW_ON_ERROR | JSON_UNESCAPED_SLASHES));
    }
}
