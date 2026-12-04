<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Contracts;

/**
 * What the inventory optimization asks of the purchasing side to execute a "buy" decision: a draft purchase requisition (to be approved and sourced with
 * the usual procurement flow) of the current company. Implemented by the Procurement module, so that no model of it is imported here.
 */
interface PurchaseDraftGatewayInterface
{
    /**
     * @param  list<array{description: string, quantity: float, estimated_unit_price: float, supplier_id?: string|null}>  $lines
     * @return array{id: string, number: string}
     */
    public function createRequisitionDraft(string $title, array $lines, ?string $userId, ?string $notes = null): array;
}
