<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * CIG / CUP exemption reasons recorded on a public administration document (art. 3 L. 136/2010, ANAC determination 4/2011 and MEF circular 1/2014). The reason is a code: its label lives in the translation seeders.
 */
enum CigExemptionReason: string
{
    case InHouse = 'in_house';
    case InterAdministration = 'inter_administration';
    case UtilitySupply = 'utility_supply';
    case PettyCash = 'petty_cash';
    case Grants = 'grants';
    case TaxesAndFees = 'taxes_and_fees';
    case Personnel = 'personnel';
    case OtherStatutory = 'other_statutory';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
