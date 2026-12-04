<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum UnitStatus: string
{
    use HasValues;

    case AvailableClean = 'available_clean';
    case InUseInHouse = 'in_use_in_house';
    case AtCustomer = 'at_customer';
    case AtSupplier = 'at_supplier';
    case ReturnedPendingSanitation = 'returned_pending_sanitation';
    case InSanitation = 'in_sanitation';
    case QuarantinedIncompatible = 'quarantined_incompatible';
    case InspectionExpired = 'inspection_expired';
    case Maintenance = 'maintenance';
    case LostBilled = 'lost_billed';
    case Scrapped = 'scrapped';

    /** A unit in one of these states can never be dispatched or allocated (hard compliance block). */
    public function blocksDispatch(): bool
    {
        return in_array($this, [self::ReturnedPendingSanitation, self::InSanitation, self::QuarantinedIncompatible, self::InspectionExpired, self::Maintenance, self::LostBilled, self::Scrapped], true);
    }

    /** The unit is physically outside the company (at a customer, supplier or carrier). */
    public function isOutside(): bool
    {
        return $this === self::AtCustomer || $this === self::AtSupplier;
    }

    /** The unit is gone for good. */
    public function isRetired(): bool
    {
        return $this === self::LostBilled || $this === self::Scrapped;
    }
}
