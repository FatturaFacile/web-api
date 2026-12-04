<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Business document an appointment refers to.
 */
enum ReferenceType: string
{
    case PurchaseOrder = 'purchase_order';
    case Shipment = 'shipment';
    case Ddt = 'ddt';
    case Manual = 'manual';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
