<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * Kind of personnel contribution booked on a timesheet.
 */
enum ContributionType: string
{
    case RdIt = 'RD_IT';
    case InnosuisseInKindCh = 'Innosuisse_InKind_CH';
    case SefriHorizonCh = 'SefriHorizon_CH';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function appliesHourlyCap(): bool
    {
        return $this === self::InnosuisseInKindCh;
    }
}
