<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Domain\Support;

/**
 * Numbers as the platforms hand them over: "2", "2.5", "2,5", " 3 " or the digits of a PIN with spaces. Spoken number words are resolved by the
 * platform (AMAZON.NUMBER) before they reach this class.
 */
final class SpokenNumber
{
    public static function decimal(string|int|float|bool|null $value): ?float
    {
        if ($value === null || is_bool($value)) {
            return null;
        }

        if (is_int($value) || is_float($value)) {
            return (float) $value;
        }

        $text = str_replace([' ', "'"], '', trim($value));

        if ($text === '') {
            return null;
        }

        if (substr_count($text, ',') === 1 && ! str_contains($text, '.')) {
            $text = str_replace(',', '.', $text);
        } else {
            $text = str_replace(',', '', $text);
        }

        return is_numeric($text) ? (float) $text : null;
    }

    /**
     * Quantity string with up to four decimals, as the warehouse services take it.
     */
    public static function quantity(float $value): string
    {
        return rtrim(rtrim(number_format($value, 4, '.', ''), '0'), '.') ?: '0';
    }
}
