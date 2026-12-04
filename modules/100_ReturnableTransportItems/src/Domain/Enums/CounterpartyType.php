<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum CounterpartyType: string
{
    use HasValues;

    case Customer = 'customer';
    case Supplier = 'supplier';
    case Carrier = 'carrier';

    public function holder(): HolderType
    {
        return match ($this) {
            self::Customer => HolderType::Customer,
            self::Supplier => HolderType::Supplier,
            self::Carrier => HolderType::Carrier,
        };
    }

    public function outsideStatus(): UnitStatus
    {
        return $this === self::Supplier ? UnitStatus::AtSupplier : UnitStatus::AtCustomer;
    }
}
