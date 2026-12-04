<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support\Export;

/**
 * RFC 4180 CSV with a UTF-8 byte order mark (opens correctly in Excel). Cells starting with = + - @ are prefixed with an apostrophe so a spreadsheet
 * never evaluates exported data as a formula (CSV injection).
 */
final class CsvRowWriter implements RowWriter
{
    /** @var list<string> */
    private array $columns = [];

    public function mime(): string
    {
        return 'text/csv; charset=UTF-8';
    }

    public function extension(): string
    {
        return 'csv';
    }

    public function begin($stream, array $columns): void
    {
        $this->columns = $columns;
        fwrite($stream, "\xEF\xBB\xBF");
        fputcsv($stream, $columns, ',', '"', '\\');
    }

    public function row($stream, array $row): void
    {
        $cells = [];

        foreach ($this->columns as $column) {
            $value = $row[$column] ?? null;
            $text = is_bool($value) ? ($value ? '1' : '0') : (string) $value;
            $cells[] = $text !== '' && in_array($text[0], ['=', '+', '-', '@', "\t", "\r"], true) && ! is_numeric($text) ? "'".$text : $text;
        }

        fputcsv($stream, $cells, ',', '"', '\\');
    }

    public function end($stream): void {}
}
