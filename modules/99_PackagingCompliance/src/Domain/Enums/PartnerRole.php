<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Who holds the containers: a customer, a supplier or a carrier (vettore).
 */
enum PartnerRole: string
{
    use HasValues;

    case Customer = 'CUSTOMER';
    case Supplier = 'SUPPLIER';
    case Carrier = 'CARRIER';
}
