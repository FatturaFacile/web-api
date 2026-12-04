<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Modules\Procurement\DTOs\GrIrAccrualLine;
use Modules\Procurement\DTOs\GrIrOpenItem;
use Modules\Procurement\Support\Decimal;

/**
 * Goods received not invoiced (GR/IR) of a period end. For every order line the open quantity is what was received
 * (net of what went back to the supplier) minus what was invoiced; it is valued at the price of the order and converted
 * to the accounting currency. An invoice beyond the goods received accrues nothing: the excess is reported, never
 * netted against another line. Pure arithmetic over decimal strings: no database access.
 */
final class GrIrAccrualCalculator
{
    /**
     * @param  iterable<GrIrOpenItem>  $items
     * @return list<GrIrAccrualLine> only the lines with goods received not invoiced
     */
    public function calculate(iterable $items): array
    {
        $lines = [];

        foreach ($items as $item) {
            $line = $this->line($item);

            if (Decimal::isPositive($line->openQuantity)) {
                $lines[] = $line;
            }
        }

        return $lines;
    }

    /**
     * @param  list<GrIrAccrualLine>  $lines
     */
    public function total(array $lines): string
    {
        $total = '0.00';

        foreach ($lines as $line) {
            $total = Decimal::add($total, $line->amountBase, 2);
        }

        return $total;
    }

    private function line(GrIrOpenItem $item): GrIrAccrualLine
    {
        $received = Decimal::max(Decimal::sub($item->receivedQuantity, $item->returnedQuantity, 4), '0', 4);
        $invoiced = Decimal::of($item->invoicedQuantity, 4);
        $open = Decimal::max(Decimal::sub($received, $invoiced, 4), '0', 4);
        $over = Decimal::max(Decimal::sub($invoiced, $received, 4), '0', 4);
        $price = Decimal::of($item->unitPrice, 6);
        $rate = Decimal::isPositive($item->exchangeRate) ? Decimal::of($item->exchangeRate, 6) : '1.000000';
        $value = bcmul($open, $price, 10);

        return new GrIrAccrualLine(
            purchaseOrderId: $item->purchaseOrderId,
            purchaseOrderLineId: $item->purchaseOrderLineId,
            supplierId: $item->supplierId,
            currency: $item->currency,
            exchangeRate: $rate,
            orderedQuantity: Decimal::of($item->orderedQuantity, 4),
            receivedQuantity: Decimal::of($item->receivedQuantity, 4),
            returnedQuantity: Decimal::of($item->returnedQuantity, 4),
            invoicedQuantity: $invoiced,
            openQuantity: $open,
            overInvoicedQuantity: $over,
            unitPrice: $price,
            amount: Decimal::round($value, 2),
            amountBase: Decimal::round(bcmul($value, $rate, 10), 2),
        );
    }
}
