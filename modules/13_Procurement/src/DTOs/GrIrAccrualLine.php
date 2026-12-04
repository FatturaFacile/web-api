<?php

declare(strict_types=1);

namespace Modules\Procurement\DTOs;

/**
 * The goods received not invoiced of one purchase order line at a period end, valued at the order price.
 */
final readonly class GrIrAccrualLine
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
        public string $openQuantity,
        public string $overInvoicedQuantity,
        public string $unitPrice,
        public string $amount,
        public string $amountBase,
    ) {}

    /**
     * @return array<string, string|null>
     */
    public function toArray(): array
    {
        return [
            'purchase_order_id' => $this->purchaseOrderId,
            'purchase_order_line_id' => $this->purchaseOrderLineId,
            'supplier_id' => $this->supplierId,
            'currency' => $this->currency,
            'exchange_rate' => $this->exchangeRate,
            'ordered_quantity' => $this->orderedQuantity,
            'received_quantity' => $this->receivedQuantity,
            'returned_quantity' => $this->returnedQuantity,
            'invoiced_quantity' => $this->invoicedQuantity,
            'open_quantity' => $this->openQuantity,
            'over_invoiced_quantity' => $this->overInvoicedQuantity,
            'unit_price' => $this->unitPrice,
            'amount' => $this->amount,
            'amount_base' => $this->amountBase,
        ];
    }
}
