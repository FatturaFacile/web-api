<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Services;

use Illuminate\Contracts\Container\Container;
use InvalidArgumentException;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Vlm\Contracts\VlmDriverInterface;
use Modules\Wms\Vlm\Drivers\HaenelDriver;
use Modules\Wms\Vlm\Drivers\KardexDriver;
use Modules\Wms\Vlm\Drivers\ModulaDriver;
use Modules\Wms\Vlm\Enums\VlmVendor;

/**
 * Picks the gateway driver of the maker of a lift.
 */
final class VlmDriverManager
{
    public function __construct(private readonly Container $container) {}

    public function for(WmsVlmDevice $device): VlmDriverInterface
    {
        return $this->driver((string) $device->vendor);
    }

    public function driver(string $vendor): VlmDriverInterface
    {
        $class = match (VlmVendor::tryFrom($vendor)) {
            VlmVendor::Modula => ModulaDriver::class,
            VlmVendor::Kardex => KardexDriver::class,
            VlmVendor::Haenel => HaenelDriver::class,
            null => throw new InvalidArgumentException("No lift driver for vendor [{$vendor}]."),
        };

        return $this->container->make($class);
    }
}
