<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Position of a wheel on the vehicle: front left, front right, rear left, rear right. The label code is the one printed on the storage labels
 * (AS anteriore sinistro, AD anteriore destro, PS posteriore sinistro, PD posteriore destro).
 */
enum WheelPosition: string
{
    use HasValues;

    case FL = 'fl';
    case FR = 'fr';
    case RL = 'rl';
    case RR = 'rr';

    public function labelCode(): string
    {
        return match ($this) {
            self::FL => 'AS',
            self::FR => 'AD',
            self::RL => 'PS',
            self::RR => 'PD',
        };
    }

    /**
     * Column of the tread depth of this wheel on the deposit.
     */
    public function treadColumn(): string
    {
        return 'tread_depth_'.$this->value.'_mm';
    }
}
