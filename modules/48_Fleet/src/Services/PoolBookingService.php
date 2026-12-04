<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Fleet\Fiscal\Enums\PoolBookingStatus;
use Modules\Fleet\Models\FleetPoolBooking;
use Modules\Fleet\Models\FleetVehicle;
use Modules\HumanResources\Models\Employee;

/**
 * Booking of the pool vehicles. A pool vehicle cannot be booked twice for overlapping periods; the booking goes booked, in progress
 * (the odometer at the start is recorded with the damage check), completed (the odometer at the return is recorded), or is cancelled
 * before it starts. The odometer readings join the odometer timeline of the vehicle, which never goes down.
 */
final readonly class PoolBookingService
{
    public function __construct(private FleetOdometerService $odometer) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function book(string $tenantId, array $data): FleetPoolBooking
    {
        return DB::transaction(function () use ($tenantId, $data): FleetPoolBooking {
            $vehicle = $this->odometer->lockVehicle((string) $data['vehicle_id']);
            $start = Carbon::parse((string) $data['start_datetime']);
            $end = Carbon::parse((string) $data['end_datetime']);

            if ($vehicle->status !== FleetVehicle::Pool) {
                throw ValidationException::withMessages(['vehicle_id' => [__('fleet_fiscal_errors.pool.not_pool')]]);
            }

            if ($end->lte($start)) {
                throw ValidationException::withMessages(['end_datetime' => [__('fleet_fiscal_errors.pool.end_before_start')]]);
            }

            if (! Employee::query()->whereKey($data['employee_id'])->where('tenant_id', $tenantId)->exists()) {
                throw ValidationException::withMessages(['employee_id' => [__('fleet_errors.assignment.employee_missing')]]);
            }

            $this->assertFree($vehicle->id, $start, $end, null);

            return FleetPoolBooking::create([
                'tenant_id' => $tenantId,
                'vehicle_id' => $vehicle->id,
                'employee_id' => $data['employee_id'],
                'start_datetime' => $start,
                'end_datetime' => $end,
                'purpose' => $data['purpose'] ?? null,
                'status' => PoolBookingStatus::Booked->value,
            ])->refresh();
        });
    }

    /**
     * The employee takes the vehicle: the odometer at the start and the damage check are recorded.
     *
     * @param  array<string, mixed>  $data
     */
    public function start(FleetPoolBooking $booking, array $data): FleetPoolBooking
    {
        return DB::transaction(function () use ($booking, $data): FleetPoolBooking {
            $vehicle = $this->odometer->lockVehicle($booking->vehicle_id);
            $locked = FleetPoolBooking::query()->whereKey($booking->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== PoolBookingStatus::Booked->value) {
                throw ValidationException::withMessages(['status' => [__('fleet_fiscal_errors.pool.cannot_start', ['status' => $locked->status])]]);
            }

            $startKm = (int) ($data['start_odometer_km'] ?? $vehicle->odometer_km);
            $now = now();
            $this->odometer->assertReading($vehicle, $now->copy()->startOfDay(), $startKm, 'start_odometer_km', FleetPoolBooking::class, $locked->id);

            $locked->update([
                'status' => PoolBookingStatus::InProgress->value,
                'start_odometer_km' => $startKm,
                'started_at' => $now,
                'damage_check_notes' => $data['damage_check_notes'] ?? $locked->damage_check_notes,
            ]);
            $this->odometer->raise($vehicle, $startKm);

            return $locked->refresh();
        });
    }

    /**
     * The employee returns the vehicle: the odometer at the return must not be below the one at the start.
     *
     * @param  array<string, mixed>  $data
     */
    public function complete(FleetPoolBooking $booking, array $data): FleetPoolBooking
    {
        return DB::transaction(function () use ($booking, $data): FleetPoolBooking {
            $current = FleetPoolBooking::query()->whereKey($booking->id)->lockForUpdate()->firstOrFail();

            if ($current->status === PoolBookingStatus::Booked->value) {
                if (! isset($data['start_odometer_km'])) {
                    throw ValidationException::withMessages(['start_odometer_km' => [__('fleet_fiscal_errors.pool.start_odometer_required')]]);
                }

                $current = $this->start($current, ['start_odometer_km' => $data['start_odometer_km'], 'damage_check_notes' => $data['damage_check_notes'] ?? null]);
            }

            if ($current->status !== PoolBookingStatus::InProgress->value) {
                throw ValidationException::withMessages(['status' => [__('fleet_fiscal_errors.pool.cannot_complete', ['status' => $current->status])]]);
            }

            $vehicle = $this->odometer->lockVehicle($current->vehicle_id);
            $endKm = (int) $data['end_odometer_km'];

            if ($endKm < (int) $current->start_odometer_km) {
                throw ValidationException::withMessages(['end_odometer_km' => [__('fleet_fiscal_errors.pool.end_odometer_low', ['start' => $current->start_odometer_km])]]);
            }

            $now = now();
            $this->odometer->assertReading($vehicle, $now->copy()->startOfDay(), $endKm, 'end_odometer_km', FleetPoolBooking::class, $current->id);

            $current->update([
                'status' => PoolBookingStatus::Completed->value,
                'end_odometer_km' => $endKm,
                'completed_at' => $now,
                'damage_check_notes' => $data['damage_check_notes'] ?? $current->damage_check_notes,
            ]);
            $this->odometer->raise($vehicle, $endKm);

            return $current->refresh();
        });
    }

    public function cancel(FleetPoolBooking $booking): FleetPoolBooking
    {
        return DB::transaction(function () use ($booking): FleetPoolBooking {
            $locked = FleetPoolBooking::query()->whereKey($booking->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== PoolBookingStatus::Booked->value) {
                throw ValidationException::withMessages(['status' => [__('fleet_fiscal_errors.pool.cannot_cancel', ['status' => $locked->status])]]);
            }

            $locked->update(['status' => PoolBookingStatus::Cancelled->value]);

            return $locked->refresh();
        });
    }

    /**
     * The pool vehicles with the bookings that overlap the window, and whether each is free for all of it.
     *
     * @return list<array{vehicle: FleetVehicle, is_available: bool, bookings: list<FleetPoolBooking>}>
     */
    public function availability(string $tenantId, Carbon $from, Carbon $to): array
    {
        $vehicles = FleetVehicle::query()->where('tenant_id', $tenantId)->where('status', FleetVehicle::Pool)->orderBy('license_plate')->get();
        $bookings = FleetPoolBooking::query()
            ->with('employee')
            ->where('tenant_id', $tenantId)
            ->whereIn('status', $this->activeStatuses())
            ->where('start_datetime', '<', $to)
            ->where('end_datetime', '>', $from)
            ->orderBy('start_datetime')
            ->get()
            ->groupBy('vehicle_id');

        return $vehicles->map(static fn (FleetVehicle $vehicle): array => [
            'vehicle' => $vehicle,
            'is_available' => ! $bookings->has($vehicle->id),
            'bookings' => ($bookings->get($vehicle->id) ?? collect())->values()->all(),
        ])->values()->all();
    }

    private function assertFree(string $vehicleId, Carbon $start, Carbon $end, ?string $ignoreId): void
    {
        $conflict = FleetPoolBooking::query()
            ->where('vehicle_id', $vehicleId)
            ->whereIn('status', $this->activeStatuses())
            ->when($ignoreId !== null, static fn ($query) => $query->whereKeyNot($ignoreId))
            ->where('start_datetime', '<', $end)
            ->where('end_datetime', '>', $start)
            ->orderBy('start_datetime')
            ->first();

        if ($conflict !== null) {
            throw ValidationException::withMessages(['start_datetime' => [__('fleet_fiscal_errors.pool.overlap', [
                'from' => $conflict->start_datetime->format('Y-m-d H:i'),
                'to' => $conflict->end_datetime->format('Y-m-d H:i'),
            ])]]);
        }
    }

    /**
     * @return list<string>
     */
    private function activeStatuses(): array
    {
        return [PoolBookingStatus::Booked->value, PoolBookingStatus::InProgress->value];
    }
}
