<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\ProcurementSettingsService;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Models\AsnLine;

/**
 * How much of every order line can still be announced on a shipping notice: the ordered quantity (less what was
 * cancelled) minus what the warehouse received and minus what other notices already have on the way. The over-receipt
 * tolerance of the supplier (or of the company) extends the announceable quantity exactly as it extends the receivable
 * one in the procurement module.
 */
final readonly class AsnQuantityCalculator
{
    public function __construct(private ProcurementSettingsService $settings) {}

    /**
     * @return array<string, array{ordered: string, received: string, reserved: string, open: string, shippable: string, max_shippable: string, tolerance_percent: string}> keyed by order line id
     */
    public function forOrder(PurchaseOrder $order, ?string $excludeAsnId = null): array
    {
        $supplier = Supplier::query()->find($order->supplier_id);
        $tolerance = $this->settings->overReceiptTolerance((string) $order->tenant_id, $supplier);
        $reserved = $this->reserved($order, $excludeAsnId);
        $result = [];

        foreach (PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->orderBy('line_number')->get() as $line) {
            $ordered = Decimal::sub((string) $line->quantity_ordered, (string) $line->quantity_cancelled, 4);
            $received = Decimal::of((string) $line->quantity_received, 4);
            $onTheWay = $reserved[(string) $line->id] ?? '0.0000';
            $open = Decimal::max('0', Decimal::sub($ordered, $received, 4), 4);
            $shippable = Decimal::max('0', Decimal::sub($open, $onTheWay, 4), 4);
            $maxShippable = Decimal::max('0', Decimal::sub(Decimal::sub(Decimal::plusPercent($ordered, $tolerance, 4), $received, 4), $onTheWay, 4), 4);

            $result[(string) $line->id] = [
                'ordered' => $ordered,
                'received' => $received,
                'reserved' => $onTheWay,
                'open' => $open,
                'shippable' => $shippable,
                'max_shippable' => $maxShippable,
                'tolerance_percent' => $tolerance,
            ];
        }

        return $result;
    }

    /**
     * Quantity of each order line still on its way on submitted notices (shipped less already received by the warehouse).
     *
     * @return array<string, string> keyed by order line id
     */
    private function reserved(PurchaseOrder $order, ?string $excludeAsnId): array
    {
        $lines = AsnLine::query()
            ->select('sp_asn_lines.*')
            ->join('sp_asns', 'sp_asns.id', '=', 'sp_asn_lines.asn_id')
            ->where('sp_asns.tenant_id', $order->tenant_id)
            ->where('sp_asns.purchase_order_id', $order->id)
            ->whereIn('sp_asns.status', array_map(static fn (AsnStatus $status): string => $status->value, AsnStatus::inTransit()))
            ->whereNull('sp_asns.deleted_at')
            ->when($excludeAsnId !== null, static fn ($query) => $query->where('sp_asns.id', '!=', $excludeAsnId))
            ->get();

        $reserved = [];

        foreach ($lines as $line) {
            $key = (string) $line->purchase_order_line_id;
            $outstanding = Decimal::max('0', Decimal::sub((string) $line->quantity_shipped, (string) $line->quantity_received, 4), 4);
            $reserved[$key] = Decimal::add($reserved[$key] ?? '0.0000', $outstanding, 4);
        }

        return $reserved;
    }
}
