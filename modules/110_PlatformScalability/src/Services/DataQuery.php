<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

use BackedEnum;
use DateTimeInterface;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Modules\PlatformScalability\Support\DataSource;

/**
 * Server side paging, sorting, filtering and search of a DataSource. Every column comes from the whitelists of the source, so a request can never sort
 * or filter on an arbitrary column. Offset pagination serves tables that need a total and page numbers; cursor pagination (keyset, constant cost on any
 * depth) serves infinite scroll and very large sets.
 */
final class DataQuery
{
    /**
     * Filters and search only (no ordering): the base of a stream.
     *
     * @param  array<string, mixed>  $params
     * @return Builder<Model>
     */
    public function filtered(DataSource $source, array $params): Builder
    {
        $query = $source->newQuery();

        foreach ((array) ($params['filter'] ?? []) as $column => $value) {
            if (in_array($column, $source->filterable, true) && (is_scalar($value))) {
                $query->where($column, $value);
            }
        }

        $term = trim((string) ($params['search'] ?? ''));

        if ($term !== '' && $source->searchable !== []) {
            $like = '%'.str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], mb_strtolower($term)).'%';

            $query->where(function (Builder $nested) use ($source, $like): void {
                foreach ($source->searchable as $column) {
                    $nested->orWhereRaw('LOWER('.$nested->getQuery()->getGrammar()->wrap($column).") LIKE ? ESCAPE '\\'", [$like]);
                }
            });
        }

        if ($source->dateColumn !== null) {
            if (! empty($params['from'])) {
                $query->where($source->dateColumn, '>=', (string) $params['from']);
            }

            if (! empty($params['to'])) {
                $query->where($source->dateColumn, '<=', (string) $params['to']);
            }
        }

        return $query;
    }

    /**
     * @param  array<string, mixed>  $params
     * @return Builder<Model>
     */
    public function sorted(DataSource $source, array $params): Builder
    {
        $sort = in_array($params['sort'] ?? null, $source->sortable, true) ? (string) $params['sort'] : $source->defaultSort;
        $direction = strtolower((string) ($params['direction'] ?? 'desc')) === 'asc' ? 'asc' : 'desc';

        return $this->filtered($source, $params)->orderBy($sort, $direction)->orderBy('id', $direction);
    }

    /**
     * @param  array<string, mixed>  $params
     * @return array{items: list<array<string, scalar|null>>, meta: array<string, mixed>}
     */
    public function page(DataSource $source, array $params): array
    {
        $perPage = $this->perPage($params);
        $query = $this->sorted($source, $params);

        if (! empty($params['cursor']) || ($params['pagination'] ?? null) === 'cursor') {
            $page = $query->cursorPaginate($perPage, ['*'], 'cursor', $params['cursor'] ?? null);

            return [
                'items' => $this->rows($source, $page->items()),
                'meta' => ['pagination' => 'cursor', 'per_page' => $perPage, 'next_cursor' => $page->nextCursor()?->encode(), 'prev_cursor' => $page->previousCursor()?->encode(), 'has_more' => $page->hasMorePages()],
            ];
        }

        // `total=false` skips the COUNT(*) of a very large table: the table then only knows whether a next page exists.
        if (in_array($params['total'] ?? true, [false, 0, '0', 'false'], true)) {
            $page = $query->simplePaginate($perPage, ['*'], 'page', (int) ($params['page'] ?? 1));

            return [
                'items' => $this->rows($source, $page->items()),
                'meta' => ['pagination' => 'simple', 'per_page' => $perPage, 'current_page' => $page->currentPage(), 'has_more' => $page->hasMorePages()],
            ];
        }

        $page = $query->paginate($perPage, ['*'], 'page', (int) ($params['page'] ?? 1));

        return [
            'items' => $this->rows($source, $page->items()),
            'meta' => ['pagination' => 'offset', 'per_page' => $perPage, 'current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'total' => $page->total(), 'has_more' => $page->hasMorePages()],
        ];
    }

    /**
     * @param  array<string, mixed>  $params
     */
    public function perPage(array $params): int
    {
        $default = (int) config('scalability.streaming.default_page_size', 25);
        $max = (int) config('scalability.streaming.max_page_size', 200);

        return max(1, min($max, (int) ($params['per_page'] ?? $default)));
    }

    /**
     * @param  iterable<Model>  $models
     * @return list<array<string, scalar|null>>
     */
    public function rows(DataSource $source, iterable $models): array
    {
        $rows = [];

        foreach ($models as $model) {
            $rows[] = $this->row($source, $model);
        }

        return $rows;
    }

    /**
     * @return array<string, scalar|null>
     */
    public function row(DataSource $source, Model $model): array
    {
        $row = [];

        foreach ($source->columns as $column) {
            $value = $model->getAttribute($column);
            $row[$column] = match (true) {
                $value instanceof DateTimeInterface => $value->format(DATE_ATOM),
                $value instanceof BackedEnum => $value->value,
                is_array($value) => json_encode($value, JSON_UNESCAPED_UNICODE),
                is_scalar($value) || $value === null => $value,
                default => (string) json_encode($value),
            };
        }

        return $row;
    }
}
