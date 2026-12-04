<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;

/**
 * What the inspection rules need to know about a vehicle.
 */
final readonly class VehicleFacts
{
    public function __construct(public VehicleClass $vehicleClass, public ?CarbonImmutable $firstRegistrationDate) {}
}
