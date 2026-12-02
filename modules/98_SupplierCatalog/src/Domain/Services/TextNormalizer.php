<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Services;

use DateTimeImmutable;

/**
 * Text and number normalization shared by the parsers and the matching: trimmed UTF-8 text, locale-tolerant decimals, the unit of measure of
 * the supplier files mapped to a short code and the manufacturer part number reduced to its alphanumeric key.
 */
final class TextNormalizer
{
    /**
     * @var array<string, string>
     */
    private const array UNITS = [
        'ST' => 'PCE', 'STK' => 'PCE', 'STÜCK' => 'PCE', 'STUECK' => 'PCE', 'PZ' => 'PCE', 'PZ.' => 'PCE', 'NR' => 'PCE', 'N.' => 'PCE', 'PC' => 'PCE', 'PCS' => 'PCE', 'C62' => 'PCE', 'EA' => 'PCE', 'PCE' => 'PCE',
        'M' => 'MTR', 'MT' => 'MTR', 'MTR' => 'MTR', 'ML' => 'MTR',
        'KG' => 'KGM', 'KGM' => 'KGM', 'G' => 'GRM', 'GRM' => 'GRM', 'L' => 'LTR', 'LT' => 'LTR', 'LTR' => 'LTR',
        'M2' => 'MTK', 'MQ' => 'MTK', 'MTK' => 'MTK', 'M3' => 'MTQ', 'MC' => 'MTQ', 'MTQ' => 'MTQ',
        'SET' => 'SET', 'KIT' => 'SET', 'PAK' => 'PK', 'PK' => 'PK', 'CF' => 'PK', 'CONF' => 'PK', 'KAR' => 'CT', 'CT' => 'CT', 'ROL' => 'RO', 'RO' => 'RO', 'RT' => 'RO', 'PAA' => 'PR', 'PR' => 'PR', 'PA' => 'PR',
    ];

    public static function text(?string $value, int $max = 0): ?string
    {
        if ($value === null) {
            return null;
        }

        $value = trim(preg_replace('/\s+/u', ' ', $value) ?? $value);

        if ($value === '') {
            return null;
        }

        return $max > 0 ? mb_substr($value, 0, $max) : $value;
    }

    /**
     * "1.234,56", "1,234.56", "1234,56" and "1234.56" all read 1234.56; null when the text holds no number.
     */
    public static function decimal(?string $value): ?float
    {
        if ($value === null) {
            return null;
        }

        $value = str_replace([' ', "\u{00A0}", "'", '€', 'CHF', 'EUR'], '', trim($value));

        if ($value === '' || ! preg_match('/^[+-]?[\d.,]+$/', $value)) {
            return null;
        }

        $comma = strrpos($value, ',');
        $dot = strrpos($value, '.');

        if ($comma !== false && $dot !== false) {
            $value = $comma > $dot ? str_replace(',', '.', str_replace('.', '', $value)) : str_replace(',', '', $value);
        } elseif ($comma !== false) {
            $value = substr_count($value, ',') > 1 ? str_replace(',', '', $value) : str_replace(',', '.', $value);
        } elseif (substr_count($value, '.') > 1) {
            $value = str_replace('.', '', $value);
        }

        return is_numeric($value) ? (float) $value : null;
    }

    public static function unit(?string $value): ?string
    {
        $value = self::text($value);

        if ($value === null) {
            return null;
        }

        $key = mb_strtoupper($value);

        return self::UNITS[$key] ?? mb_substr($key, 0, 10);
    }

    /**
     * Comparison key of a manufacturer part number: upper case letters and digits only ("ab-12 / x" gives "AB12X").
     */
    public static function mpnKey(?string $value): ?string
    {
        if ($value === null) {
            return null;
        }

        $key = strtoupper(preg_replace('/[^A-Za-z0-9]+/', '', $value) ?? '');

        return $key === '' ? null : substr($key, 0, 80);
    }

    /**
     * A price unit (the number of articles one price refers to) restricted to the values the standards allow.
     */
    public static function priceUnit(int|float|string|null $value): int
    {
        $number = is_numeric($value) ? (int) round((float) $value) : 1;

        return in_array($number, [1, 10, 100, 1000], true) ? $number : 1;
    }

    public static function date(?string $value): ?string
    {
        $value = self::text($value);

        if ($value === null) {
            return null;
        }

        foreach (['Y-m-d', 'd.m.Y', 'd/m/Y', 'Ymd', 'dmY', 'd-m-Y', 'Y-m-d\TH:i:s'] as $format) {
            $parsed = DateTimeImmutable::createFromFormat('!'.$format, $value);

            if ($parsed !== false && $parsed->format($format) === $value) {
                return $parsed->format('Y-m-d');
            }
        }

        return null;
    }
}
