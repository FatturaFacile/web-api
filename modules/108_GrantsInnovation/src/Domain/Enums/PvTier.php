<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * ENEA registry tier of EU manufactured photovoltaic modules: the eligible cost of the modules is enhanced to 130 / 140 / 150 percent.
 */
enum PvTier: string
{
    case None = 'none';
    case Tier130 = 'tier_130';
    case Tier140 = 'tier_140';
    case Tier150 = 'tier_150';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /** Multiplier of the eligible cost of the photovoltaic modules. */
    public function multiplier(): string
    {
        return match ($this) {
            self::None => '1.00',
            self::Tier130 => '1.30',
            self::Tier140 => '1.40',
            self::Tier150 => '1.50',
        };
    }
}
