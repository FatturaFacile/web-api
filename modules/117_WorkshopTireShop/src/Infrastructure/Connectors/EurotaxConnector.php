<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

/**
 * Eurotax stub: vehicle identification and valuation data.
 */
final class EurotaxConnector extends ExternalConnectorStub
{
    protected function configKey(): string
    {
        return 'eurotax';
    }
}
