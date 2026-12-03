<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * Extension point: a point-of-sale hardware driver (receipt printer, cash drawer, customer display, fiscal printer).
 */
interface IPosHardwareDriverPlugin
{
    public function deviceType(): string;

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed> the answer of the device
     */
    public function handle(PluginRuntimeContext $context, string $command, array $payload): array;
}
