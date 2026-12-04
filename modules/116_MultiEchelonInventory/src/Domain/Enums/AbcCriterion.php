<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * The metric the items are ranked by in the ABC dimension.
 */
enum AbcCriterion: string
{
    case Revenue = 'revenue';
    case ContributionMargin = 'contribution_margin';
    case PickFrequency = 'pick_frequency';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
