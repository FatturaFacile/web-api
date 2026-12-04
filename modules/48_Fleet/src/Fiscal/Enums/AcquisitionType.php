<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Enums;

/**
 * How the company holds the vehicle: it decides the Art. 164 TUIR cap that applies to the cost (purchase price, lease installments or rental fees).
 */
enum AcquisitionType: string
{
    case OwnedFixedAsset = 'owned_fixed_asset';
    case FinancialLease = 'financial_lease';
    case LongTermRental = 'long_term_rental_nlt';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
