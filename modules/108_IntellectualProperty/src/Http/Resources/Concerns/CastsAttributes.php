<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources\Concerns;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Arr;

/**
 * Serialises a model for the API: the cast attributes (enums as values, dates as Y-m-d, JSON as arrays), the decimal columns as numbers, without the
 * tenant and the soft delete bookkeeping.
 */
trait CastsAttributes
{
    /**
     * @param  list<string>  $numbers  decimal columns to return as numbers
     * @return array<string, mixed>
     */
    private function attributesOf(Model $model, array $numbers): array
    {
        $attributes = Arr::except($model->attributesToArray(), ['tenant_id', 'deleted_at', 'created_by']);

        foreach ($numbers as $column) {
            if (array_key_exists($column, $attributes) && $attributes[$column] !== null) {
                $attributes[$column] = (float) $attributes[$column];
            }
        }

        return $attributes;
    }
}
