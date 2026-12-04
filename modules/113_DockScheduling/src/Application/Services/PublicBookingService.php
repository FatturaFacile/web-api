<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\DockScheduling\Domain\Enums\AppointmentStatus;
use Modules\DockScheduling\Exceptions\DockSchedulingException;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\LoadingDock;

/**
 * The self-booking portal of the carrier: the context of the appointment, the free slots of a day on the compatible docks, the confirmation with plates and
 * driver data (double booking is prevented by the lock of the dock) and the yard access pass with its QR code.
 */
final class PublicBookingService
{
    public function __construct(
        private readonly AvailabilityService $availability,
        private readonly AppointmentService $appointments,
        private readonly BookingLinkService $links,
        private readonly DockService $docks,
        private readonly DockSchedulingDictionary $dictionary,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function page(DockAppointment $appointment, ?string $date): array
    {
        $this->assertOpen($appointment);
        $horizon = (int) config('dock_scheduling.portal_horizon_days', 30);
        $day = $date !== null && $date !== '' ? $this->availability->day($date) : null;
        $slots = [];

        if ($day === null) {
            $start = CarbonImmutable::today((string) config('app.timezone'));

            for ($offset = 0; $offset <= $horizon && $slots === []; $offset++) {
                $day = $start->addDays($offset);
                $slots = $this->slotsOf($appointment, $day);
            }

            $day ??= $start;
        } else {
            $slots = $this->slotsOf($appointment, $day);
        }

        $warehouse = $appointment->warehouse;

        return [
            'appointment' => $this->summary($appointment),
            'warehouse' => ['name' => $warehouse?->name, 'address' => $warehouse?->address],
            'date' => $day->toDateString(),
            'slots' => $slots,
            'expires_at' => $appointment->token_expires_at?->toIso8601String(),
            'confirmed' => $appointment->status === AppointmentStatus::Confirmed->value,
            'languages' => (array) config('dock_scheduling.languages'),
        ];
    }

    /**
     * @param  array<string, mixed>  $data  slot_start, dock_id, tractor_plate, trailer_plate, driver_name, driver_phone, driver_email, driver_language, carrier_company_name
     * @return array<string, mixed> the pass
     */
    public function confirm(DockAppointment $appointment, array $data): array
    {
        $this->assertOpen($appointment);
        $start = CarbonImmutable::parse((string) $data['slot_start'])->setTimezone((string) config('app.timezone'));

        DB::transaction(function () use ($appointment, $data, $start): void {
            $appointment->fill(array_intersect_key($data, array_flip(['tractor_plate', 'trailer_plate', 'driver_name', 'driver_phone', 'driver_email', 'driver_language', 'carrier_company_name'])));
            $dock = $this->pickDock($appointment, $start, isset($data['dock_id']) ? (string) $data['dock_id'] : null);
            $this->appointments->assignSlot($appointment, $dock, $start);
        });

        return $this->pass($appointment->refresh());
    }

    /**
     * @return array<string, mixed>
     */
    public function pass(DockAppointment $appointment): array
    {
        if ($appointment->status === AppointmentStatus::PendingCarrier->value || $appointment->qr_access_code === null) {
            throw DockSchedulingException::refuse('booking_not_confirmed', 'Confirm the slot to get the pass.', [], 409);
        }

        $appointment->loadMissing(['dock:id,code,name', 'warehouse:id,name,address']);
        $qr = $this->links->qrImage((string) $appointment->qr_access_code);
        $instructions = [];

        for ($i = 1; $i <= 3; $i++) {
            $instructions[] = $this->dictionary->text($appointment->driver_language, 'DOCK_SCHEDULING.MSG.PASS_INSTRUCTION_'.$i);
        }

        return [
            'booking_reference' => $appointment->booking_reference,
            'qr_access_code' => $appointment->qr_access_code,
            'qr_svg' => $qr['svg'],
            'qr_data_uri' => $qr['data_uri'],
            'warehouse' => ['name' => $appointment->warehouse?->name, 'address' => $appointment->warehouse?->address],
            'dock' => $appointment->dock === null ? null : ['code' => $appointment->dock->code, 'name' => $appointment->dock->name],
            'scheduled_start_at' => $appointment->scheduled_start_at?->toIso8601String(),
            'scheduled_end_at' => $appointment->scheduled_end_at?->toIso8601String(),
            'tractor_plate' => $appointment->tractor_plate,
            'trailer_plate' => $appointment->trailer_plate,
            'driver_name' => $appointment->driver_name,
            'carrier_company_name' => $appointment->carrier_company_name,
            'status' => $appointment->status,
            'instructions' => $instructions,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function summary(DockAppointment $appointment): array
    {
        return [
            'booking_reference' => $appointment->booking_reference,
            'status' => $appointment->status,
            'reference_type' => $appointment->reference_type,
            'reference_number' => $appointment->reference_number,
            'pallet_count' => (int) $appointment->pallet_count,
            'parcel_count' => (int) $appointment->parcel_count,
            'requires_cold_chain' => (bool) $appointment->requires_cold_chain,
            'calculated_duration_minutes' => (int) $appointment->calculated_duration_minutes,
            'carrier_company_name' => $appointment->carrier_company_name,
            'tractor_plate' => $appointment->tractor_plate,
            'trailer_plate' => $appointment->trailer_plate,
            'driver_name' => $appointment->driver_name,
            'driver_phone' => $appointment->driver_phone,
            'driver_email' => $appointment->driver_email,
            'driver_language' => $appointment->driver_language,
            'scheduled_start_at' => $appointment->scheduled_start_at?->toIso8601String(),
            'scheduled_end_at' => $appointment->scheduled_end_at?->toIso8601String(),
            'loading_dock_id' => $appointment->loading_dock_id,
        ];
    }

    /**
     * Free slots of the day on every compatible dock of the warehouse, one entry per start time (the first dock that is free then).
     *
     * @return list<array{dock_id: string, dock_code: string, start: string, end: string}>
     */
    private function slotsOf(DockAppointment $appointment, CarbonImmutable $day): array
    {
        $byStart = [];

        foreach ($this->compatibleDocks($appointment) as $dock) {
            $duration = $this->availability->estimate($dock, (int) $appointment->pallet_count, (int) $appointment->parcel_count)['duration_minutes'];

            foreach ($this->availability->slots($dock, $day, $duration, (string) $appointment->id) as [$start, $end]) {
                $key = $start->toIso8601String();
                $byStart[$key] ??= ['dock_id' => (string) $dock->id, 'dock_code' => $dock->code, 'start' => $key, 'end' => $end->toIso8601String()];
            }
        }

        ksort($byStart);

        return array_values($byStart);
    }

    /**
     * @return list<LoadingDock>
     */
    private function compatibleDocks(DockAppointment $appointment): array
    {
        $equipment = array_values(array_map('strval', (array) ($appointment->special_equipment_needed ?? [])));

        return $this->docks->all(['warehouse_id' => (string) $appointment->warehouse_id, 'is_active' => true])
            ->filter(fn (LoadingDock $dock): bool => $this->availability->isCompatible($dock, (bool) $appointment->requires_cold_chain, $equipment))
            ->values()
            ->all();
    }

    private function pickDock(DockAppointment $appointment, CarbonImmutable $start, ?string $dockId): LoadingDock
    {
        $docks = $this->compatibleDocks($appointment);

        if ($dockId !== null) {
            $docks = array_values(array_filter($docks, static fn (LoadingDock $dock): bool => (string) $dock->id === $dockId));
        }

        foreach ($docks as $dock) {
            $duration = $this->availability->estimate($dock, (int) $appointment->pallet_count, (int) $appointment->parcel_count)['duration_minutes'];

            foreach ($this->availability->slots($dock, $start->startOfDay(), $duration, (string) $appointment->id) as [$from]) {
                if ($from->equalTo($start)) {
                    return $dock;
                }
            }
        }

        throw DockSchedulingException::refuse('slot_unavailable', 'The slot is no longer available.', [], 409);
    }

    private function assertOpen(DockAppointment $appointment): void
    {
        if (in_array($appointment->status, [AppointmentStatus::Cancelled->value, AppointmentStatus::NoShow->value], true)) {
            throw DockSchedulingException::refuse('booking_cancelled', 'This booking has been cancelled.', [], 410);
        }

        if (! in_array($appointment->status, [AppointmentStatus::PendingCarrier->value, AppointmentStatus::Confirmed->value], true)) {
            throw DockSchedulingException::refuse('appointment_locked', 'The truck is already at the gate: the appointment cannot be changed.', [], 409);
        }
    }
}
