<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Infrastructure;

use Modules\ReturnableTransportItems\Contracts\DepositVatRegimeResolver;

/**
 * Used when no module supplies the deposit VAT regime: deposits are recorded without a regime and the configured rates apply.
 */
final class NullDepositVatRegimeResolver implements DepositVatRegimeResolver
{
    public function forActiveCompany(): ?array
    {
        return null;
    }
}
