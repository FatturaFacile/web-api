<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

/**
 * Traffic light of a peremptory deadline.
 */
enum UrgencyLevel: string
{
    case CriticalRed = 'critical_red';
    case WarningAmber = 'warning_amber';
    case NormalGreen = 'normal_green';
    case ExpiredBlack = 'expired_black';

    public function rank(): int
    {
        return match ($this) {
            self::ExpiredBlack => 0,
            self::CriticalRed => 1,
            self::WarningAmber => 2,
            self::NormalGreen => 3,
        };
    }
}
