<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Modules\DockScheduling\Domain\Enums\DwellMilestone;
use Modules\DockScheduling\Domain\Enums\LiabilityClassification;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\DwellTimeLog;

/**
 * Demurrage audit: the filterable list of the dwell time records with the milestones and the integrity of their chain, the KPIs and the certified dwell time
 * certificate of an appointment.
 */
final class DwellReportService
{
    public const string LegalBasis = 'D.Lgs. 286/2005 art. 6-bis';

    public function __construct(private readonly DwellLedger $ledger) {}

    /**
     * @param  array<string, mixed>  $filters  date_from, date_to, carrier, liability
     * @return LengthAwarePaginator<int, DwellTimeLog>
     */
    public function paginate(array $filters, int $page, int $perPage): LengthAwarePaginator
    {
        return $this->query($filters)->orderByDesc('actual_arrival_at')->paginate($perPage, ['*'], 'page', $page);
    }

    /**
     * @return array<string, mixed>
     */
    public function record(DwellTimeLog $log): array
    {
        $appointment = $log->appointment ?? DockAppointment::query()->findOrFail($log->dock_appointment_id);
        $times = $this->ledger->times($appointment);
        $metrics = $log->is_closed ? $log->only(['carrier_delay_minutes', 'is_carrier_out_of_window', 'total_yard_dwell_minutes', 'waiting_before_dock_minutes', 'active_operation_minutes', 'grace_period_minutes', 'excess_dwell_minutes', 'liability_classification']) : $this->ledger->metrics($appointment, $times, $log);

        $milestones = [];

        foreach (DwellMilestone::values() as $milestone) {
            $milestones[$milestone] = isset($times[$milestone]) ? $times[$milestone]->toIso8601String() : null;
        }

        return [
            'appointment_id' => $log->dock_appointment_id,
            'booking_reference' => $appointment->booking_reference,
            'carrier_company_name' => $appointment->carrier_company_name,
            'tractor_plate' => $appointment->tractor_plate,
            'scheduled_window_start' => $log->scheduled_window_start?->toIso8601String(),
            'scheduled_window_end' => $log->scheduled_window_end?->toIso8601String(),
            'actual_arrival_at' => $log->actual_arrival_at?->toIso8601String(),
            'carrier_delay_minutes' => (int) $metrics['carrier_delay_minutes'],
            'is_carrier_out_of_window' => (bool) $metrics['is_carrier_out_of_window'],
            'total_yard_dwell_minutes' => (int) $metrics['total_yard_dwell_minutes'],
            'waiting_before_dock_minutes' => (int) $metrics['waiting_before_dock_minutes'],
            'active_operation_minutes' => (int) $metrics['active_operation_minutes'],
            'grace_period_minutes' => (int) $metrics['grace_period_minutes'],
            'excess_dwell_minutes' => (int) $metrics['excess_dwell_minutes'],
            'liability_classification' => (string) $metrics['liability_classification'],
            'milestones' => $milestones,
            'chain_valid' => $this->ledger->verify($appointment),
        ];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return array<string, int|float>
     */
    public function kpis(array $filters): array
    {
        $logs = $this->query($filters)->get(['carrier_delay_minutes', 'is_carrier_out_of_window', 'total_yard_dwell_minutes', 'excess_dwell_minutes', 'liability_classification']);
        $total = $logs->count();

        return [
            'total_records' => $total,
            'on_time_carrier_rate' => $total === 0 ? 100 : $this->number($logs->where('is_carrier_out_of_window', false)->count() * 100 / $total),
            'average_dwell_minutes' => $total === 0 ? 0 : $this->number((float) $logs->avg('total_yard_dwell_minutes')),
            'breaches_over_grace' => $logs->where('excess_dwell_minutes', '>', 0)->count(),
            'demurrage_claims_rejected_late_arrival' => $logs->where('liability_classification', LiabilityClassification::CarrierLateArrivalExcluded->value)->where('excess_dwell_minutes', '>', 0)->count(),
            'facility_delay_count' => $logs->where('liability_classification', LiabilityClassification::FacilityDelayDemurrageRisk->value)->count(),
        ];
    }

    /**
     * Certified dwell time certificate: the milestones with their hashes, the metrics, the classification and an integrity hash over all of it.
     *
     * @return array<string, mixed>
     */
    public function certificate(DockAppointment $appointment): array
    {
        $log = $this->ledger->recalculate($appointment);
        $log->setRelation('appointment', $appointment);
        $record = $this->record($log);
        $entries = $appointment->milestones()->get();

        $milestones = $entries->map(static fn ($entry): array => ['milestone' => $entry->milestone, 'occurred_at' => $entry->occurred_at->toIso8601String(), 'hash' => $entry->hash])->values()->all();
        $metrics = array_diff_key($record, array_flip(['appointment_id', 'booking_reference', 'carrier_company_name', 'tractor_plate', 'milestones', 'chain_valid']));

        $body = [
            'certificate_number' => $log->certificate_number,
            'legal_basis' => self::LegalBasis,
            'grace_period_minutes' => (int) $log->grace_period_minutes,
            'liability_classification' => $record['liability_classification'],
            'appointment' => [
                'booking_reference' => $appointment->booking_reference,
                'reference_type' => $appointment->reference_type,
                'reference_number' => $appointment->reference_number,
                'pallet_count' => (int) $appointment->pallet_count,
            ],
            'carrier' => [
                'company' => $appointment->carrier_company_name,
                'tractor_plate' => $appointment->tractor_plate,
                'trailer_plate' => $appointment->trailer_plate,
                'driver_name' => $appointment->driver_name,
            ],
            'milestones' => $milestones,
            'metrics' => $metrics,
            'chain_valid' => $record['chain_valid'],
        ];

        return ['issued_at' => now()->toIso8601String(), 'integrity_hash' => hash('sha256', json_encode($body, JSON_THROW_ON_ERROR | JSON_UNESCAPED_SLASHES))] + $body;
    }

    /**
     * One decimal, and an integer when the value is whole (the clients compare 100 and 90, not 100.0).
     */
    private function number(float $value): int|float
    {
        $rounded = round($value, 1);

        return floor($rounded) === $rounded ? (int) $rounded : $rounded;
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<DwellTimeLog>
     */
    private function query(array $filters): Builder
    {
        return DwellTimeLog::query()
            ->with('appointment')
            ->whereNotNull('actual_arrival_at')
            ->when(! empty($filters['date_from']), static fn (Builder $query) => $query->whereDate('actual_arrival_at', '>=', $filters['date_from']))
            ->when(! empty($filters['date_to']), static fn (Builder $query) => $query->whereDate('actual_arrival_at', '<=', $filters['date_to']))
            ->when(! empty($filters['liability']), static fn (Builder $query) => $query->where('liability_classification', $filters['liability']))
            ->when(! empty($filters['carrier']), static function (Builder $query) use ($filters): void {
                $like = '%'.mb_strtolower((string) $filters['carrier']).'%';
                $query->whereHas('appointment', static fn (Builder $inner) => $inner->whereRaw('LOWER(COALESCE(carrier_company_name, \'\')) LIKE ?', [$like]));
            });
    }
}
