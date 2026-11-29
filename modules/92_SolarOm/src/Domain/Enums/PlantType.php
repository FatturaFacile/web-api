<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum PlantType: string
{
    case UtilityScale = 'utility_scale';
    case CiRooftop = 'ci_rooftop';
    case Bess = 'bess';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
