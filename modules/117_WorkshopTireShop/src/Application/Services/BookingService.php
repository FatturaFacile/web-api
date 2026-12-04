<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Application\Commands\CreateOrUpdateWorkshopWorkOrderCommand;
use Modules\WorkshopTireShop\Application\Handlers\CreateOrUpdateWorkshopWorkOrderHandler;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Models\BayProfile;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Online booking: books a bay slot as a work order. The vehicle is given by id or by plate (a plate coming from a reminder link carries its signed token,
 * which is verified), the bay is the requested one or the first free bay of the type. For a tire change the work order handler requests the picking of the
 * set stored in the hotel and the answer carries the tire readiness.
 */
final readonly class BookingService
{
    public function __construct(
        private CreateOrUpdateWorkshopWorkOrderHandler $handler,
        private WorkOrderScheduling $scheduling,
        private BookingLinkSigner $signer,
    ) {
    }

    /**
     * @param  array<string, mixed>  $data  vehicle_id or plate, bay_type, start, duration_minutes, bay_id, notes, courtesy_car_vehicle_id, link_token
     * @return array{order: WorkOrder, tire_readiness: array<string, mixed>, warnings: list<array<string, mixed>>}
     */
    public function book(array $data, ?string $userId): array
    {
        $vehicle = $this->vehicle($data);
        $type = BayType::from((string) $data['bay_type']);
        $start = CarbonImmutable::parse((string) $data['start'])->setTimezone((string) config('app.timezone', 'UTC'));
        $duration = max(5, (int) ($data['duration_minutes'] ?? config('workshop_tire_shop.booking.default_duration_minutes.'.$type->value, 60)));
        $end = $start->addMinutes($duration);

        if (isset($data['bay_id'])) {
            $profile = BayProfile::query()->where('bay_id', (string) $data['bay_id'])->first();

            if (($profile?->bay_type ?? BayType::MECHANIC) !== $type) {
                throw WorkshopTireShopException::because('bay_type_mismatch');
            }

            $bayId = (string) $data['bay_id'];
        } else {
            $bayId = $this->scheduling->freeBay($type, $start, $end)['id'] ?? throw WorkshopTireShopException::because('no_bay_available', [], 409);
        }

        return $this->handler->handle(new CreateOrUpdateWorkshopWorkOrderCommand(null, [
            'vehicle_id' => (string) $vehicle->id,
            'bay_id' => $bayId,
            'service_kind' => $type->value,
            'scheduled_start' => $start->toDateTimeString(),
            'scheduled_end' => $end->toDateTimeString(),
            'notes' => $data['notes'] ?? null,
            'courtesy_car_vehicle_id' => $data['courtesy_car_vehicle_id'] ?? null,
        ], $userId));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function vehicle(array $data): Vehicle
    {
        if (isset($data['vehicle_id'])) {
            return Vehicle::query()->findOrFail((string) $data['vehicle_id']);
        }

        $plate = LookupKey::normalize((string) ($data['plate'] ?? ''));

        if (isset($data['link_token']) && ! $this->signer->verify($plate, (string) $data['link_token'])) {
            throw WorkshopTireShopException::because('booking_link_invalid', [], 403);
        }

        return Vehicle::query()->where('license_plate', $plate)->first() ?? throw WorkshopTireShopException::because('vehicle_not_found', [], 404);
    }
}
