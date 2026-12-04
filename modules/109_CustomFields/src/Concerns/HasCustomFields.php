<?php

declare(strict_types=1);

namespace Modules\CustomFields\Concerns;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Modules\CustomFields\Application\Services\CustomFieldQueryFilter;
use Modules\CustomFields\Application\Services\CustomFieldValueProcessor;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;

/**
 * Gives an entity its `custom_fields` JSON column: mass assignable, cast to an array, normalised on every save (types cast, defaults on creation, formula
 * fields evaluated server side) and queryable by custom field. The model names its entity with customFieldEntity().
 *
 * @mixin Model
 */
trait HasCustomFields
{
    public static function bootHasCustomFields(): void
    {
        static::saving(static function (self $model): void {
            $processed = app(CustomFieldValueProcessor::class)->forModel($model->customFieldEntity(), $model);

            if ($processed !== ($model->getAttribute('custom_fields') ?: null)) {
                $model->setAttribute('custom_fields', $processed);
            }
        });
    }

    public function initializeHasCustomFields(): void
    {
        $this->mergeCasts(['custom_fields' => 'array']);

        // Models that list their fillable columns get the new one; models that guard columns instead already accept it.
        if ($this->getFillable() !== [] && ! in_array('custom_fields', $this->getFillable(), true)) {
            $this->fillable([...$this->getFillable(), 'custom_fields']);
        }
    }

    abstract public function customFieldEntity(): CustomFieldEntity;

    /**
     * @param  Builder<static>  $query
     * @param  array<string, mixed>  $params  query string with cf_filter and cf_sort
     * @return Builder<static>
     */
    public function scopeFilterByCustomFields(Builder $query, array $params): Builder
    {
        return app(CustomFieldQueryFilter::class)->apply($query, $this->customFieldEntity(), $params);
    }
}
