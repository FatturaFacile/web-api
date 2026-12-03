<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Registry;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use InvalidArgumentException;

/**
 * Schema metadata of one bulk entity: the Eloquent model, its fields, the keys used to detect duplicates and the
 * constraints that apply to the rows the entity owns (a customer is a contact of type `customer`).
 */
final readonly class BulkEntityDefinition
{
    /**
     * @param  class-string<Model>  $model
     * @param  list<BulkFieldDefinition>  $fields
     * @param  array<string, list<string>>  $dedupeKeys  code => field names; the values of every field must match
     * @param  array<string, mixed>  $fixedAttributes  attributes every row of the entity carries (and a query is limited to)
     * @param  list<string>  $atLeastOne  at least one of these fields must be filled
     * @param  list<string>  $labelFields  fields shown to identify a record
     * @param  list<string>  $searchFields  columns the free text search looks into
     * @param  list<string>  $qualityChecks  integrity check codes of the data quality engine that apply to the entity
     */
    public function __construct(
        public string $key,
        public string $model,
        public array $fields,
        public array $dedupeKeys = [],
        public bool $importable = true,
        public bool $exportable = true,
        public array $fixedAttributes = [],
        public array $atLeastOne = [],
        public array $labelFields = ['name'],
        public array $searchFields = ['name'],
        public array $qualityChecks = [],
    ) {}

    public function field(string $name): ?BulkFieldDefinition
    {
        foreach ($this->fields as $field) {
            if ($field->name === $name) {
                return $field;
            }
        }

        return null;
    }

    public function requireField(string $name): BulkFieldDefinition
    {
        return $this->field($name) ?? throw new InvalidArgumentException("Field [{$name}] is not part of the entity [{$this->key}].");
    }

    /**
     * @return list<string>
     */
    public function fieldNames(): array
    {
        return array_map(static fn (BulkFieldDefinition $field): string => $field->name, $this->fields);
    }

    public function isBulkUpdatable(): bool
    {
        return $this->importable && array_filter($this->fields, static fn (BulkFieldDefinition $field): bool => $field->bulkUpdatable) !== [];
    }

    /**
     * @return list<string> database columns that identify the duplicates of a dedupe key
     */
    public function dedupeColumns(string $code): array
    {
        $fields = $this->dedupeKeys[$code] ?? throw new InvalidArgumentException("Unknown dedupe key [{$code}] for [{$this->key}].");

        return array_map(fn (string $name): string => $this->requireField($name)->column(), $fields);
    }

    /**
     * Query over the records of the entity (tenant scoped by the model), limited by the fixed attributes.
     *
     * @return Builder<Model>
     */
    public function query(): Builder
    {
        /** @var Builder<Model> $query */
        $query = ($this->model)::query();

        foreach ($this->fixedAttributes as $column => $value) {
            $query->where($column, $value);
        }

        return $query;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'key' => $this->key,
            'label_key' => 'BULK.ENTITY.'.$this->key,
            'importable' => $this->importable,
            'exportable' => $this->exportable,
            'bulk_updatable' => $this->isBulkUpdatable(),
            'fields' => array_map(static fn (BulkFieldDefinition $field): array => $field->toArray(), $this->fields),
            'dedupe_keys' => array_map(
                static fn (string $code, array $fields): array => ['code' => $code, 'label_key' => 'BULK.DEDUPE.'.$code, 'fields' => $fields],
                array_keys($this->dedupeKeys),
                array_values($this->dedupeKeys),
            ),
        ];
    }
}
