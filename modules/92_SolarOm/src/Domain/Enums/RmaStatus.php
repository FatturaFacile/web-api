<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum RmaStatus: string
{
    case None = 'none';
    case Draft = 'draft';
    case Submitted = 'submitted';
    case Accepted = 'accepted';
    case Rejected = 'rejected';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
