<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Regulation of a declaration of conformity.
 */
enum ComplianceFramework: string
{
    case MDR_2017_745 = 'MDR_2017_745';
    case PPE_2016_425 = 'PPE_2016_425';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
