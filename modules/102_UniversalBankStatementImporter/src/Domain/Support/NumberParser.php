<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Support;

use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;

/**
 * Reads the amounts of statement files: Swiss `1'234.56`, European `1.234,56`, US `1,234.56`, SWIFT `1234,56`, negatives written as `-12.30`, `(12.30)`,
 * `12.30-` or `−12.30`, with currency codes and symbols around the number. The result is a plain decimal string.
 */
final class NumberParser
{
    /**
     * @param  string|null  $decimal  Decimal separator of the profile; null detects it from the text.
     * @param  string|null  $thousands  Thousands separator of the profile (ignored when the decimal separator is detected).
     * @return string|null null for an empty cell
     *
     * @throws StatementParseException when the text is not a number
     */
    public static function parse(string|int|float|null $raw, ?string $decimal = null, ?string $thousands = null): ?string
    {
        if ($raw === null) {
            return null;
        }

        if (is_int($raw)) {
            return (string) $raw;
        }

        if (is_float($raw)) {
            return rtrim(rtrim(number_format($raw, 8, '.', ''), '0'), '.') ?: '0';
        }

        $text = trim(str_replace(["\u{00A0}", "\u{202F}", ' ', "\t"], '', $raw));

        if ($text === '' || $text === '-') {
            return null;
        }

        $negative = false;

        if (preg_match('/^\((.*)\)$/u', $text, $m) === 1) {
            $negative = true;
            $text = $m[1];
        }

        $text = str_replace('−', '-', $text);
        // Currency codes and symbols (CHF, EUR, $, €) around the figure.
        $text = (string) preg_replace('/[^\d.,\'’\-+]/u', '', $text);

        if (str_ends_with($text, '-')) {
            $negative = ! $negative;
            $text = substr($text, 0, -1);
        }

        if (str_starts_with($text, '-')) {
            $negative = ! $negative;
            $text = substr($text, 1);
        } elseif (str_starts_with($text, '+')) {
            $text = substr($text, 1);
        }

        $text = str_replace(["'", '’'], '', $text);

        if ($text === '' || preg_match('/^[\d.,]+$/', $text) !== 1) {
            throw new StatementParseException('invalid_number', ['value' => $raw]);
        }

        $number = $decimal !== null ? self::withDecimal($text, $decimal, $thousands) : self::detect($text);

        if (preg_match('/^\d+(\.\d+)?$/', $number) !== 1) {
            throw new StatementParseException('invalid_number', ['value' => $raw]);
        }

        $number = ltrim($number, '0');
        $number = $number === '' || $number[0] === '.' ? '0'.$number : $number;

        return ($negative && trim($number, '0.') !== '' ? '-' : '').$number;
    }

    private static function withDecimal(string $text, string $decimal, ?string $thousands): string
    {
        if ($decimal === '.' || $decimal === ',') {
            $other = $decimal === '.' ? ',' : '.';

            if ($thousands !== null && $thousands !== $other && $thousands !== '\'' && $thousands !== ' ' && $thousands !== $decimal) {
                $text = str_replace($thousands, '', $text);
            }

            $text = str_replace($other, '', $text);

            return substr_count($text, $decimal) > 1 ? '' : str_replace($decimal, '.', $text);
        }

        return str_replace([',', '.'], ['', '.'], $text);
    }

    /**
     * Without a configured separator the last separator is the decimal one when both kinds occur, or when a single one has a number of digits after it
     * different from three; a lone separator followed by exactly three digits is a thousands separator (`1,234`).
     */
    private static function detect(string $text): string
    {
        $lastDot = strrpos($text, '.');
        $lastComma = strrpos($text, ',');

        if ($lastDot === false && $lastComma === false) {
            return $text;
        }

        if ($lastDot !== false && $lastComma !== false) {
            $decimal = $lastDot > $lastComma ? '.' : ',';
            $thousands = $decimal === '.' ? ',' : '.';

            return substr_count($text, $decimal) > 1 ? '' : str_replace($decimal, '.', str_replace($thousands, '', $text));
        }

        $separator = $lastDot !== false ? '.' : ',';
        $count = substr_count($text, $separator);
        $digitsAfter = strlen($text) - (int) strrpos($text, $separator) - 1;

        if ($count > 1 || $digitsAfter === 3) {
            // Grouping only when every group has three digits.
            return preg_match('/^\d{1,3}(?:'.preg_quote($separator, '/').'\d{3})+$/', $text) === 1 ? str_replace($separator, '', $text) : '';
        }

        return str_replace($separator, '.', $text);
    }
}
