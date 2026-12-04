<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Enums;

use Modules\PosTerminal\Domain\Enums\Concerns\HasValues;

/**
 * Status of a POS order. Draft and parked carts hold no stock and no payment; paid and invoiced orders are final.
 */
enum OrderStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case PARKED = 'parked';
    case PAID = 'paid';
    case INVOICED = 'invoiced';
    case REFUNDED = 'refunded';

    public function isOpenCart(): bool
    {
        return $this === self::DRAFT || $this === self::PARKED;
    }

    public function isSettled(): bool
    {
        return $this === self::PAID || $this === self::INVOICED;
    }
}
