<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * What an emergency override of the compliance block lets through.
 */
enum ComplianceScope: string
{
    case PurchaseOrder = 'PURCHASE_ORDER';
    case Payment = 'PAYMENT';
    case Both = 'BOTH';

    /**
     * Whether an override of this scope covers an operation of the given scope.
     */
    public function covers(self $operation): bool
    {
        return $this === self::Both || $this === $operation;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
