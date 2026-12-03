<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Update;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Validation\ValidationException;
use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;
use Modules\BulkOperations\Services\BulkMessages;
use Modules\BulkOperations\Services\Processing\FieldValueParser;
use Modules\BulkOperations\Services\Processing\LookupResolver;

/**
 * Builds the query that selects the records of an export or a bulk update: an explicit list of ids and/or exact-match filters on
 * the filterable fields and a free text search. Everything is tenant scoped by the model and limited by the entity's fixed attributes.
 */
final class RecordSelector
{
    public function __construct(
        private readonly FieldValueParser $parser,
        private readonly BulkMessages $messages,
    ) {}

    /**
     * @param  list<string>  $ids
     * @param  array<string, scalar|null>  $filters  field => value
     * @return Builder<Model>
     */
    public function query(BulkEntityDefinition $entity, array $ids = [], array $filters = [], ?string $search = null): Builder
    {
        $query = $entity->query();
        $lookups = new LookupResolver;

        if ($ids !== []) {
            $query->whereIn($query->getModel()->getQualifiedKeyName(), $ids);
        }

        foreach ($filters as $name => $value) {
            $field = $entity->field((string) $name);

            if ($field === null || ! $field->filterable) {
                throw ValidationException::withMessages(['filters' => [$this->messages->issue('unknown_field', ['field' => (string) $name])]]);
            }

            if ($value === null || $value === '') {
                continue;
            }

            if ($field->isLookup()) {
                $id = $lookups->resolve($field, (string) $value);
                $id === null ? $query->whereRaw('1 = 0') : $query->where($field->column(), $id);

                continue;
            }

            $query->where(function (Builder $group) use ($field, $value): void {
                match ($field->type) {
                    BulkFieldType::Boolean => $group->where($field->column(), $this->boolean($value)),
                    BulkFieldType::Integer, BulkFieldType::Decimal, BulkFieldType::Date => $group->where($field->column(), $value),
                    default => $group->whereRaw('LOWER('.$field->column().') = ?', [mb_strtolower((string) $value)]),
                };
            });
        }

        if ($search !== null && trim($search) !== '') {
            $term = '%'.str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], mb_strtolower(trim($search))).'%';

            $query->where(function (Builder $group) use ($entity, $term): void {
                foreach ($entity->searchFields as $column) {
                    $group->orWhereRaw('LOWER('.$column.") LIKE ? ESCAPE '\\'", [$term]);
                }
            });
        }

        return $query;
    }

    private function boolean(mixed $value): bool
    {
        $parsed = $this->parser->parse(new BulkFieldDefinition('flag', BulkFieldType::Boolean), (string) $value);

        return $parsed['ok'] && $parsed['value'] === true;
    }
}
