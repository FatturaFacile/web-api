<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Commands;

/**
 * Sends goods to the partner under a consignment / approval / loan agreement (outbound: a DDT without transfer of ownership) or books the goods that a supplier
 * leaves in our warehouse (inbound: quoting the delivery note of the supplier).
 */
final readonly class DispatchGoodsToConsignmentOrApprovalWarehouseCommand
{
    /**
     * @param  list<array{product_id: string, quantity: float|int|string, batch_or_serial_number?: ?string, unit_price?: float|int|string|null, tax_rate?: float|int|string|null}>  $lines
     */
    public function __construct(
        public string $agreementId,
        public array $lines,
        public ?string $originWarehouseId = null,
        public ?string $deliveryDate = null,
        public ?string $supplierDdtNumber = null,
        public ?string $notes = null,
        public ?string $userId = null,
    ) {}
}
