<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Support;

/**
 * `{{Data.Path}}` placeholders of the texts of a template.
 */
final class BindingText
{
    /** `{{Document.Number}}` becomes `Document.Number`. */
    public static function strip(string $fieldPath): string
    {
        return trim((string) preg_replace('/^\{\{\s*|\s*\}\}$/', '', trim($fieldPath)));
    }

    /**
     * The data paths a text refers to with `{{...}}`.
     *
     * @return list<string>
     */
    public static function bindings(string $text): array
    {
        preg_match_all('/\{\{\s*([^{}]+?)\s*\}\}/', $text, $matches);

        return array_values(array_unique($matches[1]));
    }

    /**
     * Replaces every placeholder with the value `$resolve` returns for its path.
     *
     * @param  callable(string): string  $resolve
     */
    public static function replace(string $text, callable $resolve): string
    {
        return (string) preg_replace_callback('/\{\{\s*([^{}]+?)\s*\}\}/', static fn (array $match): string => $resolve($match[1]), $text);
    }
}
