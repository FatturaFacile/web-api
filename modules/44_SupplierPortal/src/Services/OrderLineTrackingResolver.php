<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Modules\Inventory\Services\PurchaseOrderLineStockItemResolver;
use Modules\Procurement\Models\PurchaseOrderLine;

/**
 * What a shipping notice must declare for an order line, decided by the stock item the line delivers (resolved the way the
 * goods receipt resolves it: catalogue entry -> internal SKU -> stock item): a lot number for lot tracked items, an expiry
 * date for items with a shelf life. A line without stock item (service, non stock purchase) needs neither.
 */
final readonly class OrderLineTrackingResolver
{
    public function __construct(private PurchaseOrderLineStockItemResolver $items) {}

    /**
     * @return array{stock_item_id: string|null, sku: string|null, lot_required: bool, expiry_required: bool}
     */
    public function forLine(PurchaseOrderLine $line): array
    {
        $item = $this->items->resolve((string) $line->id, (string) $line->tenant_id);

        if ($item === null) {
            return ['stock_item_id' => null, 'sku' => null, 'lot_required' => false, 'expiry_required' => false];
        }

        $tracking = (string) $item->getAttribute('tracking_type');
        $shelfLifeMode = (string) ($item->getAttribute('shelf_life_tracking_mode') ?? 'none');
        $tracked = in_array($tracking, ['lot', 'serial'], true);

        return [
            'stock_item_id' => (string) $item->id,
            'sku' => (string) $item->getAttribute('sku'),
            'lot_required' => $tracking === 'lot',
            'expiry_required' => $tracked && ($shelfLifeMode !== 'none' || $item->getAttribute('shelf_life_days') !== null),
        ];
    }
}
