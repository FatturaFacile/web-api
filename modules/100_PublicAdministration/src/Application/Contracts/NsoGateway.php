<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Contracts;

use Modules\PublicAdministration\Models\NsoOrder;

/**
 * The channel that carries the answers of the supplier to the NSO (PEPPOL access point or SDI channel). The default implementation records the outbound
 * document on the order; an access point integration binds its own implementation in the container.
 */
interface NsoGateway
{
    /**
     * Sends the UBL document that answers an order and returns the reference the channel gives to the transmission.
     */
    public function send(NsoOrder $order, string $xml): string;
}
