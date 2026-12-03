<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums\Concerns;

/**
 * Value list of a backed enum, for validation rules and the dictionary endpoint.
 */
trait HasValues
{
    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
