<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleSpec;

/**
 * A vehicle registry or data provider (national registry, Eurotax, DAT, TecDoc). Pluggable and selected by configuration
 * (workshop_tire_shop.connectors.registry.driver).
 */
interface VehicleRegistryConnector
{
    public function name(): string;

    /**
     * Whether the connector has what it needs (credentials) to answer; an unconfigured connector is skipped.
     */
    public function isConfigured(): bool;

    /**
     * The vehicle of the key, or null when the provider does not know it.
     */
    public function lookup(LookupKey $key): ?VehicleSpec;
}
