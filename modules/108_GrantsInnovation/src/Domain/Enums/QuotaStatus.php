<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * State of an annual F24 compensation quota.
 */
enum QuotaStatus: string
{
    case Locked = 'locked';
    case Available = 'available';
    case PartiallyUsed = 'partially_used';
    case Exhausted = 'exhausted';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
