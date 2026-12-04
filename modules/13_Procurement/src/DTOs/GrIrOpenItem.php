<?php

declare(strict_types=1);

namespace Modules\Procurement\DTOs;

/**
 * What a purchase order line has received, returned and been invoiced for at a period end: the input of the GR/IR
 * accrual. Quantities are in the unit of the order, the price is the net unit price of the order line in the order
 * currency and the exchange rate converts it to the accounting currency of the company.
 */
final readonly class GrIrOpenItem
{
    public function __construct(
        public string $purchaseOrderId,
        public string $purchaseOrderLineId,
        public ?string $supplierId,
        public string $currency,
        public string $exchangeRate,
        public string $orderedQuantity,
        public string $receivedQuantity,
        public string $returnedQuantity,
        public string $invoicedQuantity,
        public string $unitPrice,
    ) {}
}
