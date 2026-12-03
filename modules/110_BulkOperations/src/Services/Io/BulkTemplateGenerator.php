<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Io;

use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;
use Modules\BulkOperations\Services\BulkMessages;

/**
 * Builds the downloadable CSV / XLSX import templates of an entity. A template holds a hint row (data type, required flag, size and
 * accepted values of each column), the localized header row and one example row. The hint row and the example row start with `#`, which
 * the import reader treats as a comment, so a template can be uploaded as it is. The XLSX template adds an instructions sheet.
 */
final class BulkTemplateGenerator
{
    public function __construct(private readonly BulkMessages $messages) {}

    /**
     * @return array{path: string, file_name: string, mime: string}
     */
    public function generate(BulkEntityDefinition $entity, string $format, string $delimiter, bool $bom, ?string $locale = null): array
    {
        $format = $format === 'xlsx' ? 'xlsx' : 'csv';
        $path = tempnam(sys_get_temp_dir(), 'bulk_tpl_');
        $path = $path === false ? sys_get_temp_dir().'/bulk_tpl_'.uniqid() : $path;

        $writer = SpreadsheetWriter::open($path, $format, $delimiter, $bom);
        $fields = array_values(array_filter($entity->fields, static fn (BulkFieldDefinition $field): bool => $field->name !== ''));

        if ($format === 'xlsx') {
            $writer->renameSheet($this->messages->text('BULK.TEMPLATE.sheet_data', [], $locale));
        }

        $writer->write(array_map(fn (BulkFieldDefinition $field): string => ($field === $fields[0] ? '#' : '').$this->hint($field, $locale), $fields));
        $writer->write(array_map(fn (BulkFieldDefinition $field): string => $this->messages->fieldLabel($field->name, $locale), $fields));
        $writer->write(array_map(
            static fn (BulkFieldDefinition $field): string => ($field === $fields[0] ? '#' : '').($field->example ?? ''),
            $fields,
        ));

        if ($format === 'xlsx') {
            $this->instructions($writer, $fields, $locale);
        }

        $writer->close();

        return [
            'path' => $path,
            'file_name' => sprintf('template-%s-%s.%s', $entity->key, $this->messages->baseLocale($locale), $format),
            'mime' => $format === 'xlsx' ? 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' : 'text/csv',
        ];
    }

    /**
     * @param  list<BulkFieldDefinition>  $fields
     */
    private function instructions(SpreadsheetWriter $writer, array $fields, ?string $locale): void
    {
        $writer->newSheet($this->messages->text('BULK.TEMPLATE.sheet_instructions', [], $locale));
        $writer->write([$this->messages->text('BULK.TEMPLATE.note', [], $locale)]);
        $writer->write([]);
        $writer->write(array_map(
            fn (string $key): string => $this->messages->text('BULK.TEMPLATE.col_'.$key, [], $locale),
            ['field', 'label', 'type', 'required', 'values', 'example'],
        ));

        foreach ($fields as $field) {
            $writer->write([
                $field->name,
                $this->messages->fieldLabel($field->name, $locale),
                $this->messages->text('BULK.TYPE_FIELD.'.$field->type->value, [], $locale),
                $this->messages->text($field->required ? 'BULK.TEMPLATE.yes' : 'BULK.TEMPLATE.no', [], $locale),
                implode(' | ', $field->acceptedValues),
                $field->example ?? '',
            ]);
        }
    }

    private function hint(BulkFieldDefinition $field, ?string $locale): string
    {
        $parts = [
            $this->messages->text('BULK.TYPE_FIELD.'.$field->type->value, [], $locale),
            $this->messages->text($field->required ? 'BULK.TEMPLATE.required' : 'BULK.TEMPLATE.optional', [], $locale),
        ];

        if ($field->maxLength !== null) {
            $parts[] = $this->messages->text('BULK.TEMPLATE.max_length', ['max' => $field->maxLength], $locale);
        }

        if ($field->acceptedValues !== []) {
            $parts[] = $this->messages->text('BULK.TEMPLATE.values', ['values' => implode('|', $field->acceptedValues)], $locale);
        }

        return implode(' · ', $parts);
    }
}
