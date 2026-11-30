<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Modules\CertifiedMailNlpGateway\Application\Contracts\CertifiedMailConnector;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;
use Modules\CertifiedMailNlpGateway\Infrastructure\Connectors\IncaMailPrivaSphereConnector;
use Modules\CertifiedMailNlpGateway\Infrastructure\Connectors\PecImapConnector;

/**
 * The connector of a provider type: PEC / REM over IMAP/S + SMTP/S, the Swiss platforms over their API or mail gateway. Bound in the container, so a test or
 * another deployment can swap a connector.
 */
class ConnectorRegistry
{
    public function __construct(private readonly PecImapConnector $pec, private readonly IncaMailPrivaSphereConnector $swiss) {}

    public function for(ProviderType $type): CertifiedMailConnector
    {
        return $type->isSwissPlatform() ? $this->swiss : $this->pec;
    }
}
