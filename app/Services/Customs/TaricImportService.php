<?php

declare(strict_types=1);

namespace App\Services\Customs;

use App\Enums\TaricCodeLevel;
use App\Models\CustomsTaricCode;
use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use XMLReader;

/**
 * Bulk import of the HS/CN/TARIC catalog from CSV or XML, idempotent by code.
 *
 * CSV: header row with `code`, `description_it|de|fr|en`, `supplementary_unit`, `duty_rate_percent`,
 * `duty_specific_amount|currency|unit`, `valid_from`, `valid_to`, `duty_rate_notes`, `is_active`, `measures` (JSON list).
 * XML: `<codes><code id="8471300000"><description lang="en">..</description><supplementary_unit/><duty rate_percent=""/>
 * <validity from="" to=""/><measure type="" geographical_area="" rate_percent="" valid_from="" valid_to="" legal_base=""/></code></codes>`;
 * the TARIC export names `goods_nomenclature_item_id`, `validity_start_date` and `validity_end_date` are accepted as aliases.
 * The full TARIC3 change envelope (transactions, measure components) is NOT parsed: export or transform it to this layout.
 */
final class TaricImportService
{
    private const array Languages = ['it', 'de', 'fr', 'en'];

    /**
     * @return array{created: int, updated: int, skipped: int, errors: list<string>}
     */
    public function import(string $path, string $format = 'auto', bool $dryRun = false, string $source = 'import'): array
    {
        if (! is_file($path) || ! is_readable($path)) {
            throw new InvalidArgumentException("The file [{$path}] cannot be read.");
        }

        $format = $format === 'auto' ? strtolower(pathinfo($path, PATHINFO_EXTENSION)) : strtolower($format);
        $rows = match ($format) {
            'csv' => $this->csvRows($path),
            'xml' => $this->xmlRows($path),
            default => throw new InvalidArgumentException("Unsupported format [{$format}]: use csv or xml."),
        };

        $result = ['created' => 0, 'updated' => 0, 'skipped' => 0, 'errors' => []];
        $batch = [];

        foreach ($rows as $line => $raw) {
            $row = $this->normalise($raw, (int) $line, $result['errors']);

            if ($row === null) {
                $result['skipped']++;

                continue;
            }

            $batch[] = $row;

            if (count($batch) >= 500) {
                $this->persist($batch, $dryRun, $source, $result);
                $batch = [];
            }
        }

        $this->persist($batch, $dryRun, $source, $result);

        return $result;
    }

    /**
     * @param  list<array<string, mixed>>  $batch
     * @param  array{created: int, updated: int, skipped: int, errors: list<string>}  $result
     */
    private function persist(array $batch, bool $dryRun, string $source, array &$result): void
    {
        if ($batch === []) {
            return;
        }

        DB::transaction(function () use ($batch, $dryRun, $source, &$result): void {
            foreach ($batch as $row) {
                $existing = CustomsTaricCode::query()->where('code', $row['code'])->first();
                $result[$existing === null ? 'created' : 'updated']++;

                if ($dryRun) {
                    continue;
                }

                $values = $row + ['source' => $source, 'imported_at' => now()];
                $existing === null ? CustomsTaricCode::create($values) : $existing->update($values);
            }
        });
    }

    /**
     * @param  array<string, mixed>  $raw
     * @param  list<string>  $errors
     * @return array<string, mixed>|null
     */
    private function normalise(array $raw, int $line, array &$errors): ?array
    {
        $code = preg_replace('/\D/', '', (string) ($raw['code'] ?? '')) ?? '';
        $level = TaricCodeLevel::fromCode($code);

        if ($level === null) {
            $errors[] = "Row {$line}: [{$code}] is not a 6, 8 or 10 digit code.";

            return null;
        }

        $description = array_filter(array_map(static fn (mixed $v): string => trim((string) $v), (array) ($raw['description'] ?? [])), static fn (string $v): bool => $v !== '');

        if ($description === []) {
            $errors[] = "Row {$line}: [{$code}] has no description.";

            return null;
        }

        $from = $this->date($raw['valid_from'] ?? null);
        $to = $this->date($raw['valid_to'] ?? null);

        if ($from === false || $to === false || ($from !== null && $to !== null && $to < $from)) {
            $errors[] = "Row {$line}: [{$code}] has an invalid validity range.";

            return null;
        }

        $percent = $this->number($raw['duty_rate_percent'] ?? null, 1000);
        $amount = $this->number($raw['duty_specific_amount'] ?? null, 1.0E+9);

        if ($percent === false || $amount === false) {
            $errors[] = "Row {$line}: [{$code}] has an invalid duty value.";

            return null;
        }

        $measures = $this->measures($raw['measures'] ?? []);

        if ($measures === false) {
            $errors[] = "Row {$line}: [{$code}] has invalid measures.";

            return null;
        }

        $currency = strtoupper(trim((string) ($raw['duty_specific_currency'] ?? '')));

        if ($amount !== null && strlen($currency) !== 3) {
            $errors[] = "Row {$line}: [{$code}] has a specific duty without a currency.";

            return null;
        }

        return [
            'code' => $code, 'level' => $level->value, 'chapter' => substr($code, 0, 2), 'description' => $description,
            'supplementary_unit' => $this->text($raw['supplementary_unit'] ?? null), 'duty_rate_notes' => $this->text($raw['duty_rate_notes'] ?? null),
            'is_active' => trim((string) ($raw['is_active'] ?? '')) === '' ? true : (filter_var($raw['is_active'], FILTER_VALIDATE_BOOLEAN, FILTER_NULL_ON_FAILURE) ?? true),
            'valid_from' => $from, 'valid_to' => $to, 'duty_rate_percent' => $percent, 'duty_specific_amount' => $amount,
            'duty_specific_currency' => $amount === null ? null : $currency, 'duty_specific_unit' => $this->text($raw['duty_specific_unit'] ?? null),
            'measures_json' => $measures === [] ? null : $measures,
        ];
    }

