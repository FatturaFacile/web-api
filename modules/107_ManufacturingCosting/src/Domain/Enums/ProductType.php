<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Enums;

/**
 * Role of an output of a BOM: the main product, or a secondary output: co-product (shares the joint cost) or by-product / recoverable scrap (net realizable value credited to the main product).
 */
enum ProductType: string
{
    case MainProduct = 'main_product';
    case CoProduct = 'co_product';
    case ByProduct = 'by_product';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
