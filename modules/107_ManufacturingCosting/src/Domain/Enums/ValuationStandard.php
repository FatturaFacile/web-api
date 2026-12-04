<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Enums;

/**
 * Statutory standard the inventory valuation follows: Swiss CO art. 960c / Swiss GAAP FER 17 or Italian OIC 13 / art. 92 TUIR.
 */
enum ValuationStandard: string
{
    case SwissCoFer17 = 'swiss_co_fer17';
    case ItalianOic13Tuir = 'italian_oic13_tuir';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
