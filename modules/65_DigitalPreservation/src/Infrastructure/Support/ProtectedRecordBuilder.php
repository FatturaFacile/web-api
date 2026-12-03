<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Support;

use App\Support\Database\Immutability;
use Illuminate\Database\Eloquent\Builder;
use Modules\DigitalPreservation\Domain\Exceptions\PreservationImmutableException;

/**
 * Query builder of the preservation evidence tables. The model guards only run on model events, so a mass `update()` or
 * `delete()` (or a `whereKey()->update()`) would bypass them. This builder refuses every update and delete that is not the
 * single-row query of a model operation that passed its guard, except for the allowed lifecycle columns on updates.
 *
 * @template TModel of \Illuminate\Database\Eloquent\Model
 *
 * @extends Builder<TModel>
 */
class ProtectedRecordBuilder extends Builder
{
    /**
     * Columns a mass update may still touch (empty: none).
     *
     * @var list<string>
     */
    private array $mutableColumns = [];

    /**
     * @param  list<string>  $columns
     * @return $this
     */
    public function allowMassUpdateOf(array $columns): static
    {
        $this->mutableColumns = $columns;

        return $this;
    }

    public function update(array $values)
    {
        $permitted = $this->isModelOperation();

        if (! $permitted && array_diff(array_keys($values), $this->mutableColumns) !== []) {
            $this->refuse('update');
        }

        return parent::update($values);
    }

    public function delete()
    {
        $this->assertPermitted('delete');

        return parent::delete();
    }

    public function forceDelete()
    {
        $this->assertPermitted('delete');

        return parent::forceDelete();
    }

    private function assertPermitted(string $operation): void
    {
        if (! $this->isModelOperation()) {
            $this->refuse($operation);
        }
    }

    private function refuse(string $operation): never
    {
        throw new PreservationImmutableException("A mass {$operation} of preservation evidence is refused: go through the model.");
    }

    private function isModelOperation(): bool
    {
        if (Immutability::isLifted()) {
            return true;
        }

        $wheres = $this->getQuery()->wheres;

        return count($wheres) === 1 && ($wheres[0]['type'] ?? null) === 'Basic' && ($wheres[0]['column'] ?? null) === $this->getModel()->getKeyName()
            && ($wheres[0]['operator'] ?? null) === '=' && ModelMutationPermit::consume((string) $wheres[0]['value']);
    }
}
