<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Domain\Enums;

/**
 * Who approves a step of a leave approval chain: the line manager of the employee, anybody holding a role in the
 * tenant (for instance HR) or a named user.
 */
enum ApproverKind: string
{
    case LineManager = 'line_manager';
    case Role = 'role';
    case User = 'user';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
