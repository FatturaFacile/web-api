<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum SpareHealth: string
{
    use HasValues;

    case Ok = 'ok';
    case Low = 'low';
    case Out = 'out';

    /** Available stock against the minimum threshold: out when nothing is left, low at or below the minimum. */
    public static function classify(float $available, float $minimum): self
    {
        return match (true) {
            $available <= 0.0 => self::Out,
            $available <= $minimum => self::Low,
            default => self::Ok,
        };
    }
}
