<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Contracts;

/**
 * What the packing workbench needs from the delivery note (DDT) flow: issue the document for the packed quantities and
 * take the shipped stock out of the staging bins.
 */
interface PickingShipmentGateway
{
    /**
     * Creates and issues the delivery note of a sales order for the packed quantities (sales order item id => quantity).
     *
     * @param  array<string, string>  $lines
     * @param  list<string>  $stagingBinIds  bins the shipped stock leaves from first
     * @param  array<string, mixed>  $transport  transport data of the note (packages, weight, courier, tracking)
     * @return array{id: string, number: string}
     */
    public function issue(string $salesOrderId, string $warehouseId, array $lines, array $stagingBinIds, array $transport, ?string $userId): array;
}
