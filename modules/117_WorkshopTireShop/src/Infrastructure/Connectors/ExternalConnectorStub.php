<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

use Illuminate\Support\Facades\Log;
use Modules\WorkshopTireShop\Domain\Contracts\PartsCatalogConnector;
use Modules\WorkshopTireShop\Domain\Contracts\VehicleRegistryConnector;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleSpec;

/**
 * Stub of a commercial provider (TecDoc, Eurotax, DAT). It is "configured" when an API key and a base URL are set, but this release ships no provider
 * protocol: a configured stub logs the request and answers nothing, so the lookup falls back to the next connector (the built-in one by default). A real
 * provider replaces the subclass and binds it in the service provider; the contracts do not change.
 */
abstract class ExternalConnectorStub implements PartsCatalogConnector, VehicleRegistryConnector
{
    /**
     * Key of workshop_tire_shop.connectors.<key>.
     */
    abstract protected function configKey(): string;

    public function name(): string
    {
        return $this->configKey();
    }

    public function isConfigured(): bool
    {
        return (string) config('workshop_tire_shop.connectors.'.$this->configKey().'.api_key') !== ''
            && (string) config('workshop_tire_shop.connectors.'.$this->configKey().'.base_url') !== '';
    }

    public function lookup(LookupKey $key): ?VehicleSpec
    {
        Log::info('Workshop tire shop connector stub: registry lookup not implemented.', ['connector' => $this->configKey(), 'key_type' => $key->type->value]);

        return null;
    }

    public function approvedTireSizes(VehicleSpec $vehicle): array
    {
        Log::info('Workshop tire shop connector stub: parts catalogue lookup not implemented.', ['connector' => $this->configKey()]);

        return [];
    }
}
