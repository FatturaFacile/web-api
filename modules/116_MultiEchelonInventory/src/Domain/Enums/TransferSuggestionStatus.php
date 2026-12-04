<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * Life cycle of an inter-branch transfer suggestion: pending the planner's decision, approved (the transfer order exists), rejected (the
 * purchase order suggestion stands) or executed (the transfer order was received).
 */
enum TransferSuggestionStatus: string
{
    case Pending = 'PENDING';
    case Approved = 'APPROVED';
    case Rejected = 'REJECTED';
    case Executed = 'EXECUTED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * A suggestion that still reserves the donor's excess stock and counts against the purchase order suggestion.
     */
    public function isOpen(): bool
    {
        return $this === self::Pending || $this === self::Approved;
    }
}
