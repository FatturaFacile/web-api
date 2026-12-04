<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Modules\SupplierCatalog\Domain\Enums\ImportFormat;

/**
 * Estimates the number of articles of a file with one fast sequential pass in 1 MB chunks (constant memory), so the progress of the import
 * can be shown as a percentage. XML formats count ARTICLE / PRODUCT elements, DATANORM the A and B records, the line formats the non-empty
 * lines; a spreadsheet cannot be counted without reading it and returns null.
 */
final class RowCounter
{
    private const int CHUNK = 1_048_576;

    public function estimate(string $path, ImportFormat $format): ?int
    {
        $pattern = match ($format) {
            ImportFormat::BMECAT_12, ImportFormat::BMECAT_2005 => '/<(?:[A-Za-z0-9_]+:)?(?:ARTICLE|PRODUCT)(?=[\s>])/',
            ImportFormat::DATANORM_4, ImportFormat::DATANORM_5 => '/(?:^|\n)[AB];/',
            default => '/\n/',
        };

        $handle = @fopen($path, 'rb');

        if ($handle === false) {
            return null;
        }

        $head = (string) fread($handle, 4);

        if ($head === "PK\x03\x04") {
            fclose($handle);

            return null;
        }

        if ($format === ImportFormat::ELDAS && str_starts_with(ltrim($head), '<')) {
            $pattern = '/<(?:[A-Za-z0-9_]+:)?(?:ARTICLE|PRODUCT)(?=[\s>])/';
        }

        rewind($handle);

        // Every pattern starts with '<' (XML) or with a line feed, so cutting the window before the last such character keeps a match
        // from being split between two chunks; the cut part is carried into the next window.
        $boundary = str_starts_with($pattern, '/<') ? '<' : "\n";
        $count = 0;
        $carry = '';

        while (! feof($handle)) {
            $chunk = fread($handle, self::CHUNK);

            if ($chunk === false || $chunk === '') {
                break;
            }

            $window = $carry.$chunk;
            $cut = strrpos($window, $boundary);

            if ($cut === false || $cut === 0) {
                $carry = strlen($window) > 4 * self::CHUNK ? substr($window, -64) : $window;

                continue;
            }

            $count += (int) preg_match_all($pattern, substr($window, 0, $cut));
            $carry = substr($window, $cut);
        }

        $count += (int) preg_match_all($pattern, $carry);

        fclose($handle);

        return $count > 0 ? $count : null;
    }
}
