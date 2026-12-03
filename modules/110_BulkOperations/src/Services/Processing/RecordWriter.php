<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use App\Casts\EncryptedField;
use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Model;
use Modules\BulkOperations\Domain\Enums\UpdateMode;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;

/**
 * Persists one processed import row through the Eloquent model (so audit trail, encryption, blind indexes and model events keep working)
 * and reports what is needed to undo it: the created id, or the previous values of the columns an update changed.
 */
final class RecordWriter
{
    /**
     * @return string id of the new record
     */
    public function create(BulkEntityDefinition $entity, ProcessedRow $row): string
    {
        /** @var Model $model */
        $model = new ($entity->model);
        $values = array_merge($row->defaults, array_filter($row->attributes, static fn (mixed $value): bool => $value !== null), $entity->fixedAttributes);
        $model->forceFill($values);
        $model->save();

        return (string) $model->getKey();
    }

    /**
     * Applies the row to an existing record.
     *
     * @return array{before: array<string, mixed>, after: array<string, mixed>}|null null when the record is gone or nothing changes
     */
    public function update(BulkEntityDefinition $entity, string $id, ProcessedRow $row, UpdateMode $mode): ?array
    {
        /** @var Model|null $model */
        $model = $entity->query()->whereKey($id)->first();

        if ($model === null) {
            return null;
        }

        $required = [];

        foreach ($entity->fields as $field) {
            if ($field->required) {
                $required[$field->column()] = true;
            }
        }

        $changes = [];

        foreach ($row->attributes as $column => $value) {
            if ($value === null && ($mode === UpdateMode::MergeNonEmpty || isset($required[$column]))) {
                continue;
            }

            if (! $this->same($model->getAttribute($column), $value)) {
                $changes[$column] = $value;
            }
        }

        if ($changes === []) {
            return null;
        }

        $before = $this->snapshot($model, array_keys($changes));
        $model->forceFill($changes);
        $model->save();

        return ['before' => $before, 'after' => $changes];
    }

    /**
     * Restores columns (the inverse of {@see update()}).
     *
     * @param  array<string, mixed>  $before
     */
    public function restore(Model $model, array $before): void
    {
        $model->forceFill($before);
        $model->save();
    }

    /**
     * The stored value of each column: the raw database value, except for encrypted columns whose plain value is kept (writing it back
     * through the model encrypts it again).
     *
     * @param  list<string>  $columns
     * @return array<string, mixed>
     */
    public function snapshot(Model $model, array $columns): array
    {
        $before = [];

        foreach ($columns as $column) {
            $cast = $model->getCasts()[$column] ?? null;
            $encrypted = is_string($cast) && ($cast === EncryptedField::class || str_starts_with($cast, 'encrypted'));
            $value = $encrypted ? $model->getAttribute($column) : ($model->getRawOriginal($column) ?? $model->getAttribute($column));
            $before[$column] = $value instanceof CarbonInterface ? $value->toDateTimeString() : $value;
        }

        return $before;
    }

    private function same(mixed $current, mixed $new): bool
    {
        if ($current instanceof CarbonInterface) {
            $current = $current->toDateString();
        }

        if (is_bool($current)) {
            $current = (int) $current;
        }

        if (is_bool($new)) {
            $new = (int) $new;
        }

        if (is_numeric($current) && is_numeric($new)) {
            return abs((float) $current - (float) $new) < 0.0000001;
        }

        return (string) $current === (string) $new;
    }
}
