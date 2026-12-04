<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaAuthorizationLine;

/**
 * Warehouse port (Mod 051 put-away, Mod 053 lots, Mod 066 quarantine, Mod 047 supplier returns): books the stock effect of an inspection disposition.
 */
interface ReturnInventoryGateway
{
    /** Put-away of sellable goods into the warehouse. */
    public function restock(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId): GatewayResult;

    /** Moves the goods to the quarantine / repair bay and blocks their lot. */
    public function quarantine(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId): GatewayResult;

    /** Records the inventory write-off of goods that cannot be sold or repaired. */
    public function scrap(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId): GatewayResult;

    /** Receives the goods in the shipping bay and drafts the back-to-back supplier return. */
    public function returnToSupplier(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId, ?string $userId): GatewayResult;
}
