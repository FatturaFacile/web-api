<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Modules\Procurement\Contracts\InvoiceHoldGatewayInterface;

/**
 * Used when the accounts payable module is not installed: there is no open item to hold.
 */
final class NullInvoiceHoldGateway implements InvoiceHoldGatewayInterface
{
    public function hold(string $tenantId, string $passiveInvoiceId, bool $dispute, string $reason, ?string $actorId): bool
    {
        return false;
    }

    public function release(string $tenantId, string $passiveInvoiceId, string $reason, ?string $actorId): bool
    {
        return false;
    }
}
