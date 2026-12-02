<?php

declare(strict_types=1);

namespace Modules\Procurement\Contracts;

use Modules\Procurement\Exceptions\SupplierComplianceBlockedException;

/**
 * The compliance block of the supplier dossier seen from purchasing and payments. A supplier with a missing, rejected or
 * expired document of a BLOCKING requirement cannot receive purchase orders (approval, issue) nor have invoice payments
 * authorized or exported, unless an emergency override covers the operation. Without the supplier portal module the gate
 * lets everything through.
 */
interface SupplierComplianceGateInterface
{
    /**
     * @throws SupplierComplianceBlockedException when a blocking document issue stops the order and no override covers it
     */
    public function assertCanReceivePurchaseOrder(string $tenantId, string $supplierId): void;

    /**
     * @throws SupplierComplianceBlockedException when a blocking document issue stops the payment and no override covers it
     */
    public function assertCanBePaid(string $tenantId, string $supplierId): void;
}
