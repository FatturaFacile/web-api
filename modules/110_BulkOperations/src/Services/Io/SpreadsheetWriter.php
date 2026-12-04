<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Io;

use App\Services\Security\CsvFormulaNeutralizer;
use InvalidArgumentException;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer as XlsxWriter;

/**
 * Streaming writer of CSV (configurable delimiter, optional UTF-8 byte order mark, formula neutralisation) and XLSX files: rows are
 * written as they are produced, so an export of 100,000 lines keeps a constant memory footprint. XLSX files may carry extra sheets
 * (the instructions sheet of a template).
 */
final class SpreadsheetWriter
{
    /** @var resource|null */
    private $handle;

    private ?XlsxWriter $xlsx = null;

    private function __construct(
        private readonly string $format,
        private readonly string $delimiter,
    ) {}

    public static function open(string $path, string $format, string $delimiter = ';', bool $bom = true): self
    {
        if (! in_array($format, ['csv', 'xlsx'], true)) {
            throw new InvalidArgumentException("Unsupported output format [{$format}].");
        }

        if (! in_array($delimiter, SpreadsheetReader::DELIMITERS, true)) {
            throw new InvalidArgumentException('Unsupported CSV delimiter.');
        }

        $writer = new self($format, $delimiter);

        if ($format === 'xlsx') {
            $writer->xlsx = new XlsxWriter;
            $writer->xlsx->openToFile($path);

            return $writer;
        }

        $handle = fopen($path, 'wb');

        if ($handle === false) {
            throw new InvalidArgumentException('The output file cannot be created.');
        }

        $writer->handle = $handle;

        if ($bom) {
            fwrite($handle, "\xEF\xBB\xBF");
        }

        return $writer;
    }

    /**
     * @param  array<int, mixed>  $cells
     */
    public function write(array $cells): void
    {
        $cells = array_map(static fn (mixed $cell): mixed => is_bool($cell) ? ($cell ? 'true' : 'false') : ($cell ?? ''), array_values($cells));

        if ($this->xlsx !== null) {
            $this->xlsx->addRow(Row::fromValues($cells));

            return;
        }

        $line = implode($this->delimiter, array_map(
            fn (mixed $cell): string => '"'.str_replace('"', '""', CsvFormulaNeutralizer::neutralize($cell)).'"',
            $cells,
        ));

        fwrite($this->handle, $line."\r\n");
    }

    /**
     * Names the sheet being written (XLSX only; ignored for CSV).
     */
    public function renameSheet(string $name): void
    {
        $this->xlsx?->getCurrentSheet()->setName(mb_substr($name, 0, 31));
    }

    /**
     * Starts an additional sheet (XLSX only; ignored for CSV).
     */
    public function newSheet(string $name): void
    {
        if ($this->xlsx === null) {
            return;
        }

        $sheet = $this->xlsx->addNewSheetAndMakeItCurrent();
        $sheet->setName(mb_substr($name, 0, 31));
    }

    public function close(): void
    {
        if ($this->xlsx !== null) {
            $this->xlsx->close();
            $this->xlsx = null;

            return;
        }

        if (is_resource($this->handle)) {
            fclose($this->handle);
            $this->handle = null;
        }
    }

    public function format(): string
    {
        return $this->format;
    }
}
