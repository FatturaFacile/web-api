<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use Modules\GroupConsolidation\Domain\Enums\PackageSource;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use OpenSpout\Reader\XLSX\Options as XlsxOptions;
use OpenSpout\Reader\XLSX\Reader as XlsxReader;
use Throwable;

/**
 * Reads a reporting package of an external subsidiary (CSV, Excel or JSON) into plain rows:
 * account_code, account_name, group_account_code, nature, debit, credit, opening_balance, counterparty, ic_tag.
 * The first row of a CSV / Excel file is the header (case and spaces ignored); a `balance` column can replace debit and credit.
 */
final class PackageParser
{
    private const int MaxRows = 20000;

    /**
     * @return list<array{account_code: string, account_name: string, group_account_code: string|null, nature: string|null, debit: string, credit: string, opening_balance: string|null, counterparty: string|null, ic_tag: string|null}>
     */
    public function parse(string $content, PackageSource $source): array
    {
        $rows = match ($source) {
            PackageSource::Json => $this->json($content),
            PackageSource::Xlsx => $this->grid($this->spreadsheet($content)),
            PackageSource::Csv => $this->grid($this->csv($content)),
            PackageSource::Internal => throw GroupConsolidationException::unprocessable('package_source_invalid'),
        };

        if ($rows === []) {
            throw GroupConsolidationException::unprocessable('package_empty');
        }

        if (count($rows) > self::MaxRows) {
            throw GroupConsolidationException::unprocessable('package_too_large', ['max' => self::MaxRows]);
        }

        return $rows;
    }

    /**
     * Source of a file from its name and content.
     */
    public function sourceOf(string $fileName, string $content): PackageSource
    {
        if (str_starts_with($content, "PK\x03\x04")) {
            return PackageSource::Xlsx;
        }

        $extension = strtolower(pathinfo($fileName, PATHINFO_EXTENSION));

        return match (true) {
            $extension === 'json' || str_starts_with(ltrim($content), '{') || str_starts_with(ltrim($content), '[') => PackageSource::Json,
            default => PackageSource::Csv,
        };
    }

    /**
     * @return list<array{account_code: string, account_name: string, group_account_code: string|null, nature: string|null, debit: string, credit: string, opening_balance: string|null, counterparty: string|null, ic_tag: string|null}>
     */
    private function json(string $content): array
    {
        try {
            $decoded = json_decode($content, true, 16, JSON_THROW_ON_ERROR);
        } catch (Throwable) {
            throw GroupConsolidationException::unprocessable('package_json_invalid');
        }

        $lines = is_array($decoded) && isset($decoded['lines']) && is_array($decoded['lines']) ? $decoded['lines'] : $decoded;

        if (! is_array($lines)) {
            throw GroupConsolidationException::unprocessable('package_json_invalid');
        }

        $rows = [];

        foreach (array_values($lines) as $index => $line) {
            if (! is_array($line)) {
                throw GroupConsolidationException::unprocessable('package_row_invalid', ['row' => $index + 1]);
            }

            $rows[] = $this->normalizeRow(array_change_key_case($line), $index + 1);
        }

        return $rows;
    }

    /**
     * @param  list<list<mixed>>  $grid
     * @return list<array{account_code: string, account_name: string, group_account_code: string|null, nature: string|null, debit: string, credit: string, opening_balance: string|null, counterparty: string|null, ic_tag: string|null}>
     */
    private function grid(array $grid): array
    {
        $grid = array_values(array_filter($grid, static fn (array $row): bool => array_filter($row, static fn (mixed $cell): bool => $cell !== null && trim((string) $cell) !== '') !== []));

        if (count($grid) < 2) {
            return [];
        }

        $header = array_map(static fn (mixed $cell): string => str_replace([' ', '-'], '_', strtolower(trim((string) $cell))), array_shift($grid));

        if (! in_array('account_code', $header, true)) {
            throw GroupConsolidationException::unprocessable('package_header_missing', ['column' => 'account_code']);
        }

        $rows = [];

        foreach ($grid as $index => $cells) {
            $named = [];

            foreach ($header as $position => $name) {
                if ($name !== '') {
                    $named[$name] = $cells[$position] ?? null;
                }
            }

            $rows[] = $this->normalizeRow($named, $index + 2);
        }

        return $rows;
    }

