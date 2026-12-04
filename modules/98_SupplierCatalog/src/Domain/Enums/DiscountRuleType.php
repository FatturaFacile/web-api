<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Enums;

use Modules\SupplierCatalog\Domain\Enums\Concerns\HasValues;

/**
 * What the code of a discount rule identifies. When several rules match an item the family wins over the manufacturer, the manufacturer
 * over the merchandise group.
 */
enum DiscountRuleType: string
{
    use HasValues;

    case FAMILY = 'family';
    case MANUFACTURER = 'manufacturer';
    case MERCHANDISE_GROUP = 'merchandise_group';
}
