<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Modules\SupplierCatalog\Domain\Services\TextNormalizer;

/**
 * Splits one line of a positional (fixed width) or delimited text format into named fields.
 */
final class TextRecord
{
    /**
     * The delimiter of a line when it has at least `$minimum` of ';', '|' or tab, null for a positional line.
     */
    public static function delimiter(string $line, int $minimum = 3): ?string
    {
        $best = null;
        $bestCount = 0;

        foreach ([';', '|', "\t"] as $candidate) {
            $count = substr_count($line, $candidate);

            if ($count >= $minimum && $count > $bestCount) {
                $best = $candidate;
                $bestCount = $count;
            }
        }

        return $best;
    }

    /**
     * @param  list<array{0: string, 1: int}>  $layout  [field name, width] in file order
     * @return array<string, string>
     */
    public static function fixed(string $line, array $layout): array
    {
        $fields = [];
        $offset = 0;

        foreach ($layout as [$name, $width]) {
            $fields[$name] = trim(mb_substr($line, $offset, $width));
            $offset += $width;
        }

        return $fields;
    }

    /**
     * @param  list<string>  $names  field names in column order
     * @return array<string, string>
     */
    public static function delimited(string $line, string $delimiter, array $names): array
    {
        $cells = str_getcsv($line, $delimiter, '"', '');
        $fields = [];

        foreach ($names as $index => $name) {
            $fields[$name] = trim((string) ($cells[$index] ?? ''));
        }

        return $fields;
    }

    /**
     * A number written without decimal separator carries `$implicitDecimals` implied decimals ("12500" with 2 reads 125.00).
     */
    public static function number(string $raw, int $implicitDecimals = 2): ?float
    {
        $raw = trim($raw);

        if ($raw === '') {
            return null;
        }

        if (preg_match('/^[+-]?\d+$/', $raw) === 1) {
            return (float) $raw / (10 ** max(0, $implicitDecimals));
        }

        return TextNormalizer::decimal($raw);
    }
}
