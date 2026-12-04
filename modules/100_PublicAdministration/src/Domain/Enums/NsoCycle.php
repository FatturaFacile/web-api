<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * The three NSO ordering cycles of the MEF / RGS technical rules.
 */
enum NsoCycle: string
{
    case Simple = 'simple';
    case Complete = 'complete';
    case PreAgreed = 'pre_agreed';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
