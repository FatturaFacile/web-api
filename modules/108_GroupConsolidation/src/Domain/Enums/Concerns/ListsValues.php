<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums\Concerns;

/**
 * The string values of a backed enum, for validation rules and the dictionary endpoint.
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
