<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Domain\Enums;

/** Why a line comes back. Defective, wrong item, transit damage and warranty claims are the seller's responsibility, remorse is not. */
enum ReturnReasonCode: string
{
    case Defective = 'defective';
    case WrongItemSent = 'wrong_item_sent';
    case DamagedInTransit = 'damaged_in_transit';
    case CustomerRemorse = 'customer_remorse';
    case WarrantyClaim = 'warranty_claim';

    /** A commercial return (no fault of the seller): a restocking fee may apply and Art. 26 DPR 633/72 limits the VAT variation after one year. */
    public function isCommercial(): bool
    {
        return $this === self::CustomerRemorse;
    }

    public function isSellerFault(): bool
    {
        return ! $this->isCommercial();
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
