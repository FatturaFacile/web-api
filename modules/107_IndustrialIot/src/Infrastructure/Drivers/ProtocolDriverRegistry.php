<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Infrastructure\Drivers;

use Modules\IndustrialIot\Application\Contracts\IndustrialProtocolDriverInterface;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;

/**
 * Resolves the protocol adapter of a gateway.
 */
final class ProtocolDriverRegistry
{
    /** @var array<string, IndustrialProtocolDriverInterface> */
    private array $drivers = [];

    public function __construct(OpcUaDriver $opcUa, MqttSparkplugBDriver $mqtt, ModbusTcpDriver $modbus, MtConnectDriver $mtConnect)
    {
        foreach ([$opcUa, $mqtt, $modbus, $mtConnect] as $driver) {
            $this->drivers[$driver->protocol()->value] = $driver;
        }
    }

    public function for(ProtocolType $protocol): IndustrialProtocolDriverInterface
    {
        return $this->drivers[$protocol->value];
    }
}
