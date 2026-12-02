<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * The four objective KPIs of the vendor rating and the profile column holding the weight of each.
 */
enum VendorRatingKpi: string
{
    case Delivery = 'delivery';
    case Quality = 'quality';
    case Price = 'price';
    case Compliance = 'compliance';

    public function weightColumn(): string
    {
        return 'weight_'.$this->value;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $kpi): string => $kpi->value, self::cases());
    }
}
