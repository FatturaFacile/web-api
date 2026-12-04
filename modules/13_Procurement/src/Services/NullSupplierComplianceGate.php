<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Modules\Procurement\Contracts\SupplierComplianceGateInterface;

/**
 * Default compliance gate: no supplier dossier is bound, so nothing is blocked.
 */
final class NullSupplierComplianceGate implements SupplierComplianceGateInterface
{
    public function assertCanReceivePurchaseOrder(string $tenantId, string $supplierId): void {}

    public function assertCanBePaid(string $tenantId, string $supplierId): void {}
}
