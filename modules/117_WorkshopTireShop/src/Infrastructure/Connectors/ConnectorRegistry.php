<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

use Modules\WorkshopTireShop\Domain\Contracts\PartsCatalogConnector;
use Modules\WorkshopTireShop\Domain\Contracts\VehicleRegistryConnector;

/**
 * The registry and parts connectors selected by configuration (workshop_tire_shop.connectors.*.driver), in the order they are asked: the selected driver
 * first, then the built-in one when fallback_to_mock is on. A connector that is not configured is skipped.
 */
final readonly class ConnectorRegistry
{
    public function __construct(
        private LocalMockRegistryConnector $mockRegistry,
        private LocalMockPartsCatalogConnector $mockParts,
        private TecDocConnector $tecdoc,
        private EurotaxConnector $eurotax,
        private DatConnector $dat,
    ) {
    }

    /**
     * @return list<VehicleRegistryConnector>
     */
    public function registryChain(): array
    {
        $selected = match ((string) config('workshop_tire_shop.connectors.registry.driver', 'local_mock')) {
            'tecdoc' => $this->tecdoc,
            'eurotax' => $this->eurotax,
            'dat' => $this->dat,
            default => $this->mockRegistry,
        };

        $chain = [$selected];

        if ((bool) config('workshop_tire_shop.connectors.registry.fallback_to_mock', true) && $selected !== $this->mockRegistry) {
            $chain[] = $this->mockRegistry;
        }

        return array_values(array_filter($chain, static fn (VehicleRegistryConnector $connector): bool => $connector->isConfigured()));
    }

    /**
     * @return list<PartsCatalogConnector>
     */
    public function partsChain(): array
    {
        $selected = match ((string) config('workshop_tire_shop.connectors.parts.driver', 'local_mock')) {
            'tecdoc' => $this->tecdoc,
            'eurotax' => $this->eurotax,
            'dat' => $this->dat,
            default => $this->mockParts,
        };

        $chain = [$selected];

        if ((bool) config('workshop_tire_shop.connectors.parts.fallback_to_mock', true) && $selected !== $this->mockParts) {
            $chain[] = $this->mockParts;
        }

        return array_values(array_filter($chain, static fn (PartsCatalogConnector $connector): bool => $connector->isConfigured()));
    }
}
