<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleSpec;

/**
 * A parts catalogue (TecDoc, Eurotax, DAT). Pluggable and selected by configuration (workshop_tire_shop.connectors.parts.driver).
 */
interface PartsCatalogConnector
{
    public function name(): string;

    public function isConfigured(): bool;

    /**
     * The tire sizes homologated for the vehicle (205/55 R16 91V).
     *
     * @return list<string>
     */
    public function approvedTireSizes(VehicleSpec $vehicle): array;
}
