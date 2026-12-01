<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum DeclarationType: string
{
    use HasValues;

    case PeriodicDeclaration = 'periodic_declaration';
    case ShelfDifferenceInventory = 'shelf_difference_inventory';
    case ExpiryAutoInvoice = 'expiry_auto_invoice';
}
