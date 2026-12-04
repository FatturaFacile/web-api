<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use App\Support\Database\TransactionLock;
use Carbon\CarbonImmutable;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\DockScheduling\Domain\Enums\AppointmentStatus;
use Modules\DockScheduling\Domain\Enums\DwellMilestone;
use Modules\DockScheduling\Exceptions\DockSchedulingException;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\LoadingDock;
use Modules\DockScheduling\Models\YardMovement;

/**
 * The yard of the warehouse: gate check-in with the signed safety acknowledgement and the PPE check, waiting bays, the call to the dock, the milestones
 * start / completion of the operations and gate exit, the live board with the grace period countdown and the feed of the yard display.
 */
final class YardService
{
    public function __construct(
        private readonly DwellLedger $ledger,
        private readonly DockNotificationService $notifications,
        private readonly DockSettingsService $settings,
    ) {}

    /**
     * Gate check-in of a truck (kiosk): refuses an incomplete PPE check or a missing signature, assigns the first free waiting bay and records ARRIVED_AT_GATE.
     *
     * @param  array{locale?: string|null, safety_rules_version: string, signature_data: string, ppe: array<string, bool>, kiosk_id?: string|null, ip?: string|null}  $data
     */
    public function checkIn(DockAppointment $appointment, array $data): YardMovement
    {
        $this->assertCheckInAllowed($appointment);

        $ppe = array_map(static fn (mixed $value): bool => (bool) $value, (array) $data['ppe']);

        foreach ((array) config('dock_scheduling.required_ppe') as $item) {
            if (($ppe[$item] ?? false) !== true) {
                throw DockSchedulingException::refuse('ppe_incomplete', 'Every personal protective equipment item must be confirmed.', ['missing' => $item], 422);
            }
        }

        if (trim($data['signature_data']) === '') {
            throw DockSchedulingException::refuse('signature_required', 'The signature of the safety rules is required.', [], 422);
        }

        if ((string) $data['safety_rules_version'] !== (string) config('dock_scheduling.safety_rules_version')) {
            throw DockSchedulingException::refuse('safety_rules_outdated', 'The safety rules shown are not the current version.', ['version' => config('dock_scheduling.safety_rules_version')], 422);
        }

        return DB::transaction(function () use ($appointment, $data, $ppe): YardMovement {
            TransactionLock::acquire('dock-scheduling-yard:'.$appointment->warehouse_id);

            $now = CarbonImmutable::now();
            $movement = YardMovement::query()->firstOrNew(['dock_appointment_id' => $appointment->id]);
            $movement->fill([
                'assigned_waiting_bay' => $this->nextWaitingBay((string) $appointment->warehouse_id),
                'safety_rules_accepted_at' => $now,
                'safety_signature_data' => [
                    'signature_hash' => hash('sha256', (string) $data['signature_data']),
                    'signature_image' => (string) $data['signature_data'],
                    'kiosk_id' => $data['kiosk_id'] ?? null,
                    'ip' => $data['ip'] ?? null,
                    'rules_version' => (string) $data['safety_rules_version'],
                    'legal_basis' => 'D.Lgs. 81/08 / SUVA',
                ],
                'ppe_verified' => $ppe,
                'kiosk_locale' => $data['locale'] ?? null,
                'gate_check_in_at' => $now,
            ]);
            $movement->save();

            $appointment->status = AppointmentStatus::InYardQueue->value;
            $appointment->save();

            $this->ledger->record($appointment, DwellMilestone::ArrivedAtGate, $now, array_filter(['kiosk' => $data['kiosk_id'] ?? null, 'bay' => $movement->assigned_waiting_bay], static fn (mixed $value): bool => $value !== null));

            return $movement;
        });
    }

