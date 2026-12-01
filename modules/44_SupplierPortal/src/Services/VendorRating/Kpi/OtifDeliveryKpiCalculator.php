<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating\Kpi;

use Carbon\CarbonInterface;
use Illuminate\Support\Collection;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\ValueObjects\KpiContext;
use Modules\SupplierPortal\ValueObjects\KpiResult;

/**
 * Delivery punctuality as OTIF (on time, in full): of the purchase order lines whose promised date falls in the window and
 * has passed, the share that received at least the promised quantity by the promised date.
 *
 * The promised date is the first available of: the date confirmed by the supplier, the date promised, the expected date of
 * the line, the expected date of the order, the delivery due date of the order. The promised quantity is the quantity
 * confirmed by the supplier or, without a confirmation, the ordered quantity less the cancelled one. Draft, cancelled and
 * rejected orders are ignored; lines not yet due are not judged.
 */
final class OtifDeliveryKpiCalculator implements KpiCalculator
{
    /**
     * Orders in these statuses never bind the supplier.
     *
     * @var list<string>
     */
    private const array IgnoredOrderStatuses = ['draft', 'cancelled', 'rejected'];

    public function kpi(): VendorRatingKpi
    {
        return VendorRatingKpi::Delivery;
    }

    public function calculate(KpiContext $context): KpiResult
    {
        $until = min($context->to, $context->asOf);

        $lines = PurchaseOrderLine::query()
            ->with('purchaseOrder')
            ->whereHas('purchaseOrder', static fn ($order) => $order->where('supplier_id', $context->supplierId())->whereNotIn('status', self::IgnoredOrderStatuses))
            ->whereRaw('DATE(COALESCE(purchase_order_lines.confirmed_delivery_date, purchase_order_lines.promised_delivery_date, purchase_order_lines.expected_delivery_date, (SELECT po.expected_delivery_date FROM purchase_orders po WHERE po.id = purchase_order_lines.purchase_order_id), (SELECT pd.delivery_due_date FROM purchase_orders pd WHERE pd.id = purchase_order_lines.purchase_order_id))) BETWEEN ? AND ?', [$context->from, $until])
            ->get();

        $receipts = $this->receiptsByLine($lines);
        $judged = 0;
        $onTime = 0;
        $inFull = 0;
        $otif = 0;

        foreach ($lines as $line) {
            $due = $this->dueDate($line);
            $target = $this->targetQuantity($line);

            if ($due === null || ! Decimal::isPositive($target)) {
                continue;
            }

            $byDue = '0';
            $total = '0';

            foreach ($receipts->get((string) $line->id, []) as $receiptLine) {
                $total = Decimal::add($total, (string) $receiptLine->quantity_received, 4);

                if ($receiptLine->receipt !== null && $receiptLine->receipt->received_date !== null && $receiptLine->receipt->received_date->toDateString() <= $due) {
                    $byDue = Decimal::add($byDue, (string) $receiptLine->quantity_received, 4);
                }
            }

            $judged++;
            $onTime += Decimal::isPositive($byDue) ? 1 : 0;
            $inFull += Decimal::cmp($total, $target, 4) >= 0 ? 1 : 0;
            $otif += Decimal::cmp($byDue, $target, 4) >= 0 ? 1 : 0;
        }

        return new KpiResult(VendorRatingKpi::Delivery, $judged === 0 ? null : Decimal::percentOf((string) $otif, (string) $judged, 2), [
            'lines' => $judged,
            'on_time_lines' => $onTime,
            'in_full_lines' => $inFull,
            'otif_lines' => $otif,
            'late_or_short_lines' => $judged - $otif,
        ]);
    }

    private function dueDate(PurchaseOrderLine $line): ?string
    {
        $order = $line->purchaseOrder;
        $date = $line->confirmed_delivery_date ?? $line->promised_delivery_date ?? $line->expected_delivery_date ?? $order->expected_delivery_date ?? $order->getAttribute('delivery_due_date');

        return match (true) {
            $date === null || $date === '' => null,
            $date instanceof CarbonInterface => $date->toDateString(),
            default => substr((string) $date, 0, 10),
        };
    }

    private function targetQuantity(PurchaseOrderLine $line): string
    {
        if ($line->quantity_confirmed !== null) {
            return (string) $line->quantity_confirmed;
        }

        return Decimal::sub((string) $line->quantity_ordered, (string) $line->quantity_cancelled, 4);
    }

    /**
     * @param  Collection<int, PurchaseOrderLine>  $lines
     * @return Collection<string, array<int, PurchaseReceiptLine>>
     */
    private function receiptsByLine(Collection $lines): Collection
    {
        /** @var array<string, array<int, PurchaseReceiptLine>> $grouped */
        $grouped = [];

        foreach ($lines->pluck('id')->map(static fn (mixed $id): string => (string) $id)->chunk(500) as $ids) {
            foreach (PurchaseReceiptLine::query()->with('receipt')->whereIn('purchase_order_line_id', $ids->all())->get() as $receiptLine) {
                $grouped[(string) $receiptLine->purchase_order_line_id][] = $receiptLine;
            }
        }

        return new Collection($grouped);
    }
}
