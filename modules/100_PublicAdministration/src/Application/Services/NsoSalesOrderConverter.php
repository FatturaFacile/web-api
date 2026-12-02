<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\SalesOrder;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\SalesOrderServiceInterface;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Models\NsoOrder;

/**
 * Creates the internal sales order of an NSO order through the order writer of the invoicing module (numbering, pricing rules, totals), then stamps on the
 * order and its lines the NSO order, the CIG / CUP and the line identifiers that the invoice later carries into the DatiOrdineAcquisto block. A line that
 * is not matched to a product becomes a free text line, so the order is complete and the user can match it later.
 */
final class NsoSalesOrderConverter
{
    public function __construct(
        private readonly SalesOrderServiceInterface $orders,
        private readonly NsoOrderEvents $events,
    ) {}

    /**
     * @throws NsoOrderException when the customer of the order is not matched yet
     */
    public function convert(NsoOrder $order, ?string $userId = null): SalesOrder
    {
        if ($order->sales_order_id !== null) {
            return SalesOrder::query()->findOrFail($order->sales_order_id);
        }

        if ($order->contact_id === null) {
            throw new NsoOrderException('customer_unmatched');
        }

        return DB::transaction(function () use ($order, $userId): SalesOrder {
            $lines = $order->lines()->get();
            $items = $lines->map(static fn ($line): array => array_filter([
                'product_id' => $line->product_id,
                'description' => mb_substr((string) ($line->item_name ?? $line->description ?? 'NSO '.$line->line_id), 0, 255),
                'quantity' => (string) $line->quantity,
                'unit_price' => (string) $line->unit_price,
                'tax_rate' => (string) $line->vat_rate,
                'discount_percentage' => '0',
            ], static fn (mixed $value): bool => $value !== null))->values()->all();

            $moduleOrder = $this->orders->createOrder([
                'tenant_id' => $order->tenant_id,
                'contact_id' => $order->contact_id,
                'date' => $order->issue_date->toDateString(),
                'currency' => $order->currency,
                'requested_delivery_date' => $order->requested_delivery_date?->toDateString(),
                'notes' => trim('NSO '.$order->order_id.' '.($order->triplet ?? '').' '.(string) $order->note),
                'created_by' => $userId,
            ], $items);

            DB::table('sales_orders')->where('id', $moduleOrder->id)->update([
                'pa_cig' => $order->cig,
                'pa_cup' => $order->cup,
                'nso_order_id' => $order->id,
            ]);

            $orderItemIds = DB::table('sales_order_items')->where('sales_order_id', $moduleOrder->id)->orderBy('id')->pluck('id')->values();

            foreach ($lines->values() as $index => $line) {
                $itemId = $orderItemIds[$index] ?? null;

                if ($itemId === null) {
                    continue;
                }

                DB::table('sales_order_items')->where('id', $itemId)->update(['pa_cig' => $line->cig, 'pa_cup' => $line->cup, 'nso_order_line_id' => $line->id]);
                $line->forceFill(['sales_order_item_id' => (string) $itemId])->save();
            }

            $order->forceFill(['sales_order_id' => (string) $moduleOrder->id])->save();
            $this->events->record($order, 'sales_order_created', null, null, $userId, ['sales_order_id' => (string) $moduleOrder->id]);

            return SalesOrder::query()->findOrFail($moduleOrder->id);
        });
    }
}
