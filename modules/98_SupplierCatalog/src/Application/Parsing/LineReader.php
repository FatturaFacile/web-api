<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Generator;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;

/**
 * Line-by-line reader of the text formats: one line in memory at a time, the legacy single-byte charsets (Windows-1252, ISO-8859-1, CP850)
 * converted to UTF-8, the byte order mark and the line ending removed. Blank lines are skipped but still counted in the line number.
 */
final class LineReader
{
    /**
     * @return Generator<int, string> line number => text
     */
    public static function lines(string $path, string $charset = 'UTF-8'): Generator
    {
        $handle = @fopen($path, 'rb');

        if ($handle === false) {
            throw SupplierCatalogException::because('file_unreadable');
        }

        $number = 0;

        try {
            while (($line = fgets($handle)) !== false) {
                $number++;
                $line = rtrim($line, "\r\n");

                if ($number === 1 && str_starts_with($line, "\xEF\xBB\xBF")) {
                    $line = substr($line, 3);
                }

                if (trim($line) === '') {
                    continue;
                }

                if (strcasecmp($charset, 'UTF-8') !== 0) {
                    $line = mb_convert_encoding($line, 'UTF-8', $charset);
                } elseif (! mb_check_encoding($line, 'UTF-8')) {
                    $line = mb_convert_encoding($line, 'UTF-8', 'Windows-1252');
                }

                yield $number => $line;
            }
        } finally {
            fclose($handle);
        }
    }

    /**
     * The charset of a text file: UTF-8 when the first 64 KB decode as UTF-8, the legacy charset of the format otherwise.
     */
    public static function detectCharset(string $path, string $legacy): string
    {
        $handle = @fopen($path, 'rb');

        if ($handle === false) {
            return 'UTF-8';
        }

        $sample = (string) fread($handle, 65536);
        fclose($handle);

        if (str_starts_with($sample, "\xEF\xBB\xBF")) {
            return 'UTF-8';
        }

        // A multi-byte character may be cut by the end of the sample, but only when the sample is not the whole file.
        $maxTrim = strlen($sample) >= 65536 ? 3 : 0;

        for ($trim = 0; $trim <= $maxTrim; $trim++) {
            if (mb_check_encoding($trim === 0 ? $sample : substr($sample, 0, -$trim), 'UTF-8')) {
                return 'UTF-8';
            }
        }

        return $legacy;
    }
}
