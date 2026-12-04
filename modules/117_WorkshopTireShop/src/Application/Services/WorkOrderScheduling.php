<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Models\BayProfile;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Overlap rules of the work orders: a bay holds as many work orders (and workshop job slots) at the same time as its capacity, a courtesy car one.
 * Only the orders that still hold their resources (booked, checked in, in progress) count. Must run inside the transaction that saves the work order.
 */
final readonly class WorkOrderScheduling
{
    public function __construct(private WorkshopBayGateway $bays)
    {
    }

    /**
     * @throws WorkshopTireShopException bay_not_found, bay_inactive, bay_overlap
     */
    public function assertBayAvailable(?string $bayId, ?CarbonImmutable $start, ?CarbonImmutable $end, ?string $ignoreOrderId = null): void
    {
        if ($bayId === null) {
            return;
        }

        $bay = $this->bays->find($bayId) ?? throw WorkshopTireShopException::because('bay_not_found', [], 404);

        if (! $bay['is_active']) {
            throw WorkshopTireShopException::because('bay_inactive', ['bay' => $bay['code']], 409);
        }

        if ($start === null || $end === null) {
            return;
        }

        if ($this->occupancy($bayId, $start, $end, $ignoreOrderId) >= $this->capacity($bayId, true)) {
            throw WorkshopTireShopException::because('bay_overlap', ['bay' => $bay['code']], 409);
        }
    }

    /**
     * @throws WorkshopTireShopException courtesy_car_is_vehicle, courtesy_car_needs_schedule, courtesy_car_unavailable
     */
    public function assertCourtesyCarAvailable(?string $carId, string $vehicleId, ?CarbonImmutable $start, ?CarbonImmutable $end, ?string $ignoreOrderId = null): void
    {
        if ($carId === null) {
            return;
        }

        if ($carId === $vehicleId) {
            throw WorkshopTireShopException::because('courtesy_car_is_vehicle');
        }

        $car = Vehicle::query()->findOrFail($carId);

        if ($start === null || $end === null) {
            throw WorkshopTireShopException::because('courtesy_car_needs_schedule');
        }

        $taken = WorkOrder::query()
            ->where('courtesy_car_vehicle_id', $carId)
            ->whereIn('status', WorkOrderStatus::holdingValues())
            ->when($ignoreOrderId !== null, static fn ($query) => $query->whereKeyNot($ignoreOrderId))
            ->where('scheduled_start', '<', $end)
            ->where('scheduled_end', '>', $start)
            ->exists();

        if ($taken) {
            throw WorkshopTireShopException::because('courtesy_car_unavailable', ['plate' => $car->license_plate], 409);
        }
    }

    /**
     * The first active bay of the type that is free for the window; null when every bay is taken.
     *
     * @return array{id: string, code: string, name: string, is_active: bool}|null
     */
    public function freeBay(BayType $type, CarbonImmutable $start, CarbonImmutable $end): ?array
    {
        foreach ($this->bays->bays() as $bay) {
            $profile = BayProfile::query()->where('bay_id', $bay['id'])->first();

            if (! $bay['is_active'] || ($profile?->bay_type ?? BayType::MECHANIC) !== $type) {
                continue;
            }

            if ($this->occupancy($bay['id'], $start, $end, null) < max(1, (int) ($profile?->capacity ?? 1))) {
                return $bay;
            }
        }

        return null;
    }

    /**
     * Work orders and workshop job slots on the bay in the window.
     */
    public function occupancy(string $bayId, CarbonImmutable $start, CarbonImmutable $end, ?string $ignoreOrderId): int
    {
        $orders = WorkOrder::query()
            ->where('bay_id', $bayId)
            ->whereIn('status', WorkOrderStatus::holdingValues())
            ->when($ignoreOrderId !== null, static fn ($query) => $query->whereKeyNot($ignoreOrderId))
            ->where('scheduled_start', '<', $end)
            ->where('scheduled_end', '>', $start)
            ->count();

        return $orders + $this->bays->externalSlots($bayId, $start, $end);
    }

    /**
     * Capacity of the bay (its profile; one when it has none). The profile row is locked inside the transaction so two bookings of the last place cannot both
     * pass the check.
     */
    public function capacity(string $bayId, bool $lock = false): int
    {
        $query = BayProfile::query()->where('bay_id', $bayId);

        if ($lock) {
            $query->lockForUpdate();
        }

        return max(1, (int) ($query->first()?->capacity ?? 1));
    }
}
