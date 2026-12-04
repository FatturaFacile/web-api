<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Domain\Enums;

/** How a returned line is settled financially. */
enum FinancialResolution: string
{
    case CreditNoteRefund = 'credit_note_refund';
    case ReplacementShipment = 'replacement_shipment';
    case StoreCreditGiftCard = 'store_credit_gift_card';
    case RejectNoRefund = 'reject_no_refund';

    /** The resolutions that give money (or its equivalent) back to the customer and so reverse commissions and loyalty points. */
    public function reversesRevenue(): bool
    {
        return $this === self::CreditNoteRefund || $this === self::StoreCreditGiftCard;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
