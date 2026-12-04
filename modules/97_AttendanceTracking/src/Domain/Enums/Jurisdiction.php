<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

/**
 * The labour law regime that applies to an employee: Switzerland (ArG, OLL 1, CO) or Italy (D.Lgs. 66/2003).
 */
enum Jurisdiction: string
{
    use HasValues;

    case Switzerland = 'CH';
    case Italy = 'IT';

    public static function fromCountry(?string $country): self
    {
        return strtoupper((string) $country) === 'CH' ? self::Switzerland : self::Italy;
    }

    public function timezone(): string
    {
        return match ($this) {
            self::Switzerland => 'Europe/Zurich',
            self::Italy => 'Europe/Rome',
        };
    }

    /** First hour (local) of the night window: 23:00 for ArG art. 10, 22:00 for the Italian collective agreements. */
    public function nightStartHour(): int
    {
        return match ($this) {
            self::Switzerland => 23,
            self::Italy => 22,
        };
    }

    /** Hour (local) at which the night window ends. */
    public function nightEndHour(): int
    {
        return 6;
    }
}
