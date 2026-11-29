<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Services;

/**
 * Builds the strings engraved or pad printed on the inner temples. A template is a list of segments separated by " | " with {placeholders};
 * a segment whose placeholders are all empty is dropped, so a frame without origin or filter never carries a dangling separator.
 */
final class LaserMarkingFormatter
{
    private const array ORIGINS = ['MADE_IN_ITALY' => 'Made in Italy', 'SWISS_MADE' => 'Swiss Made', 'MADE_IN_EU' => 'Made in EU', 'OTHER' => ''];

    /**
     * @return array<string, string>
     */
    public function context(string $brand, string $model, string $colorName, string $colorCode, string $caliber, string $origin, ?string $lens = null, ?int $filterCategory = null): array
    {
        return [
            'brand' => $brand,
            'model' => $model,
            'color' => $colorName,
            'color_code' => $colorCode,
            'caliber' => $caliber,
            'origin' => self::ORIGINS[$origin] ?? '',
            'lens' => (string) $lens,
            'filter' => $filterCategory === null ? '' : 'CAT '.$filterCategory,
            'ce' => 'CE',
        ];
    }

    /**
     * @param  array<string, string>  $context
     */
    public function render(string $template, array $context): string
    {
        $segments = [];

        foreach (explode(' | ', $template) as $segment) {
            $empty = false;
            $text = (string) preg_replace_callback('/\{(\w+)\}/', static function (array $match) use ($context, &$empty): string {
                $value = trim($context[$match[1]] ?? '');
                $empty = $empty || $value === '';

                return $value;
            }, $segment);

            if (! $empty && trim($text) !== '') {
                $segments[] = trim($text);
            }
        }

        return implode(' | ', $segments);
    }
}
