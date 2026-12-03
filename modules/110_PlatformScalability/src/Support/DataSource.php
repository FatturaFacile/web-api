<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;

/**
 * A tenant scoped dataset the platform can page, sort, filter, search, stream and export: the Eloquent model (its tenant scope applies on its own), the
 * module whose read access guards it, the columns of an export row and the whitelists of the searchable, sortable and filterable columns.
 */
final readonly class DataSource
{
    /**
     * @param  class-string<Model>  $model
     * @param  list<string>  $columns
     * @param  list<string>  $searchable
     * @param  list<string>  $sortable
     * @param  list<string>  $filterable
     */
    public function __construct(
        public string $key,
        public string $model,
        public string $module,
        public array $columns,
        public array $searchable,
        public array $sortable,
        public array $filterable,
        public ?string $dateColumn = null,
        public string $defaultSort = 'created_at',
    ) {}

    /**
     * @return Builder<Model>
     */
    public function newQuery(): Builder
    {
        return ($this->model)::query();
    }
}
