<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Contracts;

/**
 * What the CMMS needs from procurement: a draft purchase requisition for the spare parts to reorder.
 */
interface RequisitionGateway
{
    /**
     * @param  list<array{product_id: string, description: string, quantity: float, uom: string, unit_price: float, supplier_id: string|null}>  $lines
     * @return string id of the purchase requisition
     */
    public function createDraft(string $requestorUserId, string $title, string $requiredBy, array $lines, string $notes): string;
}
