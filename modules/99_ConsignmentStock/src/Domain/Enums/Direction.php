<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

/** Who owns the goods held by the partner: our goods at the customer (conto deposito attivo) or the supplier's goods at our premises (passivo). */
enum Direction: string
{
    use HasValues;

    case OutboundAtCustomer = 'outbound_at_customer';
    case InboundFromSupplier = 'inbound_from_supplier';

    public function isOutbound(): bool
    {
        return $this === self::OutboundAtCustomer;
    }
}
