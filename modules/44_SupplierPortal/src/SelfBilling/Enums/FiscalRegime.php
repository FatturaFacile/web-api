<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Enums;

/**
 * Fiscal procedure of an agreement: Italian self-billing (FatturaPA issued by the buyer on behalf of the supplier) or the
 * Swiss credit procedure (Gutschriftsverfahren).
 */
enum FiscalRegime: string
{
    case It = 'IT';
    case Ch = 'CH';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $regime): string => $regime->value, self::cases());
    }
}