    /**
     * Calls the truck to a dock (Chiamata alla Ribalta): confirms the dock, records CALLED_TO_DOCK and notifies the driver on the channels asked for.
     *
     * @param  list<string>  $channels
     * @return array<string, mixed> the yard card
     */
    public function callToDock(DockAppointment $appointment, ?string $dockId, array $channels, ?string $userId): array
    {
        $appointment->loadMissing('yardMovement');
        $movement = $appointment->yardMovement;

        if ($movement === null || ! in_array($appointment->status, [AppointmentStatus::InYardQueue->value, AppointmentStatus::CheckedIn->value], true)) {
            throw DockSchedulingException::refuse('not_waiting_in_yard', 'Only a truck waiting in the yard can be called to a dock.', ['status' => $appointment->status], 409);
        }

        $dock = LoadingDock::query()->find($dockId ?? $appointment->loading_dock_id);

        if ($dock === null || ! $dock->is_active) {
            throw DockSchedulingException::refuse('dock_required', 'Choose an active dock to call the truck to.', [], 422);
        }

        DB::transaction(function () use ($appointment, $movement, $dock, $userId): void {
            TransactionLock::acquire('dock-scheduling:'.$dock->id);

            $busy = YardMovement::query()
                ->where('assigned_dock_id', $dock->id)
                ->where('dock_appointment_id', '!=', $appointment->id)
                ->whereNull('gate_exit_at')
                ->whereHas('appointment', static fn ($query) => $query->whereIn('status', [AppointmentStatus::CalledToDock->value, AppointmentStatus::LoadingUnloading->value]))
                ->exists();

            if ($busy) {
                throw DockSchedulingException::refuse('dock_busy', 'Another truck is already called to or working at this dock.', ['dock' => $dock->code], 409);
            }

            $now = CarbonImmutable::now();
            $movement->assigned_dock_id = $dock->id;
            $movement->called_to_dock_at = Carbon::instance($now);
            $movement->updated_by = $userId;
            $movement->save();

            $appointment->status = AppointmentStatus::CalledToDock->value;
            $appointment->updated_by = $userId;
            $appointment->save();

            $this->ledger->record($appointment, DwellMilestone::CalledToDock, $now, ['dock' => $dock->code], $userId);
        });

        $this->notifications->callToDock($appointment, $movement->refresh(), $dock, $channels === [] ? ['display'] : array_values(array_intersect($channels, DockNotificationService::Channels)));

        return $this->card($this->reload($appointment));
    }

    /**
     * @return array<string, mixed>
     */
    public function startOperations(DockAppointment $appointment, ?string $userId): array
    {
        $this->assertStatus($appointment, [AppointmentStatus::CalledToDock], 'not_called_to_dock', 'The truck has to be called to a dock before the operations start.');
        $now = CarbonImmutable::now();

        DB::transaction(function () use ($appointment, $now, $userId): void {
            $movement = $this->movement($appointment);
            $movement->dock_arrived_at = Carbon::instance($now);
            $movement->save();

            $appointment->status = AppointmentStatus::LoadingUnloading->value;
            $appointment->updated_by = $userId;
            $appointment->save();

            $this->ledger->record($appointment, DwellMilestone::OperationsStarted, $now, [], $userId);
        });

        return $this->card($this->reload($appointment));
    }

    /**
     * @return array<string, mixed>
     */
    public function completeOperations(DockAppointment $appointment, ?string $userId): array
    {
        $this->assertStatus($appointment, [AppointmentStatus::LoadingUnloading], 'operations_not_started', 'The loading / unloading has not started.');

        DB::transaction(function () use ($appointment, $userId): void {
            $appointment->status = AppointmentStatus::Completed->value;
            $appointment->updated_by = $userId;
            $appointment->save();

            $this->ledger->record($appointment, DwellMilestone::OperationsCompleted, CarbonImmutable::now(), [], $userId);
        });

        return $this->card($this->reload($appointment));
    }

    /**
     * @return array<string, mixed>
     */
    public function gateExit(DockAppointment $appointment, ?string $userId): array
    {
        $this->assertStatus($appointment, [AppointmentStatus::Completed], 'operations_not_completed', 'The operations have to be completed before the truck leaves.');
        $now = CarbonImmutable::now();

        DB::transaction(function () use ($appointment, $now, $userId): void {
            $movement = $this->movement($appointment);
            $movement->gate_exit_at = Carbon::instance($now);
            $movement->save();

            $this->ledger->record($appointment, DwellMilestone::ExitedGate, $now, [], $userId);
        });

        return $this->card($this->reload($appointment));
    }

