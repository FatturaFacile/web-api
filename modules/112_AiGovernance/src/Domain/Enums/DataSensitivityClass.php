<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * Sensitivity of the data of an AI request. Confidential and restricted data may only reach a sovereign route.
 */
enum DataSensitivityClass: string
{
    use HasValues;

    case PUBLIC = 'public';
    case INTERNAL = 'internal';
    case CONFIDENTIAL = 'confidential';
    case RESTRICTED_HR_HEALTH_LEGAL = 'restricted_hr_health_legal';

    public function level(): int
    {
        return match ($this) {
            self::PUBLIC => 0,
            self::INTERNAL => 1,
            self::CONFIDENTIAL => 2,
            self::RESTRICTED_HR_HEALTH_LEGAL => 3,
        };
    }

    public function requiresSovereignRoute(): bool
    {
        return $this->level() >= self::CONFIDENTIAL->level();
    }

    public static function highest(self $a, self $b): self
    {
        return $a->level() >= $b->level() ? $a : $b;
    }
}
