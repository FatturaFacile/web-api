<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\DockScheduling\Domain\Enums\AppointmentStatus;
use Modules\DockScheduling\Domain\Enums\DockType;
use Modules\DockScheduling\Domain\Services\SlotDurationCalculator;
use Modules\DockScheduling\Exceptions\DockSchedulingException;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\LoadingDock;

/**
 * Slot arithmetic: the duration of a load on a dock, the compatibility of a dock with the cargo (cold chain, equipment), the open windows of a day (operating
 * hours minus breaks), the bookings that hold them (with the buffer between two trucks) and the slots left.
 */
final class AvailabilityService
{
    public function __construct(private readonly SlotDurationCalculator $calculator, private readonly DockService $docks) {}

    /**
     * @return array{duration_minutes: int, base_minutes: float, pallet_minutes: float, parcel_minutes: float, capacity_floor_minutes: int, rounded_to_grid: bool, grid_minutes: int}
     */
    public function estimate(?LoadingDock $dock, int $pallets, int $parcels): array
    {
        return $this->calculator->calculate($pallets, $parcels, $this->docks->rulesOf($dock), $dock?->hourly_capacity_pallets);
    }

    /**
     * A dock takes the cargo when it is active, a cold chain load goes to a cold storage door and every special equipment asked for is available at the dock.
     *
     * @param  list<string>  $equipment
     */
    public function isCompatible(LoadingDock $dock, bool $coldChain, array $equipment): bool
    {
        if (! $dock->is_active) {
            return false;
        }

        if ($coldChain && $dock->dock_type !== DockType::ColdStorage->value) {
            return false;
        }

        return array_diff($equipment, (array) ($dock->required_equipment ?? [])) === [];
    }

    public function day(string $date): CarbonImmutable
    {
        return CarbonImmutable::createFromFormat('Y-m-d', $date, (string) config('app.timezone'))->startOfDay();
    }

    /**
     * Operating windows of the dock on the day: opening hours minus the breaks.
     *
     * @return list<array{0: CarbonImmutable, 1: CarbonImmutable}>
     */
    public function openWindows(LoadingDock $dock, CarbonImmutable $day): array
    {
        $hours = (array) ($dock->operating_hours ?? config('dock_scheduling.default_operating_hours'));
        $weekday = (array) (($hours['weekly'] ?? [])[(string) $day->dayOfWeekIso] ?? []);

        if ($weekday === [] || empty($weekday['open']) || empty($weekday['close'])) {
            return [];
        }

        $open = $this->at($day, (string) $weekday['open']);
        $close = $this->at($day, (string) $weekday['close']);
        $windows = [[$open, $close]];

        foreach ((array) ($weekday['breaks'] ?? []) as $break) {
            $breakStart = $this->at($day, (string) ($break['start'] ?? ''));
            $breakEnd = $this->at($day, (string) ($break['end'] ?? ''));
            $next = [];

            foreach ($windows as [$from, $to]) {
                if ($breakEnd <= $from || $breakStart >= $to) {
                    $next[] = [$from, $to];

                    continue;
                }

                if ($breakStart > $from) {
                    $next[] = [$from, $breakStart];
                }

                if ($breakEnd < $to) {
                    $next[] = [$breakEnd, $to];
                }
            }

            $windows = $next;
        }

        return array_values(array_filter($windows, static fn (array $window): bool => $window[1] > $window[0]));
    }

    public function bufferMinutes(LoadingDock $dock): int
    {
        $hours = (array) ($dock->operating_hours ?? []);

        return max(0, (int) ($hours['buffer_minutes'] ?? config('dock_scheduling.default_operating_hours.buffer_minutes')));
    }

    /**
     * Appointments that hold a slot on the dock on the day.
     *
     * @return Collection<int, DockAppointment>
     */
    public function bookings(LoadingDock $dock, CarbonImmutable $day, ?string $excludeId = null): Collection
    {
        return DockAppointment::query()
            ->where('loading_dock_id', $dock->id)
            ->whereIn('status', AppointmentStatus::slotHolding())
            ->where('scheduled_start_at', '<', $day->addDay())
            ->where('scheduled_end_at', '>', $day)
            ->when($excludeId !== null, static fn ($query) => $query->where('id', '!=', $excludeId))
            ->orderBy('scheduled_start_at')
            ->get();
    }

    /**
     * Start times (on the grid of the dock) at which a load of `$duration` minutes fits in an open window without touching a booking or its buffer.
     *
     * @return list<array{0: CarbonImmutable, 1: CarbonImmutable}>
     */
    public function slots(LoadingDock $dock, CarbonImmutable $day, int $duration, ?string $excludeId = null): array
    {
        $grid = max(1, (int) ($this->docks->rulesOf($dock)['grid_minutes'] ?? 15));
        $bookings = $this->bookings($dock, $day, $excludeId);
        $buffer = $this->bufferMinutes($dock);
        $now = CarbonImmutable::now();
        $slots = [];

        foreach ($this->openWindows($dock, $day) as [$from, $to]) {
            for ($start = $from; $start->addMinutes($duration) <= $to; $start = $start->addMinutes($grid)) {
                $end = $start->addMinutes($duration);

                if ($start < $now || $this->collides($bookings, $start, $end, $buffer)) {
                    continue;
                }

                $slots[] = [$start, $end];
            }
        }

        return $slots;
    }