    /**
     * The board of the gatehouse: trucks waiting in the yard, at the docks, expected today and late.
     *
     * @return array<string, mixed>
     */
    public function board(): array
    {
        $now = CarbonImmutable::now();
        $tolerance = $this->settings->current()['late_arrival_tolerance_minutes'];

        $inYard = DockAppointment::query()
            ->with(['dock:id,code,name', 'yardMovement.dock:id,code,name', 'dwellLog'])
            ->whereHas('yardMovement', static fn ($query) => $query->whereNotNull('gate_check_in_at')->whereNull('gate_exit_at'))
            ->orderBy('scheduled_start_at')
            ->get();

        $waiting = $inYard->filter(static fn (DockAppointment $a): bool => in_array($a->status, [AppointmentStatus::InYardQueue->value, AppointmentStatus::CheckedIn->value], true));
        $atDock = $inYard->reject(static fn (DockAppointment $a): bool => in_array($a->status, [AppointmentStatus::InYardQueue->value, AppointmentStatus::CheckedIn->value], true));

        $notArrived = DockAppointment::query()
            ->with(['dock:id,code,name', 'yardMovement'])
            ->where('status', AppointmentStatus::Confirmed->value)
            ->whereDate('appointment_date', $now->toDateString())
            ->orderBy('scheduled_start_at')
            ->get();

        $late = $notArrived->filter(static fn (DockAppointment $a): bool => $a->scheduled_start_at !== null && $a->scheduled_start_at->toImmutable()->addMinutes($tolerance) < $now);
        $expected = $notArrived->reject(static fn (DockAppointment $a): bool => $late->contains('id', $a->id));

        $cards = static fn ($items, callable $card): array => $items->map($card)->values()->all();
        $card = fn (DockAppointment $a): array => $this->card($a);
        $waitingCards = $cards($waiting, $card);
        $atDockCards = $cards($atDock, $card);
        $thresholds = $this->thresholds();

        return [
            'grace_period_minutes' => $this->settings->gracePeriodMinutes(),
            'thresholds' => $thresholds,
            'server_time' => $now->toIso8601String(),
            'kpis' => [
                'waiting_count' => count($waitingCards),
                'at_dock_count' => count($atDockCards),
                'expected_today' => $expected->count(),
                'late_arrivals' => $late->count(),
                'over_grace_count' => count(array_filter(array_merge($waitingCards, $atDockCards), static fn (array $c): bool => $c['severity'] === 'critical' || $c['remaining_grace_minutes'] === 0)),
            ],
            'waiting' => $waitingCards,
            'at_dock' => $atDockCards,
            'expected' => $cards($expected, $card),
            'late' => $cards($late, $card),
        ];
    }

    /**
     * Feed of the yard LED / TV display: the trucks called to a dock, most recent first.
     *
     * @return array<string, mixed>
     */
    public function display(): array
    {
        $movements = YardMovement::query()
            ->with(['appointment', 'dock:id,code,name'])
            ->whereNotNull('called_to_dock_at')
            ->whereNull('gate_exit_at')
            ->whereHas('appointment', static fn ($query) => $query->whereIn('status', [AppointmentStatus::CalledToDock->value, AppointmentStatus::LoadingUnloading->value]))
            ->orderByDesc('called_to_dock_at')
            ->limit(24)
            ->get();

        return [
            'updated_at' => now()->toIso8601String(),
            'calls' => $movements->map(static fn (YardMovement $movement): array => [
                'appointment_id' => $movement->dock_appointment_id,
                'tractor_plate' => $movement->appointment?->tractor_plate,
                'trailer_plate' => $movement->appointment?->trailer_plate,
                'dock_code' => $movement->dock?->code,
                'dock_name' => $movement->dock?->name,
                'called_at' => $movement->called_to_dock_at?->toIso8601String(),
                'status' => $movement->appointment?->status,
            ])->values()->all(),
        ];
    }

    /**
     * Warning / critical thresholds of the dwell countdown, derived from the grace period (60 / 85 minutes for the statutory 90).
     *
     * @return array{warning: int, critical: int}
     */
    public function thresholds(): array
    {
        $grace = $this->settings->gracePeriodMinutes();

        return ['warning' => max(1, $grace - 30), 'critical' => max(1, $grace - 5)];
    }

    /**
     * Severity of a dwell: ok below the warning threshold, warning below the critical one, critical from there on.
     */
    public function severity(int $chargeableMinutes): string
    {
        $thresholds = $this->thresholds();

        return match (true) {
            $chargeableMinutes >= $thresholds['critical'] => 'critical',
            $chargeableMinutes >= $thresholds['warning'] => 'warning',
            default => 'ok',
        };
    }

