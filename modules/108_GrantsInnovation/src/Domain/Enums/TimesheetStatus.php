<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * Workflow of a timesheet: draft, submitted, signed by researcher and project manager, certified.
 */
enum TimesheetStatus: string
{
    case Draft = 'draft';
    case Submitted = 'submitted';
    case Signed = 'signed';
    case Certified = 'certified';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function isLocked(): bool
    {
        return in_array($this, [self::Signed, self::Certified], true);
    }
}
