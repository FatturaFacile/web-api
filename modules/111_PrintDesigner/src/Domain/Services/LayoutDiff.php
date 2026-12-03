<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services;

use Modules\PrintDesigner\Domain\Support\LayoutWalker;

/**
 * Element level difference between two versions of a layout (by element id): what the version history shows next to each entry.
 */
final class LayoutDiff
{
    /**
     * @param  array<string, mixed>|null  $old
     * @param  array<string, mixed>  $new
     * @return array{added: int, removed: int, changed: int}
     */
    public static function counts(?array $old, array $new): array
    {
        $before = self::byId($old ?? []);
        $after = self::byId($new);
        $changed = 0;

        foreach ($after as $id => $element) {
            if (isset($before[$id]) && self::normalise($before[$id]) !== self::normalise($element)) {
                $changed++;
            }
        }

        return [
            'added' => count(array_diff_key($after, $before)),
            'removed' => count(array_diff_key($before, $after)),
            'changed' => $changed,
        ];
    }

    /**
     * @param  array<string, mixed>  $layout
     * @return array<string, array<string, mixed>>
     */
    private static function byId(array $layout): array
    {
        $map = [];

        foreach (LayoutWalker::flatten($layout) as $element) {
            if (isset($element['id']) && is_string($element['id'])) {
                $map[$element['id']] = $element;
            }
        }

        return $map;
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private static function normalise(array $element): string
    {
        unset($element['abs_x'], $element['abs_y'], $element['parent_id']);
        self::sort($element);

        return (string) json_encode($element);
    }

    /**
     * @param  array<array-key, mixed>  $value
     */
    private static function sort(array &$value): void
    {
        ksort($value);

        foreach ($value as &$child) {
            if (is_array($child) && ! array_is_list($child)) {
                self::sort($child);
            }
        }
    }
}
