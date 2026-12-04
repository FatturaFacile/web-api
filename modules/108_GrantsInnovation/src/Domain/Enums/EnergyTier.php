<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * Energy reduction class of Art. 38 D.L. 19/2024 (none = below the minimum thresholds).
 */
enum EnergyTier: string
{
    case None = 'none';
    case Tier1 = 'tier_1';
    case Tier2 = 'tier_2';
    case Tier3 = 'tier_3';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function rank(): int
    {
        return match ($this) {
            self::None => 0,
            self::Tier1 => 1,
            self::Tier2 => 2,
            self::Tier3 => 3,
        };
    }
}
