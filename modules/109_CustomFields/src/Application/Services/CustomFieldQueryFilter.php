<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;
use Modules\CustomFields\Models\CustomFieldDefinition;

/**
 * Filters and sorts a list query by custom fields, without ever putting user input in the SQL text. Only the keys of active definitions are accepted
 * (and they match ^[a-z][a-z0-9_]{0,62}$), operators come from a closed list, every value is a bound parameter, and the JSON selector is quoted by the
 * query grammar of the connection. Numbers are cast to DECIMAL before they are compared or sorted, dates compare as ISO strings. On PostgreSQL the
 * equality of text, select and reference fields is a `@>` containment test, which the GIN (jsonb_path_ops) index of the column answers.
 *
 * Query string: cf_filter[key]=value, cf_filter[key]=gte:10 (single level form of the grids), cf_filter[key][gte]=10, cf_filter[key][in]=a,b, cf_sort=key (prefix `-` for descending).
 */
final class CustomFieldQueryFilter
{
    public const array OPERATORS = ['eq', 'neq', 'gt', 'gte', 'lt', 'lte', 'like', 'in', 'contains', 'empty', 'not_empty'];

    private const string KEY_PATTERN = '/^[a-z][a-z0-9_]{0,62}$/';

    public function __construct(private readonly CustomFieldCatalog $catalog) {}

    /**
     * @template TModel of \Illuminate\Database\Eloquent\Model
     *
     * @param  Builder<TModel>  $query
     * @param  array<string, mixed>  $params  usually request()->query()
     * @return Builder<TModel>
     */
    public function apply(Builder $query, CustomFieldEntity $entity, array $params): Builder
    {
        $filters = $params['cf_filter'] ?? [];

        if (is_array($filters)) {
            foreach ($filters as $key => $condition) {
                $definition = $this->definition($entity, (string) $key);

                if ($definition === null) {
                    continue;
                }

                foreach ($this->conditions($condition) as [$operator, $value]) {
                    $this->filter($query, $definition, $operator, $value);
                }
            }
        }

        $sort = $params['cf_sort'] ?? null;

        if (is_string($sort) && $sort !== '') {
            $descending = str_starts_with($sort, '-');
            $definition = $this->definition($entity, ltrim($sort, '-'));

            if ($definition !== null) {
                $selector = $this->selector($query, $definition->key);
                $expression = $definition->fieldType()->isNumeric() ? "CAST({$selector} AS DECIMAL(24,6))" : $selector;
                $query->reorder()->orderByRaw($expression.($descending ? ' DESC' : ' ASC'));
            }
        }

        return $query;
    }

    /**
     * Selector of a custom field for exports and projections.
     *
     * @param  Builder<*>  $query
     */
    public function selector(Builder $query, string $key): string
    {
        if (preg_match(self::KEY_PATTERN, $key) !== 1) {
            throw new \InvalidArgumentException('Invalid custom field key.');
        }

        return $query->getQuery()->getGrammar()->wrap($query->getModel()->getTable().'.custom_fields->'.$key);
    }

    private function definition(CustomFieldEntity $entity, string $key): ?CustomFieldDefinition
    {
        return preg_match(self::KEY_PATTERN, $key) === 1 ? $this->catalog->find($entity, $key) : null;
    }

    /**
     * @return list<array{0: string, 1: mixed}>
     */
    private function conditions(mixed $condition): array
    {
        if (! is_array($condition)) {
            // Single level form used by the grids (`cf_filter[key]=gte:10`): a known operator prefix, otherwise an equality.
            if (is_string($condition) && preg_match('/^('.implode('|', self::OPERATORS).'):(.*)$/s', $condition, $match) === 1) {
                return [[$match[1], $match[2]]];
            }

            return [['eq', $condition]];
        }

        $result = [];

        foreach ($condition as $operator => $value) {
            if (in_array($operator, self::OPERATORS, true)) {
                $result[] = [(string) $operator, $value];
            }
        }

        return $result;
    }

    /**
     * @param  Builder<*>  $query
     */
    private function filter(Builder $query, CustomFieldDefinition $definition, string $operator, mixed $value): void
    {
        $key = $definition->key;
        $column = $query->getModel()->getTable().'.custom_fields->'.$key;
        $selector = $this->selector($query, $key);
        $type = $definition->fieldType();
        $numeric = $type->isNumeric();

        if ($operator === 'empty' || $operator === 'not_empty') {
            $query->whereRaw($selector.($operator === 'empty' ? ' IS NULL' : ' IS NOT NULL'));

            return;
        }

        if (is_array($value) && $operator !== 'in') {
            return;
        }

        if ($operator === 'in') {
            $items = array_values(array_filter(array_map('strval', is_array($value) ? $value : explode(',', (string) $value)), static fn (string $item): bool => $item !== ''));

            if ($items === []) {
                return;
            }

            $query->where(function (Builder $inner) use ($column, $items): void {
                foreach ($items as $item) {
                    $inner->orWhere($column, '=', $item);
                }
            });

            return;
        }

        if ($operator === 'contains' || $type === CustomFieldType::Multiselect) {
            if ($type === CustomFieldType::Multiselect) {
                $query->whereJsonContains($column, (string) $value);
            } else {
                $query->whereRaw('LOWER('.$selector.') LIKE ?', ['%'.mb_strtolower(addcslashes((string) $value, '%_\\')).'%']);
            }

            return;
        }

        if ($operator === 'like') {
            $query->whereRaw('LOWER('.$selector.') LIKE ?', ['%'.mb_strtolower(addcslashes((string) $value, '%_\\')).'%']);

            return;
        }

        if ($type === CustomFieldType::Boolean) {
            $bool = filter_var($value, FILTER_VALIDATE_BOOLEAN, FILTER_NULL_ON_FAILURE);

            if ($bool !== null) {
                $operator === 'neq' ? $query->where($column, '!=', $bool) : $query->where($column, '=', $bool);
            }

            return;
        }

        if ($numeric) {
            if (! is_numeric($value)) {
                return;
            }

            $sql = match ($operator) {
                'neq' => '!=', 'gt' => '>', 'gte' => '>=', 'lt' => '<', 'lte' => '<=', default => '=',
            };
            $query->whereRaw("CAST({$selector} AS DECIMAL(24,6)) {$sql} ?", [(float) $value]);

            return;
        }

        $value = (string) $value;

        if ($operator === 'eq' && DB::getDriverName() === 'pgsql') {
            $query->whereRaw($query->getModel()->getTable().'.custom_fields @> ?', [json_encode([$key => $value], JSON_THROW_ON_ERROR)]);

            return;
        }

        $sql = match ($operator) {
            'neq' => '!=', 'gt' => '>', 'gte' => '>=', 'lt' => '<', 'lte' => '<=', default => '=',
        };
        $query->where($column, $sql, $value);
    }
}
