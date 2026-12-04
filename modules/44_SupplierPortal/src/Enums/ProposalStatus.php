<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * Status of a change proposal of a supplier on a purchase order.
 */
enum ProposalStatus: string
{
    case Pending = 'PENDING';
    case Approved = 'APPROVED';
    case Rejected = 'REJECTED';
    case Withdrawn = 'WITHDRAWN';

    public function isOpen(): bool
    {
        return $this === self::Pending;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