    private function text(mixed $value): ?string
    {
        $value = trim((string) $value);

        return $value === '' ? null : $value;
    }

    /**
     * @return string|null|false null when empty, false when invalid
     */
    private function date(mixed $value): string|null|false
    {
        $value = trim((string) $value);

        if ($value === '') {
            return null;
        }

        $date = \DateTimeImmutable::createFromFormat('!Y-m-d', $value);

        return $date !== false && $date->format('Y-m-d') === $value ? $value : false;
    }

    /**
     * @return string|null|false null when empty, false when invalid
     */
    private function number(mixed $value, float $max): string|null|false
    {
        $value = str_replace(',', '.', trim((string) $value));

        if ($value === '') {
            return null;
        }

        return is_numeric($value) && (float) $value >= 0 && (float) $value <= $max ? $value : false;
    }

    /**
     * @return list<array<string, mixed>>|false
     */
    private function measures(mixed $value): array|false
    {
        if (is_string($value)) {
            $value = trim($value) === '' ? [] : json_decode($value, true);
        }

        if (! is_array($value)) {
            return false;
        }

        $out = [];

        foreach ($value as $measure) {
            if (! is_array($measure) || trim((string) ($measure['type'] ?? '')) === '') {
                return false;
            }

            $out[] = array_intersect_key($measure, array_flip(['type', 'geographical_area', 'rate_percent', 'valid_from', 'valid_to', 'legal_base']));
        }

        return $out;
    }

    /**
     * @return \Generator<int, array<string, mixed>>
     */
    private function csvRows(string $path): \Generator
    {
        $handle = fopen($path, 'rb');

        if ($handle === false) {
            throw new InvalidArgumentException("The file [{$path}] cannot be opened.");
        }

        try {
            $first = (string) fgets($handle);
            $first = preg_replace('/^\xEF\xBB\xBF/', '', $first) ?? $first;
            $delimiter = substr_count($first, ';') > substr_count($first, ',') ? ';' : ',';
            $header = array_map(static fn (?string $h): string => strtolower(trim((string) $h)), str_getcsv($first, $delimiter, '"', ''));
            $line = 1;

            while (($cells = fgetcsv($handle, 0, $delimiter, '"', '')) !== false) {
                $line++;

                if ($cells === [null]) {
                    continue;
                }

                $assoc = array_combine($header, array_pad(array_slice($cells, 0, count($header)), count($header), null));
                $assoc['description'] = array_combine(self::Languages, array_map(static fn (string $l): mixed => $assoc['description_'.$l] ?? null, self::Languages));

                yield $line => $assoc;
            }
        } finally {
            fclose($handle);
        }
    }

    /**
     * @return \Generator<int, array<string, mixed>>
     */
    private function xmlRows(string $path): \Generator
    {
        $reader = new XMLReader;

        if (! $reader->open($path, null, LIBXML_NONET)) {
            throw new InvalidArgumentException("The file [{$path}] is not readable XML.");
        }

        $index = 0;

        try {
            while ($reader->read()) {
                if ($reader->nodeType !== XMLReader::ELEMENT || $reader->name !== 'code') {
                    continue;
                }

                $node = simplexml_load_string($reader->readOuterXml(), 'SimpleXMLElement', LIBXML_NONET);
                $index++;

                if ($node === false) {
                    continue;
                }

                $descriptions = [];

                foreach ($node->description as $description) {
                    $descriptions[strtolower((string) $description['lang'])] = (string) $description;
                }

                $measures = [];

                foreach ($node->measure as $measure) {
                    $measures[] = [
                        'type' => (string) $measure['type'], 'geographical_area' => (string) $measure['geographical_area'] ?: null,
                        'rate_percent' => (string) $measure['rate_percent'] ?: null, 'valid_from' => (string) $measure['valid_from'] ?: null,
                        'valid_to' => (string) $measure['valid_to'] ?: null, 'legal_base' => (string) $measure['legal_base'] ?: null,
                    ];
                }

                yield $index => [
                    'code' => (string) ($node['id'] ?? $node['goods_nomenclature_item_id'] ?? $node->goods_nomenclature_item_id ?? ''),
                    'description' => $descriptions, 'supplementary_unit' => (string) $node->supplementary_unit,
                    'duty_rate_percent' => (string) $node->duty['rate_percent'], 'duty_specific_amount' => (string) $node->duty['specific_amount'],
                    'duty_specific_currency' => (string) $node->duty['specific_currency'], 'duty_specific_unit' => (string) $node->duty['specific_unit'],
                    'valid_from' => (string) ($node->validity['from'] ?? $node['validity_start_date'] ?? ''), 'valid_to' => (string) ($node->validity['to'] ?? $node['validity_end_date'] ?? ''),
                    'duty_rate_notes' => (string) $node->duty_rate_notes, 'is_active' => (string) ($node['active'] ?? 'true'), 'measures' => $measures,
                ];
            }
        } finally {
            $reader->close();
        }
    }
}