    /**
     * @param  array<string, mixed>  $row
     * @return array{account_code: string, account_name: string, group_account_code: string|null, nature: string|null, debit: string, credit: string, opening_balance: string|null, counterparty: string|null, ic_tag: string|null}
     */
    private function normalizeRow(array $row, int $number): array
    {
        $code = trim((string) ($row['account_code'] ?? ''));

        if ($code === '') {
            throw GroupConsolidationException::unprocessable('package_row_invalid', ['row' => $number]);
        }

        $debit = $this->number($row['debit'] ?? null, $number);
        $credit = $this->number($row['credit'] ?? null, $number);

        if (isset($row['balance']) && trim((string) $row['balance']) !== '' && $debit === '0.0000' && $credit === '0.0000') {
            $balance = $this->number($row['balance'], $number);

            if (bccomp($balance, '0', 4) >= 0) {
                $debit = $balance;
            } else {
                $credit = bcmul($balance, '-1', 4);
            }
        }

        $opening = isset($row['opening_balance']) && trim((string) $row['opening_balance']) !== '' ? $this->number($row['opening_balance'], $number) : null;

        return [
            'account_code' => $code,
            'account_name' => trim((string) ($row['account_name'] ?? $code)) ?: $code,
            'group_account_code' => $this->nullable($row['group_account_code'] ?? null),
            'nature' => $this->nullable($row['nature'] ?? null, true),
            'debit' => $debit,
            'credit' => $credit,
            'opening_balance' => $opening,
            'counterparty' => $this->nullable($row['counterparty'] ?? null),
            'ic_tag' => $this->nullable($row['ic_tag'] ?? null, true),
        ];
    }

    private function nullable(mixed $value, bool $lower = false): ?string
    {
        $text = trim((string) ($value ?? ''));

        if ($text === '') {
            return null;
        }

        return $lower ? strtolower($text) : $text;
    }

    /**
     * Decimal text of a cell: spaces and apostrophes (Swiss thousands separator) are dropped, a lone comma is the decimal separator.
     */
    private function number(mixed $value, int $row): string
    {
        if ($value === null || trim((string) $value) === '') {
            return '0.0000';
        }

        if (is_int($value) || is_float($value)) {
            return number_format((float) $value, 4, '.', '');
        }

        $text = str_replace([' ', "'", "\u{00A0}", "\u{2019}"], '', trim((string) $value));

        if (str_contains($text, ',') && str_contains($text, '.')) {
            $text = strrpos($text, ',') > strrpos($text, '.') ? str_replace(',', '.', str_replace('.', '', $text)) : str_replace(',', '', $text);
        } elseif (str_contains($text, ',')) {
            $text = str_replace(',', '.', $text);
        }

        if (preg_match('/^-?\d+(\.\d+)?$/', $text) !== 1) {
            throw GroupConsolidationException::unprocessable('package_number_invalid', ['row' => $row, 'value' => (string) $value]);
        }

        return bcadd($text, '0', 4);
    }

    /**
     * @return list<list<mixed>>
     */
    private function csv(string $content): array
    {
        $content = str_starts_with($content, "\xEF\xBB\xBF") ? substr($content, 3) : $content;

        if (! mb_check_encoding($content, 'UTF-8')) {
            $content = mb_convert_encoding($content, 'UTF-8', 'Windows-1252');
        }

        $firstLine = strtok($content, "\r\n") ?: '';
        $delimiter = substr_count($firstLine, ';') >= substr_count($firstLine, ',') ? ';' : ',';

        if (substr_count($firstLine, "\t") > substr_count($firstLine, $delimiter)) {
            $delimiter = "\t";
        }

        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            throw GroupConsolidationException::unprocessable('package_unreadable');
        }

        fwrite($stream, $content);
        rewind($stream);
        $grid = [];

        while (($row = fgetcsv($stream, 0, $delimiter, '"', '')) !== false) {
            $grid[] = $row;

            if (count($grid) > self::MaxRows + 1) {
                break;
            }
        }

        fclose($stream);

        return $grid;
    }

    /**
     * @return list<list<mixed>>
     */
    private function spreadsheet(string $content): array
    {
        $path = tempnam(sys_get_temp_dir(), 'cons');

        if ($path === false || file_put_contents($path, $content) === false) {
            throw GroupConsolidationException::unprocessable('package_unreadable');
        }

        try {
            $reader = new XlsxReader(new XlsxOptions);
            $grid = [];

            try {
                $reader->open($path);

                foreach ($reader->getSheetIterator() as $sheet) {
                    foreach ($sheet->getRowIterator() as $row) {
                        $grid[] = array_map(static fn (mixed $cell): mixed => $cell instanceof \DateTimeInterface ? $cell->format('Y-m-d') : $cell, $row->toArray());

                        if (count($grid) > self::MaxRows + 1) {
                            break 2;
                        }
                    }

                    break;
                }
            } finally {
                $reader->close();
            }

            return $grid;
        } catch (GroupConsolidationException $exception) {
            throw $exception;
        } catch (Throwable) {
            throw GroupConsolidationException::unprocessable('package_unreadable');
        } finally {
            @unlink($path);
        }
    }
}
