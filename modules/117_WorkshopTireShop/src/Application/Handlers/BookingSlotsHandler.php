<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Application\Queries\BookingSlotsQuery;
use Modules\WorkshopTireShop\Application\Services\TireReadinessService;
use Modules\WorkshopTireShop\Application\Services\WorkOrderScheduling;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Models\BayProfile;
use Modules\WorkshopTireShop\Models\Vehicle;

/**
 * Free appointment slots of a day: every slot of the opening hours where at least one active bay of the requested type has room (capacity) for the whole
 * duration. For a tire change the answer also carries the readiness of the vehicle's set in the hotel.
 */
final readonly class BookingSlotsHandler
{
    public function __construct(
        private WorkshopBayGateway $bays,
        private WorkOrderScheduling $scheduling,
        private TireReadinessService $readiness,
        private Clock $clock,
    ) {
    }

    /**
     * @return array{date: string, bay_type: string, duration_minutes: int, slots: list<array<string, mixed>>, tire_readiness: array<string, mixed>|null}
     */
    public function handle(BookingSlotsQuery $query): array
    {
        $type = BayType::from($query->bayType);
        $duration = max(5, $query->durationMinutes ?? (int) config('workshop_tire_shop.booking.default_duration_minutes.'.$type->value, 60));
        $step = max(5, (int) config('workshop_tire_shop.booking.slot_minutes', 30));
        $day = $query->date->startOfDay();
        $open = $this->at($day, (string) config('workshop_tire_shop.booking.day_start', '08:00'));
        $close = $this->at($day, (string) config('workshop_tire_shop.booking.day_end', '18:00'));
        $now = $this->clock->now();

        $candidates = [];

        foreach ($this->bays->bays() as $bay) {
            $profile = BayProfile::query()->where('bay_id', $bay['id'])->first();

            if ($bay['is_active'] && ($profile?->bay_type ?? BayType::MECHANIC) === $type) {
                $candidates[] = $bay;
            }
        }

        $slots = [];

        for ($start = $open; $start->addMinutes($duration)->lessThanOrEqualTo($close); $start = $start->addMinutes($step)) {
            if ($start->lessThan($now)) {
                continue;
            }

            $end = $start->addMinutes($duration);
            $free = [];

            foreach ($candidates as $bay) {
                $profile = BayProfile::query()->where('bay_id', $bay['id'])->first();

                if ($this->scheduling->occupancy($bay['id'], $start, $end, null) < max(1, (int) ($profile?->capacity ?? 1))) {
                    $free[] = ['id' => $bay['id'], 'code' => $bay['code'], 'name' => $bay['name']];
                }
            }

            if ($free !== []) {
                $slots[] = ['start' => $start->toIso8601String(), 'end' => $end->toIso8601String(), 'bays' => $free];
            }
        }

        return [
            'date' => $day->toDateString(), 'bay_type' => $type->value, 'duration_minutes' => $duration, 'slots' => $slots,
            'tire_readiness' => $type === BayType::TIRE_CHANGE ? $this->tireReadiness($query) : null,
        ];
    }

    /**
     * @return array<string, mixed>|null
     */
    private function tireReadiness(BookingSlotsQuery $query): ?array
    {
        $vehicle = match (true) {
            $query->vehicleId !== null => Vehicle::query()->find($query->vehicleId),
            $query->plate !== null => Vehicle::query()->where('license_plate', LookupKey::normalize($query->plate))->first(),
            default => null,
        };

        return $vehicle === null ? null : $this->readiness->describe($this->readiness->activeDepositOf((string) $vehicle->id));
    }

    private function at(CarbonImmutable $day, string $time): CarbonImmutable
    {
        [$hour, $minute] = array_map('intval', explode(':', $time));

        return $day->setTime($hour, $minute);
    }
}
