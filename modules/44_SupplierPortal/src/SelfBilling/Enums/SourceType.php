<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Enums;

/**
 * What an agreement bills: approved goods receipts or certified work progress statements (SAL).
 */
enum SourceType: string
{
    case Receipts = 'RECEIPTS';
    case Sal = 'SAL';

    /**
     * Kind of the source records of this type, as stored on run lines and source links.
     */
    public function kind(): string
    {
        return match ($this) {
            self::Receipts => 'RECEIPT_LINE',
            self::Sal => 'SAL_CERTIFICATION',
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $type): string => $type->value, self::cases());
    }
}
