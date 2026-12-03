<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;
use Modules\CustomFields\Models\CustomFieldDefinition;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer as XlsxWriter;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * CSV / Excel export of the records of an entity with the standard columns and the custom fields the user switched on, honouring the custom field filters
 * and sort of the query string. Entity references are exported with their label, multiselect values joined with " | ", and text that a spreadsheet could
 * read as a formula is neutralised.
 */
final class RecordExporter
{
    public const int MAX_ROWS = 20000;

    public function __construct(
        private readonly CustomFieldCatalog $catalog,
        private readonly ReferenceResolver $references,
        private readonly CustomFieldQueryFilter $filter,
    ) {}

    /**
     * @param  array<string, mixed>  $params  cf_filter, cf_sort and ids
     * @param  list<string>  $columns  standard column names and `cf.<key>` entries; empty = id + all standard fields + every custom field
     */
    public function stream(CustomFieldEntity $entity, array $params, array $columns, string $format): StreamedResponse
    {
        $definitions = $this->catalog->definitions($entity)->keyBy('key');
        [$standard, $custom] = $this->columns($entity, $columns, $definitions->all());
        $class = $entity->modelClass();
        $query = $class::query();

        if (isset($params['ids']) && is_array($params['ids'])) {
            $query->whereKey(array_values(array_filter($params['ids'], is_string(...))));
        }

        $query = $this->filter->apply($query, $entity, $params);
        $header = [...$standard, ...array_map(static fn (CustomFieldDefinition $definition): string => $definition->label, $custom)];
        $name = $entity->value.'-'.now()->format('Ymd-His').'.'.($format === 'xlsx' ? 'xlsx' : 'csv');

        return response()->streamDownload(function () use ($query, $standard, $custom, $header, $format): void {
            $rows = $query->limit(self::MAX_ROWS)->get()->chunk(500);

            if ($format === 'xlsx') {
                $writer = new XlsxWriter;
                $writer->openToFile('php://output');
                $writer->addRow(Row::fromValues($header));

                foreach ($rows as $chunk) {
                    foreach ($this->lines($chunk->all(), $standard, $custom) as $line) {
                        $writer->addRow(Row::fromValues($line));
                    }
                }

                $writer->close();

                return;
            }

            $out = fopen('php://output', 'wb');
            fwrite($out, "\xEF\xBB\xBF");
            fputcsv($out, $header, ';', '"', '');

            foreach ($rows as $chunk) {
                foreach ($this->lines($chunk->all(), $standard, $custom) as $line) {
                    fputcsv($out, $line, ';', '"', '');
                }
            }

            fclose($out);
        }, $name, ['Content-Type' => $format === 'xlsx' ? 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' : 'text/csv; charset=UTF-8']);
    }

    /**
     * @param  list<string>  $requested
     * @param  array<string, CustomFieldDefinition>  $definitions
     * @return array{0: list<string>, 1: list<CustomFieldDefinition>}
     */
    private function columns(CustomFieldEntity $entity, array $requested, array $definitions): array
    {
        $allowed = ['id', ...$entity->standardFields()];

        if ($requested === []) {
            return [$allowed, array_values($definitions)];
        }

        $standard = array_values(array_filter($requested, static fn (string $column): bool => in_array($column, $allowed, true)));
        $custom = [];

        foreach ($requested as $column) {
            if (str_starts_with($column, 'cf.') && isset($definitions[substr($column, 3)])) {
                $custom[] = $definitions[substr($column, 3)];
            }
        }

        return [$standard, $custom];
    }

    /**
     * @param  list<Model>  $records
     * @param  list<string>  $standard
     * @param  list<CustomFieldDefinition>  $custom
     * @return list<list<string|int|float|null>>
     */
    private function lines(array $records, array $standard, array $custom): array
    {
        $wanted = [];

        foreach ($custom as $definition) {
            if ($definition->fieldType() === CustomFieldType::EntityReference) {
                foreach ($records as $record) {
                    $value = ((array) $record->getAttribute('custom_fields'))[$definition->key] ?? null;

                    if (is_string($value)) {
                        $wanted[(string) $definition->setting('target_entity')][] = $value;
                    }
                }
            }
        }

        $labels = [];

        foreach ($wanted as $target => $ids) {
            if (in_array($target, ReferenceResolver::targets(), true)) {
                $labels[$target] = $this->references->labels($target, array_values(array_unique($ids)));
            }
        }

        $lines = [];

        foreach ($records as $record) {
            $values = (array) $record->getAttribute('custom_fields');
            $line = array_map(fn (string $column): mixed => $this->safe($record->getAttribute($column)), $standard);

            foreach ($custom as $definition) {
                $value = $values[$definition->key] ?? null;
                $line[] = match (true) {
                    $value === null => null,
                    $definition->fieldType() === CustomFieldType::EntityReference => $this->safe($labels[(string) $definition->setting('target_entity')][(string) $value] ?? $value),
                    is_array($value) => $this->safe(implode(' | ', array_map('strval', $value))),
                    is_bool($value) => $value ? '1' : '0',
                    default => $this->safe($value),
                };
            }

            $lines[] = $line;
        }

        return $lines;
    }

    private function safe(mixed $value): string|int|float|null
    {
        if ($value === null || is_int($value) || is_float($value)) {
            return $value;
        }

        $text = is_scalar($value) || $value instanceof \Stringable ? (string) $value : '';

        return $text !== '' && in_array($text[0], ['=', '+', '-', '@', "\t", "\r"], true) && ! is_numeric($text) ? "'".$text : $text;
    }
}