    /**
     * The yard card of an appointment, with the dwell as of now.
     *
     * @return array<string, mixed>
     */
    public function card(DockAppointment $appointment): array
    {
        $appointment->loadMissing(['dock:id,code,name', 'yardMovement.dock:id,code,name']);
        $movement = $appointment->yardMovement;
        $metrics = $this->ledger->metrics($appointment);
        $arrival = $movement?->gate_check_in_at;
        $early = $arrival !== null && $appointment->scheduled_start_at !== null ? max(0, intdiv($appointment->scheduled_start_at->getTimestamp() - $arrival->getTimestamp(), 60)) : 0;
        $chargeable = $arrival !== null ? max(0, $metrics['total_yard_dwell_minutes'] - $early) : 0;
        $dock = $movement !== null ? ($movement->dock ?? $appointment->dock) : $appointment->dock;

        return [
            'appointment_id' => $appointment->id,
            'booking_reference' => $appointment->booking_reference,
            'tractor_plate' => $appointment->tractor_plate,
            'trailer_plate' => $appointment->trailer_plate,
            'carrier_company_name' => $appointment->carrier_company_name,
            'driver_name' => $appointment->driver_name,
            'driver_phone' => $appointment->driver_phone,
            'status' => $appointment->status,
            'waiting_bay' => $movement?->assigned_waiting_bay,
            'dock' => $dock === null ? null : ['id' => $dock->id, 'code' => $dock->code, 'name' => $dock->name],
            'pallet_count' => (int) $appointment->pallet_count,
            'scheduled_start_at' => $appointment->scheduled_start_at?->toIso8601String(),
            'scheduled_end_at' => $appointment->scheduled_end_at?->toIso8601String(),
            'gate_check_in_at' => $arrival?->toIso8601String(),
            'called_to_dock_at' => $movement?->called_to_dock_at?->toIso8601String(),
            'operations_started_at' => $movement?->dock_arrived_at?->toIso8601String(),
            'elapsed_minutes' => $metrics['total_yard_dwell_minutes'],
            'remaining_grace_minutes' => $arrival === null ? $metrics['grace_period_minutes'] : max(0, $metrics['grace_period_minutes'] - $chargeable),
            'severity' => $arrival === null ? 'ok' : $this->severity($chargeable),
            'is_carrier_out_of_window' => $metrics['is_carrier_out_of_window'],
            'carrier_delay_minutes' => $metrics['carrier_delay_minutes'],
            'liability_classification' => $metrics['liability_classification'],
        ];
    }

    public function reload(DockAppointment $appointment): DockAppointment
    {
        return DockAppointment::query()->with(['dock:id,code,name', 'yardMovement.dock:id,code,name', 'dwellLog'])->findOrFail($appointment->id);
    }

    private function movement(DockAppointment $appointment): YardMovement
    {
        return YardMovement::query()->where('dock_appointment_id', $appointment->id)->firstOrFail();
    }

    /**
     * @param  list<AppointmentStatus>  $allowed
     */
    private function assertStatus(DockAppointment $appointment, array $allowed, string $code, string $message): void
    {
        if (! in_array($appointment->status, array_map(static fn (AppointmentStatus $status): string => $status->value, $allowed), true)) {
            throw DockSchedulingException::refuse($code, $message, ['status' => $appointment->status], 409);
        }
    }

    private function assertCheckInAllowed(DockAppointment $appointment): void
    {
        $status = $appointment->status;

        if ($status === AppointmentStatus::Confirmed->value) {
            return;
        }

        $code = match ($status) {
            AppointmentStatus::PendingCarrier->value => 'booking_not_confirmed',
            AppointmentStatus::Cancelled->value, AppointmentStatus::NoShow->value => 'booking_cancelled',
            default => 'already_checked_in',
        };

        throw DockSchedulingException::refuse($code, 'This booking cannot check in.', ['status' => $status], 409);
    }

    /**
     * First free waiting bay (P01, P02, ...) of the warehouse; the numbering goes on past the configured count when the yard is full.
     */
    private function nextWaitingBay(string $warehouseId): string
    {
        $prefix = (string) config('dock_scheduling.waiting_bays.prefix', 'P');
        $count = (int) config('dock_scheduling.waiting_bays.count', 12);

        $taken = YardMovement::query()
            ->whereNotNull('assigned_waiting_bay')
            ->whereNull('called_to_dock_at')
            ->whereNull('gate_exit_at')
            ->whereHas('appointment', static fn ($query) => $query->where('warehouse_id', $warehouseId)->whereIn('status', [AppointmentStatus::CheckedIn->value, AppointmentStatus::InYardQueue->value]))
            ->pluck('assigned_waiting_bay')
            ->all();

        for ($number = 1; $number <= $count; $number++) {
            $bay = $prefix.str_pad((string) $number, 2, '0', STR_PAD_LEFT);

            if (! in_array($bay, $taken, true)) {
                return $bay;
            }
        }

        return $prefix.str_pad((string) (count($taken) + 1), 2, '0', STR_PAD_LEFT);
    }
}
