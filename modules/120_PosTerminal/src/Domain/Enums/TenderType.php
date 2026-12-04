<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Enums;

use Modules\PosTerminal\Domain\Enums\Concerns\HasValues;

/**
 * Means of payment of a payment line. Several lines of different tenders may settle one order.
 */
enum TenderType: string
{
    use HasValues;

    case CASH = 'cash';
    case CARD_EFT = 'card_eft';
    case TWINT = 'twint';
    case GIFT_CARD = 'gift_card';
    case LOYALTY_POINTS = 'loyalty_points';
    case CUSTOMER_ACCOUNT = 'customer_account';

    public function isCash(): bool
    {
        return $this === self::CASH;
    }

    /** Tenders that need an identified customer (account sale, loyalty card of the customer). */
    public function needsCustomer(): bool
    {
        return $this === self::CUSTOMER_ACCOUNT || $this === self::LOYALTY_POINTS;
    }
}
