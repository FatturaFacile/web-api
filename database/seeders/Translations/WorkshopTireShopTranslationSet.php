<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Shared mechanics of the translation classes of the workshop and tire shop vertical (Mod 124): each entry is [it, en, de, fr]; the Italian text serves it-CH
 * and it-IT, the German text de-CH and the French text fr-CH.
 */
abstract class WorkshopTireShopTranslationSet
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    abstract public static function definitions(): array;

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (static::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    /**
     * Prefixes the keys of a section: the rows are [suffix, it, en, de, fr].
     *
     * @param  list<array{0: string, 1: string, 2: string, 3: string, 4: string}>  $rows
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    protected static function section(string $prefix, array $rows): array
    {
        $section = [];

        foreach ($rows as $row) {
            $section[$prefix.'.'.$row[0]] = [$row[1], $row[2], $row[3], $row[4]];
        }

        return $section;
    }
}
