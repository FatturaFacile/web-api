<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * Level a delivery tolerance setting applies to; the more specific level wins (order line, item, supplier, tenant).
 */
enum ToleranceScope: string
{
    case PurchaseOrderLine = 'purchase_order_line';
    case Item = 'item';
    case Supplier = 'supplier';
    case Tenant = 'tenant';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
