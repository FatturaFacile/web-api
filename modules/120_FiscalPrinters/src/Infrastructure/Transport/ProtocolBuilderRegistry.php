<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Transport;

use Modules\FiscalPrinters\Domain\Contracts\FiscalProtocolBuilder;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The protocol builder of each driver.
 */
final class ProtocolBuilderRegistry
{
    /** @var array<string, FiscalProtocolBuilder> */
    private array $builders = [];

    /**
     * @param  iterable<FiscalProtocolBuilder>  $builders
     */
    public function __construct(iterable $builders)
    {
        foreach ($builders as $builder) {
            $this->builders[$builder->protocol()->value] = $builder;
        }
    }

    public function for(DriverProtocol $protocol): FiscalProtocolBuilder
    {
        return $this->builders[$protocol->value];
    }

    public function forDevice(FiscalPrinterDevice $device): FiscalProtocolBuilder
    {
        return $this->for($device->driver_protocol);
    }
}
