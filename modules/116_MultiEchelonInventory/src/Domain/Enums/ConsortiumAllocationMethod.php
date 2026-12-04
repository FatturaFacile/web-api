<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * How the cost of a consolidated purchase is split between the consortium members: pro rata to the quantity each one needs, pro rata to the value of
 * that quantity at the member's own cost, or by the fixed share agreed in the consortium.
 */
enum ConsortiumAllocationMethod: string
{
    case Quantity = 'quantity';
    case Value = 'value';
    case FixedShare = 'fixed_share';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
