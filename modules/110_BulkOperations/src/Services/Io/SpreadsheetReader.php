<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Io;

use DateTimeInterface;
use Generator;
use InvalidArgumentException;
use OpenSpout\Reader\XLSX\Reader as XlsxReader;

/**
 * Streaming reader of the files a bulk import accepts (CSV with an auto-detected delimiter and encoding, and XLSX). Rows are yielded one at
 * a time so a file of 100,000 lines never has to fit in memory. Blank rows and rows whose first cell starts with `#` (the hint and example
 * rows of the downloadable templates) are skipped; the first row left is the header.
 */
final class SpreadsheetReader
{
    public const array DELIMITERS = [',', ';', "\t", '|'];

    public const array ENCODINGS = ['UTF-8', 'ISO-8859-1', 'Windows-1252'];

    private const int SampleBytes = 65536;

    public function extension(string $fileName): string
    {
        $extension = strtolower(pathinfo($fileName, PATHINFO_EXTENSION));

        return match ($extension) {
            'xlsx' => 'xlsx',
            'csv', 'txt', 'tsv' => 'csv',
            default => throw new InvalidArgumentException("Unsupported import file type [{$extension}]."),
        };
    }

    public function detectEncoding(string $path): string
    {
        $sample = (string) file_get_contents($path, false, null, 0, self::SampleBytes);

        if (str_starts_with($sample, "\xEF\xBB\xBF") || $sample === '' || mb_check_encoding($sample, 'UTF-8')) {
            return 'UTF-8';
        }

        // A multi-byte character cut by the sample limit must not make a valid UTF-8 file look like a legacy code page
        if (strlen($sample) === self::SampleBytes && mb_check_encoding(mb_substr($sample, 0, -1, 'UTF-8'), 'UTF-8')) {
            return 'UTF-8';
        }

        return 'Windows-1252';
    }

    public function detectDelimiter(string $path, string $encoding = 'UTF-8'): string
    {
        $handle = fopen($path, 'rb');

        if ($handle === false) {
            return ',';
        }

        $line = '';

        while (($candidate = fgets($handle)) !== false) {
            $candidate = $this->convert($this->stripBom($candidate), $encoding);

            if (trim($candidate) !== '' && ! str_starts_with(ltrim($candidate), '#')) {
                $line = $candidate;
                break;
            }
        }

        fclose($handle);

        $best = ',';
        $bestCount = 0;

        foreach ([';', ',', "\t", '|'] as $delimiter) {
            $count = $this->countOutsideQuotes($line, $delimiter);

            if ($count > $bestCount) {
                $best = $delimiter;
                $bestCount = $count;
            }
        }

        return $best;
    }

    /**
     * @return Generator<int, list<string|null>> physical row number (1 based, as in a spreadsheet) => cells
     */
    public function rows(string $path, string $extension, string $delimiter = ',', string $encoding = 'UTF-8'): Generator
    {
        return $extension === 'xlsx' ? $this->xlsxRows($path) : $this->csvRows($path, $delimiter, $encoding);
    }

    /**
     * Header and number of data rows of a file, read in one streaming pass.
     *
     * @return array{headers: list<string>, total_rows: int}
     */
    public function inspect(string $path, string $extension, string $delimiter, string $encoding): array
    {
        $headers = null;
        $total = 0;

        foreach ($this->rows($path, $extension, $delimiter, $encoding) as $cells) {
            if ($headers === null) {
                $headers = array_map(static fn (?string $cell): string => trim((string) $cell), $cells);

                continue;
            }

            $total++;
        }

        return ['headers' => $headers ?? [], 'total_rows' => $total];
    }

    /**
     * @return Generator<int, list<string|null>>
     */
    private function csvRows(string $path, string $delimiter, string $encoding): Generator
    {
        $handle = fopen($path, 'rb');

        if ($handle === false) {
            throw new InvalidArgumentException('The import file cannot be opened.');
        }

        try {
            $number = 0;

            while (($cells = fgetcsv($handle, 0, $delimiter, '"', '')) !== false) {
                $number++;

                if ($number === 1 && isset($cells[0])) {
                    $cells[0] = $this->stripBom((string) $cells[0]);
                }

                $row = array_map(fn (?string $cell): ?string => $cell === null ? null : $this->convert($cell, $encoding), $cells);

                if ($this->isSkippable($row)) {
                    continue;
                }

                yield $number => $row;
            }
        } finally {
            fclose($handle);
        }
    }

    /**
     * @return Generator<int, list<string|null>>
     */
    private function xlsxRows(string $path): Generator
    {
        $reader = new XlsxReader;
        $reader->open($path);

        try {
            foreach ($reader->getSheetIterator() as $sheet) {
                $number = 0;

                foreach ($sheet->getRowIterator() as $row) {
                    $number++;
                    $cells = array_map(static function (mixed $cell): ?string {
                        if ($cell instanceof DateTimeInterface) {
                            return $cell->format('Y-m-d');
                        }

                        if (is_bool($cell)) {
                            return $cell ? 'true' : 'false';
                        }

                        return $cell === null ? null : (string) $cell;
                    }, $row->toArray());

                    if ($this->isSkippable($cells)) {
                        continue;
                    }

                    yield $number => array_values($cells);
                }

                // Only the first sheet carries data; the other sheets of a template hold instructions
                break;
            }
        } finally {
            $reader->close();
        }
    }

    /**
     * @param  array<int, string|null>  $row
     */
    private function isSkippable(array $row): bool
    {
        $filled = array_filter($row, static fn (?string $cell): bool => $cell !== null && trim($cell) !== '');

        if ($filled === []) {
            return true;
        }

        $first = $row[array_key_first($row)] ?? null;

        return is_string($first) && str_starts_with(ltrim($first), '#');
    }

    private function convert(string $value, string $encoding): string
    {
        return $encoding === 'UTF-8' ? $value : mb_convert_encoding($value, 'UTF-8', $encoding);
    }

    private function stripBom(string $value): string
    {
        return str_starts_with($value, "\xEF\xBB\xBF") ? substr($value, 3) : $value;
    }

    private function countOutsideQuotes(string $line, string $delimiter): int
    {
        $count = 0;
        $quoted = false;

        foreach (str_split($line) as $char) {
            if ($char === '"') {
                $quoted = ! $quoted;
            } elseif ($char === $delimiter && ! $quoted) {
                $count++;
            }
        }

        return $count;
    }
}
