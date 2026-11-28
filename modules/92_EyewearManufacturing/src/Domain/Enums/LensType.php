<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Lens fitted to a variant: demo lens, sun lens of filter category 0 to 4, polarized or an optical material.
 */
enum LensType: string
{
    case DEMO_LENS = 'DEMO_LENS';
    case SUN_CAT_0 = 'SUN_CAT_0';
    case SUN_CAT_1 = 'SUN_CAT_1';
    case SUN_CAT_2 = 'SUN_CAT_2';
    case SUN_CAT_3 = 'SUN_CAT_3';
    case SUN_CAT_4 = 'SUN_CAT_4';
    case POLARIZED = 'POLARIZED';
    case CR39 = 'CR39';
    case POLYCARBONATE = 'POLYCARBONATE';
    case NYLON = 'NYLON';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /** Filter category (0 to 4) of a sun lens, null for the other lenses. */
    public function filterCategory(): ?int
    {
        return match ($this) {
            self::SUN_CAT_0 => 0,
            self::SUN_CAT_1 => 1,
            self::SUN_CAT_2 => 2,
            self::SUN_CAT_3, self::POLARIZED => 3,
            self::SUN_CAT_4 => 4,
            default => null,
        };
    }

    public function isSun(): bool
    {
        return $this->filterCategory() !== null;
    }
}
