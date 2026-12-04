<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum MovementType: string
{
    use HasValues;

    case OutboundToCustomer = 'outbound_to_customer';
    case ReturnFromCustomer = 'return_from_customer';
    case OutboundToSupplier = 'outbound_to_supplier';
    case ReturnFromSupplier = 'return_from_supplier';
    case InternalTransfer = 'internal_transfer';
    case PoolAdjustment = 'pool_adjustment';
    case DeclaredLostBuyout = 'declared_lost_buyout';

    public function isOutbound(): bool
    {
        return $this === self::OutboundToCustomer || $this === self::OutboundToSupplier;
    }

    public function isReturn(): bool
    {
        return $this === self::ReturnFromCustomer || $this === self::ReturnFromSupplier;
    }

    /** The movement type that closes the custody opened by this outbound movement. */
    public function closingType(): ?self
    {
        return match ($this) {
            self::OutboundToCustomer => self::ReturnFromCustomer,
            self::OutboundToSupplier => self::ReturnFromSupplier,
            default => null,
        };
    }

    public function counterpartyType(): ?CounterpartyType
    {
        return match ($this) {
            self::OutboundToCustomer, self::ReturnFromCustomer => CounterpartyType::Customer,
            self::OutboundToSupplier, self::ReturnFromSupplier => CounterpartyType::Supplier,
            default => null,
        };
    }
}
