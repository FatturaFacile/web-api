<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Support;

/**
 * Reads the layout schema. Container children are positioned relative to their container; the walker flattens the tree and adds the absolute position.
 */
final class LayoutWalker
{
    public const array TYPES = [
        'text', 'rich_text', 'field', 'table', 'image', 'barcode', 'qr_code', 'container', 'divider', 'page_number', 'swiss_qr_bill', 'signature_box', 'legal_footer',
    ];

    /**
     * @param  array<string, mixed>  $layout
     * @return list<array<string, mixed>>
     */
    public static function elements(array $layout): array
    {
        $elements = $layout['elements'] ?? [];

        return is_array($elements) ? array_values(array_filter($elements, 'is_array')) : [];
    }

    /**
     * Every element of the tree with `abs_x`, `abs_y` (page coordinates) and `parent_id`.
     *
     * @param  array<string, mixed>  $layout
     * @return list<array<string, mixed>>
     */
    public static function flatten(array $layout): array
    {
        $flat = [];
        self::collect(self::elements($layout), 0.0, 0.0, null, $flat);

        return $flat;
    }

    /**
     * @param  array<string, mixed>  $layout
     * @return list<array<string, mixed>>
     */
    public static function ofType(array $layout, string $type): array
    {
        return array_values(array_filter(self::flatten($layout), static fn (array $element): bool => ($element['type'] ?? null) === $type));
    }

    /**
     * Every `{{binding}}`, binding path and table column path the layout reads (the data paths, no braces).
     *
     * @param  array<string, mixed>  $layout
     * @return list<string>
     */
    public static function boundPaths(array $layout): array
    {
        $paths = [];

        foreach (self::flatten($layout) as $element) {
            foreach ([(string) ($element['content'] ?? ''), (string) ($element['barcode']['value'] ?? '')] as $text) {
                array_push($paths, ...BindingText::bindings($text));
            }

            if (is_string($element['binding'] ?? null) && $element['binding'] !== '') {
                $paths[] = BindingText::strip($element['binding']);
            }

            foreach ((array) ($element['table']['columns'] ?? []) as $column) {
                if (is_array($column) && is_string($column['key'] ?? null)) {
                    $paths[] = BindingText::strip($column['key']);
                }
            }
        }

        return array_values(array_unique($paths));
    }

    /**
     * @param  list<array<string, mixed>>  $elements
     * @param  list<array<string, mixed>>  $flat
     */
    private static function collect(array $elements, float $offsetX, float $offsetY, ?string $parent, array &$flat): void
    {
        foreach ($elements as $element) {
            $x = (float) ($element['x'] ?? 0);
            $y = (float) ($element['y'] ?? 0);
            $element['abs_x'] = $offsetX + $x;
            $element['abs_y'] = $offsetY + $y;
            $element['parent_id'] = $parent;
            $children = is_array($element['children'] ?? null) ? array_values(array_filter($element['children'], 'is_array')) : [];
            $flat[] = $element;

            if ($children !== []) {
                self::collect($children, $element['abs_x'], $element['abs_y'], isset($element['id']) ? (string) $element['id'] : null, $flat);
            }
        }
    }
}
