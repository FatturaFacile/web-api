<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums\Concerns;

/**
 * The backing values of a string enum, for validation rules and reference payloads.
 */
trait ListsValues
{
    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
