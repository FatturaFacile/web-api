<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum ComplianceStatus: string
{
    case Compliant = 'compliant';
    case ExpiringSoon = 'expiring_soon';
    case Overdue = 'overdue';
    case Submitted = 'submitted';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
