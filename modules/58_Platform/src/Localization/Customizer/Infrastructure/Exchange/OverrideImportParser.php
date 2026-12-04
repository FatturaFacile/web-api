<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Exchange;

use DOMDocument;
use DOMElement;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\InvalidImportException;

/**
 * Reads an uploaded override file (JSON, XLIFF 1.2 / 2.0, CSV) into rows of locale, key and text. Nothing is validated here: the
 * rows go through the same gate as every other override.
 *
 * @phpstan-type ImportRow array{locale_code: string, resource_key: string, value: string}
 */
final class OverrideImportParser
{
    private const int MAX_ROWS = 20000;

    /**
     * @return list<ImportRow>
     *
     * @throws InvalidImportException
     */
    public function parse(string $format, string $content): array
    {
        $content = preg_replace('/^\xEF\xBB\xBF/', '', $content) ?? $content;

        $rows = match (strtolower($format)) {
            'json' => $this->json($content),
            'xliff', 'xlf' => $this->xliff($content),
            'csv' => $this->csv($content),
            default => throw new InvalidImportException('unsupported_format'),
        };

        if (count($rows) > self::MAX_ROWS) {
            throw new InvalidImportException('too_many_rows');
        }

        return $rows;
    }

    /**
     * Accepts `{"locales": {"de-CH": {"key": "text" | {"target": "text"}}}}`, the export shape, or a list of `{locale_code, resource_key, value}`.
     *
     * @return list<ImportRow>
     */
    private function json(string $content): array
    {
        $data = json_decode($content, true);

        if (! is_array($data)) {
            throw new InvalidImportException('malformed_json');
        }

        $rows = [];

        if (isset($data['locales']) && is_array($data['locales'])) {
            foreach ($data['locales'] as $locale => $entries) {
                foreach ((array) $entries as $key => $entry) {
                    $value = is_array($entry) ? ($entry['target'] ?? $entry['value'] ?? null) : $entry;

                    if (is_string($value)) {
                        $rows[] = ['locale_code' => (string) $locale, 'resource_key' => (string) $key, 'value' => $value];
                    }
                }
            }

            return $rows;
        }

        foreach ($data as $item) {
            if (! is_array($item)) {
                throw new InvalidImportException('malformed_json');
            }

            $locale = $item['locale_code'] ?? $item['locale'] ?? null;
            $key = $item['resource_key'] ?? $item['key'] ?? null;
            $value = $item['value'] ?? $item['target'] ?? $item['custom_tenant_value'] ?? null;

            if (is_string($locale) && is_string($key) && is_string($value)) {
                $rows[] = ['locale_code' => $locale, 'resource_key' => $key, 'value' => $value];
            }
        }

        return $rows;
    }

    /**
     * @return list<ImportRow>
     */
    private function xliff(string $content): array
    {
        // No document type declaration: it is how entity expansion attacks are written.
        if (stripos($content, '<!DOCTYPE') !== false || stripos($content, '<!ENTITY') !== false) {
            throw new InvalidImportException('doctype_not_allowed');
        }

        $previous = libxml_use_internal_errors(true);
        $document = new DOMDocument;
        $loaded = $document->loadXML($content, LIBXML_NONET | LIBXML_NOBLANKS);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        if (! $loaded || ! $document->documentElement instanceof DOMElement) {
            throw new InvalidImportException('malformed_xml');
        }

        $rows = [];

        foreach ($document->getElementsByTagName('file') as $file) {
            $locale = $file->getAttribute('target-language') !== '' ? $file->getAttribute('target-language') : ($file->getAttribute('trgLang') !== '' ? $file->getAttribute('trgLang') : $document->documentElement->getAttribute('trgLang'));

            foreach ($file->getElementsByTagName('trans-unit') as $unit) {
                $this->collect($rows, $locale, $unit->getAttribute('id') !== '' ? $unit->getAttribute('id') : $unit->getAttribute('resname'), $unit);
            }

            foreach ($file->getElementsByTagName('unit') as $unit) {
                $this->collect($rows, $locale, $unit->getAttribute('id'), $unit);
            }
        }

        return $rows;
    }

    /**
     * @param  list<ImportRow>  $rows
     */
    private function collect(array &$rows, string $locale, string $key, DOMElement $unit): void
    {
        $target = $unit->getElementsByTagName('target')->item(0);

        if ($target === null || $key === '' || $locale === '') {
            return;
        }

        $rows[] = ['locale_code' => $locale, 'resource_key' => $key, 'value' => $target->textContent];
    }

    /**
     * Columns: locale (or locale_code), key (or resource_key), target (or value). Comma or semicolon separated.
     *
     * @return list<ImportRow>
     */
    private function csv(string $content): array
    {
        $firstLine = strtok($content, "\r\n") ?: '';
        $delimiter = substr_count($firstLine, ';') > substr_count($firstLine, ',') ? ';' : ',';

        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            throw new InvalidImportException('unreadable');
        }

        fwrite($stream, $content);
        rewind($stream);

        $header = fgetcsv($stream, null, $delimiter, '"', '');

        if (! is_array($header)) {
            fclose($stream);

            throw new InvalidImportException('empty_file');
        }

        $columns = array_map(static fn (mixed $name): string => strtolower(trim((string) $name)), $header);
        $locale = $this->column($columns, ['locale', 'locale_code']);
        $key = $this->column($columns, ['key', 'resource_key']);
        $value = $this->column($columns, ['target', 'value', 'custom_tenant_value']);

        if ($locale === null || $key === null || $value === null) {
            fclose($stream);

            throw new InvalidImportException('missing_columns');
        }

        $rows = [];

        while (($line = fgetcsv($stream, null, $delimiter, '"', '')) !== false) {
            if ($line === [null] || count($line) <= max($locale, $key, $value)) {
                continue;
            }

            $rows[] = ['locale_code' => trim((string) $line[$locale]), 'resource_key' => trim((string) $line[$key]), 'value' => (string) $line[$value]];
        }

        fclose($stream);

        return $rows;
    }

    /**
     * @param  list<string>  $columns
     * @param  list<string>  $names
     */
    private function column(array $columns, array $names): ?int
    {
        foreach ($names as $name) {
            $index = array_search($name, $columns, true);

            if ($index !== false) {
                return (int) $index;
            }
        }

        return null;
    }
}
