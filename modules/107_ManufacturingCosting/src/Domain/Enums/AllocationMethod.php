<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Enums;

/**
 * Basis on which the joint cost of a BOM is split between its main product and co-products.
 */
enum AllocationMethod: string
{
    case RelativeSalesValue = 'relative_sales_value';
    case NetRealizableValue = 'net_realizable_value';
    case PhysicalQuantity = 'physical_quantity';
    case FixedPercentage = 'fixed_percentage';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