    /**
     * Free windows per dock for the calendar: the open windows, the slots left for the load and the bookings of the day.
     *
     * @param  array<string, mixed>  $filters  date, loading_dock_id, warehouse_id, pallet_count, parcel_count, requires_cold_chain, equipment, exclude_appointment_id
     * @return array<string, mixed>
     */
    public function matrix(array $filters): array
    {
        $day = $this->day((string) $filters['date']);
        $pallets = (int) ($filters['pallet_count'] ?? 0);
        $parcels = (int) ($filters['parcel_count'] ?? 0);
        $cold = (bool) ($filters['requires_cold_chain'] ?? false);
        $equipment = array_values(array_map('strval', (array) ($filters['equipment'] ?? [])));
        $exclude = isset($filters['exclude_appointment_id']) ? (string) $filters['exclude_appointment_id'] : null;

        $docks = $this->docks->all(['warehouse_id' => $filters['warehouse_id'] ?? null, 'is_active' => true])
            ->when(! empty($filters['loading_dock_id']), static fn ($docks) => $docks->where('id', $filters['loading_dock_id']))
            ->filter(fn (LoadingDock $dock): bool => $this->isCompatible($dock, $cold, $equipment));

        $first = $docks->first();
        $rows = [];
        $duration = $this->estimate($first, $pallets, $parcels)['duration_minutes'];

        foreach ($docks as $dock) {
            $dockDuration = $this->estimate($dock, $pallets, $parcels)['duration_minutes'];
            $rows[] = [
                'dock' => ['id' => $dock->id, 'code' => $dock->code, 'name' => $dock->name, 'dock_type' => $dock->dock_type],
                'duration_minutes' => $dockDuration,
                'open_windows' => array_map(static fn (array $window): array => ['start' => $window[0]->toIso8601String(), 'end' => $window[1]->toIso8601String()], $this->openWindows($dock, $day)),
                'slots' => array_map(static fn (array $slot): array => ['start' => $slot[0]->toIso8601String(), 'end' => $slot[1]->toIso8601String()], $this->slots($dock, $day, $dockDuration, $exclude)),
                'bookings' => $this->bookings($dock, $day, $exclude)->map(static fn (DockAppointment $booking): array => [
                    'id' => $booking->id,
                    'start' => $booking->scheduled_start_at?->toIso8601String(),
                    'end' => $booking->scheduled_end_at?->toIso8601String(),
                    'status' => $booking->status,
                ])->values()->all(),
            ];
        }

        return ['date' => $day->toDateString(), 'duration_minutes' => $duration, 'docks' => $rows];
    }

    /**
     * Refuses a slot that is outside the operating hours of the dock or overlaps another booking (buffer included). Call it inside the transaction that
     * holds the lock of the dock (TransactionLock) so that two requests cannot take the same slot.
     */
    public function assertFree(LoadingDock $dock, CarbonImmutable $start, CarbonImmutable $end, ?string $excludeId = null): void
    {
        $inside = false;

        foreach ($this->openWindows($dock, $start->startOfDay()) as [$from, $to]) {
            if ($start >= $from && $end <= $to) {
                $inside = true;

                break;
            }
        }

        if (! $inside) {
            throw DockSchedulingException::refuse('outside_operating_hours', 'The slot is outside the operating hours of the dock.', ['dock' => $dock->code], 422);
        }

        if ($this->collides($this->bookings($dock, $start->startOfDay(), $excludeId), $start, $end, $this->bufferMinutes($dock))) {
            throw DockSchedulingException::refuse('slot_unavailable', 'The slot has just been taken.', ['dock' => $dock->code], 409);
        }
    }

    /**
     * @param  Collection<int, DockAppointment>  $bookings
     */
    private function collides(Collection $bookings, CarbonImmutable $start, CarbonImmutable $end, int $buffer): bool
    {
        return $bookings->contains(static function (DockAppointment $booking) use ($start, $end, $buffer): bool {
            if ($booking->scheduled_start_at === null || $booking->scheduled_end_at === null) {
                return false;
            }

            return $start < $booking->scheduled_end_at->toImmutable()->addMinutes($buffer) && $end > $booking->scheduled_start_at->toImmutable()->subMinutes($buffer);
        });
    }

    private function at(CarbonImmutable $day, string $time): CarbonImmutable
    {
        [$hour, $minute] = array_pad(explode(':', $time), 2, '0');

        return $day->setTime((int) $hour, (int) $minute);
    }
}
