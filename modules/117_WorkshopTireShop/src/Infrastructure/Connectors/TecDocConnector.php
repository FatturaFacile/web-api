<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

/**
 * TecDoc (TecAlliance) stub: vehicle data and parts catalogue.
 */
final class TecDocConnector extends ExternalConnectorStub
{
    protected function configKey(): string
    {
        return 'tecdoc';
    }
}
