<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * Utilisation band of a credit line.
 */
enum TrafficLight: string
{
    use HasValues;

    case GREEN = 'GREEN';
    case AMBER = 'AMBER';
    case RED = 'RED';

    public static function forPercentage(float $percentage): self
    {
        return match (true) {
            $percentage >= 90.0 => self::RED,
            $percentage >= 70.0 => self::AMBER,
            default => self::GREEN,
        };
    }
}
