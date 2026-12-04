<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum HolderType: string
{
    use HasValues;

    case Warehouse = 'warehouse';
    case Customer = 'customer';
    case Supplier = 'supplier';
    case Carrier = 'carrier';
}
