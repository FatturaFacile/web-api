<?php

declare(strict_types=1);

namespace Modules\Observability\Domain\Enums;

enum IncidentStatus: string
{
    case Open = 'open';
    case Acknowledged = 'acknowledged';
    case Resolved = 'resolved';

    /**
     * @return list<string>
     */
    public static function active(): array
    {
        return [self::Open->value, self::Acknowledged->value];
    }
}
