<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use DateTimeInterface;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use OpenSpout\Reader\ODS\Options as OdsOptions;
use OpenSpout\Reader\ODS\Reader as OdsReader;
use OpenSpout\Reader\XLSX\Options as XlsxOptions;
use OpenSpout\Reader\XLSX\Reader as XlsxReader;
use PhpOffice\PhpSpreadsheet\IOFactory;
use Throwable;

/**
 * Reads a CSV text or a spreadsheet (xlsx, ods, legacy xls) into a grid of raw rows: delimiter and encoding are detected unless the profile fixes them,
 * the text encoding is converted to UTF-8 (BOM removed), quoted multi-line cells are kept whole.
 */
final class TabularGridReader
{
    private const array DELIMITERS = [',', ';', "\t", '|'];

    /**
     * @return array{rows: list<list<mixed>>, is_spreadsheet: bool, delimiter: string|null, encoding: string|null}
     *
     * @throws StatementParseException
     */
    public function read(string $content, ParserConfig $config): array
    {
        if ($this->isSpreadsheet($content)) {
            return ['rows' => $this->spreadsheet($content, $config->sheetIndex), 'is_spreadsheet' => true, 'delimiter' => null, 'encoding' => null];
        }

        [$text, $encoding] = $this->decode($content, $config->encoding);
        $delimiter = $config->delimiter === 'auto' ? $this->detectDelimiter($text, $config) : $config->delimiter;

        return ['rows' => $this->csv($text, $delimiter, $config), 'is_spreadsheet' => false, 'delimiter' => $delimiter, 'encoding' => $encoding];
    }

    public function isSpreadsheet(string $content): bool
    {
        return str_starts_with($content, "PK\x03\x04") || str_starts_with($content, "\xD0\xCF\x11\xE0");
    }

    /**
     * @return array{0: string, 1: string} the UTF-8 text and the encoding it was read as
     */
    private function decode(string $content, string $encoding): array
    {
        $content = str_starts_with($content, "\xEF\xBB\xBF") ? substr($content, 3) : $content;

        if ($encoding === 'auto') {
            $encoding = mb_check_encoding($content, 'UTF-8') ? 'UTF-8' : 'Windows-1252';
        }

        return [$encoding === 'UTF-8' ? $content : mb_convert_encoding($content, 'UTF-8', $encoding), $encoding];
    }

    /**
     * The delimiter that gives the most regular column count over the first lines.
     */
    private function detectDelimiter(string $text, ParserConfig $config): string
    {
        $sample = array_slice(array_values(array_filter(preg_split('/\R/', $text) ?: [], static fn (string $line): bool => trim($line) !== '')), 0, 15);
        $best = ',';
        $bestScore = 0;

        foreach (self::DELIMITERS as $delimiter) {
            $counts = array_map(fn (string $line): int => count(str_getcsv($line, $delimiter, $config->enclosure, $config->escape)) - 1, $sample);
            $max = $counts === [] ? 0 : max($counts);

            if ($max === 0) {
                continue;
            }

            $score = count(array_filter($counts, static fn (int $count): bool => $count === $max)) * 1000 + $max;

            if ($score > $bestScore) {
                $bestScore = $score;
                $best = $delimiter;
            }
        }

        return $best;
    }

    /**
     * @return list<list<mixed>>
     */
    private function csv(string $text, string $delimiter, ParserConfig $config): array
    {
        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            throw new StatementParseException('csv_unreadable');
        }

        fwrite($stream, $text);
        rewind($stream);
        $rows = [];

        while (($row = fgetcsv($stream, null, $delimiter, $config->enclosure, $config->escape)) !== false) {
            $rows[] = $row === [null] ? [] : array_map(static fn (?string $cell): ?string => $cell === null ? null : trim($cell), $row);
        }

        fclose($stream);

        return $rows;
    }

    /**
     * @return list<list<mixed>>
     */
    private function spreadsheet(string $content, int $sheetIndex): array
    {
        $path = tempnam(sys_get_temp_dir(), 'bsi');

        if ($path === false || file_put_contents($path, $content) === false) {
            throw new StatementParseException('spreadsheet_unreadable');
        }

        try {
            if (str_starts_with($content, "\xD0\xCF\x11\xE0")) {
                return $this->legacyXls($path, $sheetIndex);
            }

            $isOds = str_contains(substr($content, 0, 400), 'application/vnd.oasis.opendocument.spreadsheet');
            $reader = $isOds ? new OdsReader(new OdsOptions) : new XlsxReader(new XlsxOptions);
            $rows = [];

            try {
                $reader->open($path);

                foreach ($reader->getSheetIterator() as $sheet) {
                    if ($sheet->getIndex() !== $sheetIndex) {
                        continue;
                    }

                    foreach ($sheet->getRowIterator() as $row) {
                        $rows[] = $this->trimRow($row->toArray());
                    }

                    break;
                }
            } finally {
                $reader->close();
            }

            return $rows;
        } catch (StatementParseException $e) {
            throw $e;
        } catch (Throwable $e) {
            throw new StatementParseException('spreadsheet_unreadable', [], $e->getMessage());
        } finally {
            @unlink($path);
        }
    }

    /**
     * @return list<list<mixed>>
     */
    private function legacyXls(string $path, int $sheetIndex): array
    {
        $book = IOFactory::createReader('Xls')->load($path);
        $sheet = $book->getSheet(min($sheetIndex, $book->getSheetCount() - 1));
        $rows = [];

        foreach ($sheet->toArray(null, true, false, false) as $row) {
            $rows[] = $this->trimRow(array_values($row));
        }

        $book->disconnectWorksheets();

        return $rows;
    }

    /**
     * @param  array<int, mixed>  $row
     * @return list<mixed>
     */
    private function trimRow(array $row): array
    {
        $row = array_map(static fn (mixed $cell): mixed => is_string($cell) ? trim($cell) : $cell, array_values($row));

        while ($row !== [] && ($row[count($row) - 1] === null || $row[count($row) - 1] === '')) {
            array_pop($row);
        }

        return $row;
    }

    /**
     * Display text of a raw cell (the column mapper preview).
     */
    public static function cellText(mixed $cell): string
    {
        return match (true) {
            $cell === null => '',
            $cell instanceof DateTimeInterface => $cell->format('Y-m-d H:i:s'),
            is_bool($cell) => $cell ? '1' : '0',
            is_float($cell) => rtrim(rtrim(number_format($cell, 8, '.', ''), '0'), '.'),
            default => (string) $cell,
        };
    }
}
