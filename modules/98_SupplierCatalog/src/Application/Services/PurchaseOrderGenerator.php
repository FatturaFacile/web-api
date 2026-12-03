<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Actions\CreatePurchaseOrderAction;
use Modules\Procurement\DTOs\CreatePurchaseOrderDTO;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Domain\Services\BestBuyEngine;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;

/**
 * Turns a chosen allocation of the best-buy matrix into draft purchase orders, one per supplier and currency. The client only names the
 * catalogue article and the quantity: the price, the minimum order quantity and the lead time are read again from the catalogue, every
 * article is promoted to a product just in time, and everything happens in one transaction (all orders or none).
 */
final class PurchaseOrderGenerator
{
    public function __construct(
        private readonly JitPromotionService $promotion,
        private readonly CreatePurchaseOrderAction $createOrder,
        private readonly BestBuyEngine $engine,
        private readonly CurrencyRates $rates,
    ) {}

    /**
     * @param  list<array{item_id: string, quantity: int|float|string}>  $allocations
     * @param  array{order_date?: string|null, notes?: string|null}  $options
     * @return list<array<string, mixed>>
     */
    public function create(string $tenantId, ?string $userId, array $allocations, array $options = []): array
    {
        $quantities = [];

        foreach ($allocations as $allocation) {
            $quantities[$allocation['item_id']] = ($quantities[$allocation['item_id']] ?? 0.0) + (float) $allocation['quantity'];
        }

        $items = ExternalCatalogItem::query()->whereIn('id', array_keys($quantities))->get()->keyBy('id');

        if ($items->count() !== count($quantities)) {
            throw SupplierCatalogException::because('item_not_found', [], 404);
        }

        $groups = [];

        foreach ($quantities as $itemId => $requested) {
            /** @var ExternalCatalogItem $item */
            $item = $items->get($itemId);
            $evaluated = $this->engine->evaluateOffer([
                'item_id' => $itemId, 'supplier_id' => $item->supplier_id, 'net_unit' => $item->net_price_cached, 'moq' => $item->moq,
                'order_multiple' => $item->order_multiple, 'lead_time_days' => $item->lead_time_days,
            ], $requested, null);

            $groups[$item->supplier_id.'|'.$item->currency][] = ['item' => $item, 'quantity' => (float) $evaluated['effective_quantity']];
        }

        $orderDate = (string) ($options['order_date'] ?? now()->toDateString());
        $base = $this->rates->baseCurrency($tenantId);

        return DB::transaction(function () use ($groups, $tenantId, $userId, $orderDate, $options, $base): array {
            $orders = [];

            foreach ($groups as $key => $entries) {
                [$supplierId, $currency] = explode('|', (string) $key);
                $rate = $this->rates->rate($currency, $base, $orderDate);

                if ($rate === null) {
                    throw SupplierCatalogException::because('exchange_rate_missing', ['currency' => $currency]);
                }

                $lines = [];
                $lead = 0;
                $products = [];

                foreach ($entries as $entry) {
                    /** @var ExternalCatalogItem $item */
                    $item = $entry['item'];
                    $promoted = $this->promotion->promote($item);
                    $products[] = (string) $promoted['product']->id;
                    $lead = max($lead, (int) ($item->lead_time_days ?? 7));
                    $lines[] = [
                        'description' => mb_substr(trim(($item->manufacturer_code !== null ? $item->manufacturer_code.' ' : '').($item->short_description ?? $item->supplier_sku)), 0, 255),
                        'quantity_ordered' => number_format($entry['quantity'], 4, '.', ''),
                        'unit_price' => number_format($item->net_price_cached, 4, '.', ''),
                        'uom' => $item->unit_of_measure ?? 'PCE',
                        'tax_rate' => number_format((float) ($item->vat_rate ?? config('supplier_catalog.default_vat_rate')[$currency] ?? 22.0), 2, '.', ''),
                    ];
                }

                $order = $this->createOrder->execute(new CreatePurchaseOrderDTO(
                    supplierId: $supplierId,
                    orderDate: $orderDate,
                    expectedDeliveryDate: Carbon::parse($orderDate)->addDays($lead)->toDateString(),
                    lines: $lines,
                    currency: $currency,
                    exchangeRate: $rate,
                    exchangeRateDate: $orderDate,
                    exchangeRateSource: 'exchange_rates',
                    notes: $options['notes'] ?? null,
                    tenantId: $tenantId,
                    creatorUserId: $userId,
                ));

                $orders[] = [
                    'purchase_order_id' => (string) $order->id,
                    'po_number' => $order->po_number,
                    'supplier_id' => $supplierId,
                    'supplier_name' => $order->supplier?->company_name,
                    'currency' => $currency,
                    'lines_count' => count($lines),
                    'product_ids' => $products,
                ];
            }

            return $orders;
        });
    }
}
