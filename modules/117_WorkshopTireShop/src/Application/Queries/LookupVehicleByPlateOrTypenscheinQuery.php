<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Queries;

/**
 * Looks a vehicle up by license plate, VIN or Typenschein (type approval code) through the registry connectors, with the local cache.
 */
final readonly class LookupVehicleByPlateOrTypenscheinQuery
{
    /**
     * @param  string|null  $type  plate, vin or type_approval; detected from the value when null
     */
    public function __construct(public string $query, public ?string $type = null, public bool $refresh = false)
    {
    }
}
