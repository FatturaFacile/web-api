<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

use Modules\WorkshopTireShop\Domain\Contracts\VehicleRegistryConnector;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleSpec;

/**
 * Built-in registry connector with deterministic Swiss and Italian demo data, so the lookup works out of the box. Answers for any well formed key
 * (Italian plate AA000AA, Swiss plate "TI 123456", VIN, type approval code); the data is not real and is flagged is_mock.
 */
final class LocalMockRegistryConnector implements VehicleRegistryConnector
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

    public function lookup(LookupKey $key): ?VehicleSpec
    {
        return MockVehicleCatalog::find($key);
    }
}
