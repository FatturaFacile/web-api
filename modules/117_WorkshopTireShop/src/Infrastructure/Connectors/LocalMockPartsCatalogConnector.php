<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

use Modules\WorkshopTireShop\Domain\Contracts\PartsCatalogConnector;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleSpec;

/**
 * Built-in parts catalogue with the homologated tire sizes of the demo vehicles (deterministic, not real catalogue data).
 */
final class LocalMockPartsCatalogConnector implements PartsCatalogConnector
{
    public const string Name = 'local_mock';

    public function name(): string
    {
        return self::Name;
    }

    public function isConfigured(): bool
    {
        return true;
    }

    public function approvedTireSizes(VehicleSpec $vehicle): array
    {
        return MockVehicleCatalog::tireSizes($vehicle);
    }
}
