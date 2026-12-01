<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Sources;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\SupplierPortal\SelfBilling\Contracts\SelfBillingSourceInterface;
use Modules\SupplierPortal\SelfBilling\Enums\SourceType;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;

/**
 * Approved goods receipts of the procurement module as billing sources. A receipt is approved when it needs no quality
 * inspection or when the inspection passed (wholly or with conditions); the billable quantity is the one released by the
 * inspection or, without inspection, the accepted quantity not returned to the supplier, at the price of the order line.
 */
final class ReceiptSource implements SelfBillingSourceInterface
{
    public function type(): SourceType
    {
        return SourceType::Receipts;
    }

    public function unbilled(SelfBillingAgreement $agreement, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $lines = $this->query($agreement)
            ->whereHas('receipt', static fn (Builder $receipt) => $receipt
                ->whereDate('received_date', '>=', $from->toDateString())
                ->whereDate('received_date', '<=', $to->toDateString()))
            ->get();

        return $this->items($agreement, $lines);
    }

    public function unbilledByIds(SelfBillingAgreement $agreement, array $sourceIds): array
    {
        if ($sourceIds === []) {
            return [];
        }

        return $this->items($agreement, $this->query($agreement)->whereIn('id', $sourceIds)->get());
    }

    /**
     * @return Builder<PurchaseReceiptLine>
     */
    private function query(SelfBillingAgreement $agreement): Builder
    {
        $claimed = DB::table('sp_self_billing_source_links')
            ->where('tenant_id', $agreement->tenant_id)
            ->where('source_kind', SourceType::Receipts->kind())
            ->select('source_id');

        return PurchaseReceiptLine::query()
            ->with(['receipt.purchaseOrder', 'orderLine'])
            ->where('tenant_id', $agreement->tenant_id)
            ->whereNotIn('id', $claimed)
            ->whereHas('receipt', static fn (Builder $receipt) => $receipt
                ->where('tenant_id', $agreement->tenant_id)
                ->where(static fn (Builder $approved) => $approved
                    ->where('inspection_required', false)
                    ->orWhereIn('inspection_status', ['passed', 'conditional']))
                ->whereHas('purchaseOrder', static fn (Builder $order) => $order
                    ->where('tenant_id', $agreement->tenant_id)
                    ->where('supplier_id', $agreement->supplier_id)
                    ->where('currency', $agreement->currency)));
    }

    /**
     * @param  Collection<int, PurchaseReceiptLine>  $lines
     * @return list<SourceItem>
     */
    private function items(SelfBillingAgreement $agreement, Collection $lines): array
    {
        $items = [];

        foreach ($lines as $line) {
            $receipt = $line->receipt;
            $orderLine = $line->orderLine;

            if (! $receipt instanceof PurchaseReceipt || $orderLine === null) {
                continue;
            }

            $quantity = SelfBillingMath::quantity($receipt->inspection_required
                ? (string) $line->quantity_released
                : Decimal::sub((string) $line->quantity_accepted, (string) $line->quantity_returned));

            if (! Decimal::isPositive($quantity)) {
                continue;
            }

            $unitPrice = SelfBillingMath::plain((string) $orderLine->unit_price, 4);
            $net = SelfBillingMath::lineNet($quantity, $unitPrice);

            if (! Decimal::isPositive($net)) {
                continue;
            }

            $rate = SelfBillingMath::rate((string) $orderLine->tax_rate);
            $items[] = new SourceItem(
                kind: SourceType::Receipts->kind(),
                sourceId: (string) $line->id,
                headerId: (string) $receipt->id,
                reference: (string) $receipt->receipt_number,
                description: (string) $orderLine->description,
                quantity: $quantity,
                uom: $orderLine->getAttribute('uom') !== null ? (string) $orderLine->getAttribute('uom') : null,
                unitPrice: $unitPrice,
                netAmount: $net,
                vatRate: $rate,
                vatNature: Decimal::isZero($rate) ? $agreement->default_vat_nature : null,
                performanceDate: $receipt->received_date?->toDateString() ?? $receipt->created_at?->toDateString() ?? CarbonImmutable::today()->toDateString(),
                currency: (string) $receipt->purchaseOrder?->currency,
            );
        }

        usort($items, static fn (SourceItem $a, SourceItem $b): int => [$a->performanceDate, $a->reference, $a->sourceId] <=> [$b->performanceDate, $b->reference, $b->sourceId]);

        return $items;
    }
}
