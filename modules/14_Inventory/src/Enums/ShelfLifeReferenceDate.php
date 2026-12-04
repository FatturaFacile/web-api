<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

/**
 * The date a customer's minimum residual shelf life is measured on.
 */
enum ShelfLifeReferenceDate: string
{
    case OrderDate = 'order_date';
    case ShipmentDate = 'shipment_date';
    case DeliveryDate = 'delivery_date';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
