<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Registry;

use Modules\BulkOperations\Domain\Enums\BulkFieldType;

/**
 * One importable / exportable field of a bulk entity: its type, validation, the database column it is stored in and, for a
 * lookup field (a human readable reference such as a category name), the table the reference is resolved against.
 */
final readonly class BulkFieldDefinition
{
    /**
     * @param  list<string>  $acceptedValues  closed list of values (enum fields)
     * @param  array{model: class-string, match: string, target: string}|null  $lookup  model + column holding the value the file carries, and the foreign key column filled
     */
    public function __construct(
        public string $name,
        public BulkFieldType $type = BulkFieldType::String,
        public bool $required = false,
        public ?int $maxLength = null,
        public ?string $example = null,
        public array $acceptedValues = [],
        public ?array $lookup = null,
        public bool $bulkUpdatable = false,
        public bool $filterable = true,
        public ?string $default = null,
        public ?float $min = null,
        public ?float $max = null,
    ) {}

    /**
     * The database column the field is stored in (the foreign key for a lookup field).
     */
    public function column(): string
    {
        return $this->lookup['target'] ?? $this->name;
    }

    public function isLookup(): bool
    {
        return $this->lookup !== null;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'name' => $this->name,
            'label_key' => 'BULK.FIELD.'.$this->name,
            'type' => $this->type->value,
            'required' => $this->required,
            'example' => $this->example,
            'accepted_values' => $this->acceptedValues === [] ? null : $this->acceptedValues,
            'max_length' => $this->maxLength,
            'bulk_updatable' => $this->bulkUpdatable,
            'filterable' => $this->filterable,
        ];
    }
}
