<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

/**
 * DAT (Deutsche Automobil Treuhand) stub: vehicle identification and repair data.
 */
final class DatConnector extends ExternalConnectorStub
{
    protected function configKey(): string
    {
        return 'dat';
    }
}
