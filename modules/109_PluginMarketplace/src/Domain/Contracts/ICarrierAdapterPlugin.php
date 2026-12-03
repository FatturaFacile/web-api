<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * Extension point: a carrier (shipment creation, labels and tracking).
 */
interface ICarrierAdapterPlugin
{
    public function carrierCode(): string;

    /**
     * @param  array<string, mixed>  $shipment
     * @return array<string, mixed> tracking number and label reference
     */
    public function createShipment(PluginRuntimeContext $context, array $shipment): array;

    /**
     * @return list<array<string, mixed>> the tracking events
     */
    public function trackShipment(PluginRuntimeContext $context, string $trackingNumber): array;
}
