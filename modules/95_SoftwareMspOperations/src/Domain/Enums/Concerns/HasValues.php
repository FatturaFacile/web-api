<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums\Concerns;

/**
 * Backed enum helper: the list of stored values (validation rules, catalogue payloads).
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
