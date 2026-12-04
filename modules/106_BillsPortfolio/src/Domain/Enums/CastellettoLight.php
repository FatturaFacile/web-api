<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * Traffic light of the castelletto utilisation: green below 70 per cent, amber below 90, red from 90.
 */
enum CastellettoLight: string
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
