<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Enums;

use Modules\SupplierCatalog\Domain\Enums\Concerns\HasValues;

enum ComparisonStrategy: string
{
    use HasValues;

    case LOWEST_COST = 'lowest_cost';
    case LOWEST_LANDED_COST = 'lowest_landed_cost';
    case FASTEST = 'fastest';
    case SINGLE_SUPPLIER = 'single_supplier';
    case MANUAL = 'manual';
}
